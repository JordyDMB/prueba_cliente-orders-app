# 11 — Feature de Auth (Frontend)

> **Pre-requisitos**: `10-frontend-architecture.md` completado. El proyecto Angular debe estar creado con Material instalado y la estructura `core/` + `features/` definida.

## Alcance

- Página de **Login** (`/auth/login`).
- Página de **Register** (`/auth/register`).
- **Guard funcional** `authGuard` para proteger rutas privadas.
- **Interceptor** `authInterceptor` que adjunta el JWT a cada request.
- **Interceptor** `errorInterceptor` que detecta 401 y redirige al login.
- **AuthService** global con estado de sesión usando signals.
- **AuthApiService** dentro del feature para llamar al backend.
- Persistencia del token entre recargas.

## Decisiones (asumidas — confirmar si cambian)

| Aspecto | Decisión |
|---|---|
| Storage del token | `localStorage` (clave `auth_token`) |
| Storage del usuario | `localStorage` (clave `auth_user`) — opcional, también puede decodificarse del JWT |
| Comportamiento al expirar | Interceptor de errores detecta 401 → logout + redirect a `/auth/login` |
| "Recordarme" | NO se implementa (alcance prueba técnica) |
| Validación de password en register | Coincidir con la del backend: 8+ chars, 1 mayúscula, 1 número |
| Mostrar/ocultar password | SÍ, con botón de visibility en el input |
| Animaciones | Las default de Material (fade en snackbars, etc.) |

## Estructura de archivos del feature

```
src/app/
├── core/auth/
│   ├── auth.service.ts            ← Estado global de sesión (signals)
│   ├── auth.guard.ts              ← CanActivateFn
│   ├── auth.interceptor.ts        ← HttpInterceptorFn (adjunta JWT)
│   └── models/
│       ├── auth-response.model.ts
│       └── user.model.ts
│
├── core/http/
│   └── error.interceptor.ts       ← HttpInterceptorFn (maneja 401, 403, 500)
│
└── features/auth/
    ├── auth.routes.ts
    ├── layouts/
    │   └── auth-layout/
    │       ├── auth-layout.component.ts
    │       ├── auth-layout.component.html
    │       └── auth-layout.component.scss
    ├── pages/
    │   ├── login/
    │   │   ├── login.component.ts
    │   │   ├── login.component.html
    │   │   └── login.component.scss
    │   └── register/
    │       ├── register.component.ts
    │       ├── register.component.html
    │       └── register.component.scss
    └── services/
        └── auth-api.service.ts
```

## Modelos

### `core/auth/models/user.model.ts`

```typescript
export interface User {
  id: string;
  email: string;
  fullName: string;
}
```

### `core/auth/models/auth-response.model.ts`

```typescript
import { User } from './user.model';

export interface AuthResponse {
  token: string;
  expiresAt: string;   // ISO 8601
  user: User;
}

export interface LoginRequest {
  email: string;
  password: string;
}

export interface RegisterRequest {
  email: string;
  password: string;
  fullName: string;
}
```

## `AuthService` (estado global)

`core/auth/auth.service.ts` — singleton (providedIn: 'root').

### Estado

- `_token: WritableSignal<string | null>` — privado.
- `_user: WritableSignal<User | null>` — privado.
- `token: Signal<string | null>` — readonly público (para el interceptor).
- `user: Signal<User | null>` — readonly público.
- `isAuthenticated: Signal<boolean>` — `computed(() => this._token() !== null)`.

### Métodos

```typescript
@Injectable({ providedIn: 'root' })
export class AuthService {
  private readonly TOKEN_KEY = 'auth_token';
  private readonly USER_KEY = 'auth_user';

  private readonly _token = signal<string | null>(this.readToken());
  private readonly _user = signal<User | null>(this.readUser());

  readonly token = this._token.asReadonly();
  readonly user = this._user.asReadonly();
  readonly isAuthenticated = computed(() => this._token() !== null);

  setSession(response: AuthResponse): void {
    // 1. Guardar en localStorage: token y user (JSON.stringify para user)
    // 2. Actualizar signals: this._token.set(response.token), this._user.set(response.user)
  }

  logout(): void {
    // 1. Limpiar localStorage (TOKEN_KEY, USER_KEY)
    // 2. Resetear signals a null
  }

  private readToken(): string | null {
    // localStorage.getItem(TOKEN_KEY)
  }

  private readUser(): User | null {
    // const raw = localStorage.getItem(USER_KEY);
    // try { return raw ? JSON.parse(raw) : null; } catch { return null; }
  }
}
```

**Importante**: la lectura inicial de `localStorage` se hace una vez al construir el service (al levantar la app). Si el usuario abre la app con un token guardado, queda autenticado automáticamente.

## `AuthApiService` (llamadas al backend)

`features/auth/services/auth-api.service.ts`:

```typescript
@Injectable({ providedIn: 'root' })
export class AuthApiService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = `${environment.apiUrl}/auth`;

  login(request: LoginRequest): Observable<AuthResponse> {
    return this.http.post<AuthResponse>(`${this.baseUrl}/login`, request);
  }

  register(request: RegisterRequest): Observable<AuthResponse> {
    return this.http.post<AuthResponse>(`${this.baseUrl}/register`, request);
  }
}
```

## Guard funcional

`core/auth/auth.guard.ts`:

```typescript
export const authGuard: CanActivateFn = (route, state) => {
  const auth = inject(AuthService);
  const router = inject(Router);

  if (auth.isAuthenticated()) return true;

  // Guardar la URL que intentaba acceder para redirigir después del login
  router.navigate(['/auth/login'], { queryParams: { returnUrl: state.url } });
  return false;
};
```

## Interceptor para JWT

`core/auth/auth.interceptor.ts`:

```typescript
export const authInterceptor: HttpInterceptorFn = (req, next) => {
  const auth = inject(AuthService);
  const token = auth.token();

  // No adjuntar a las rutas públicas de auth (register/login)
  // (opcional — el backend simplemente ignora el header si la ruta es AllowAnonymous,
  //  pero ser explícito evita ruido en logs)
  const isAuthRoute = req.url.includes('/api/auth/login') || req.url.includes('/api/auth/register');

  if (token && !isAuthRoute) {
    req = req.clone({ setHeaders: { Authorization: `Bearer ${token}` } });
  }

  return next(req);
};
```

## Interceptor de errores

`core/http/error.interceptor.ts`:

```typescript
export const errorInterceptor: HttpInterceptorFn = (req, next) => {
  const auth = inject(AuthService);
  const router = inject(Router);
  const snackbar = inject(MatSnackBar);

  return next(req).pipe(
    catchError((err: HttpErrorResponse) => {
      if (err.status === 401) {
        auth.logout();
        router.navigate(['/auth/login']);
        // No mostrar snackbar — la redirección ya es feedback suficiente
      } else if (err.status === 403) {
        snackbar.open('No tienes permiso para realizar esta acción.', 'Cerrar', { duration: 5000 });
      } else if (err.status === 0) {
        snackbar.open('No se pudo conectar con el servidor.', 'Cerrar', { duration: 5000 });
      } else if (err.status >= 500) {
        snackbar.open('Error del servidor. Intenta nuevamente.', 'Cerrar', { duration: 5000 });
      }
      // Otros errores (400, 404, 409) los maneja el componente que hizo la request
      return throwError(() => err);
    }),
  );
};
```

## Registro de interceptors

`app.config.ts`:

```typescript
export const appConfig: ApplicationConfig = {
  providers: [
    provideRouter(routes),
    provideHttpClient(withInterceptors([authInterceptor, errorInterceptor])),
    provideAnimationsAsync(),
    // ...
  ],
};
```

**Orden importante**: `authInterceptor` antes que `errorInterceptor`.

## Routes del feature

`features/auth/auth.routes.ts`:

```typescript
export const AUTH_ROUTES: Routes = [
  {
    path: '',
    component: AuthLayoutComponent,
    children: [
      { path: 'login', component: LoginComponent },
      { path: 'register', component: RegisterComponent },
      { path: '', redirectTo: 'login', pathMatch: 'full' },
    ],
  },
];
```

## `AuthLayoutComponent`

Layout simple para login y register: centrado vertical y horizontal, logo arriba, card con `mat-card` que contiene el `<router-outlet>`. Sin sidenav ni topbar (el usuario aún no está autenticado).

Pseudocódigo del template:

```html
<div class="auth-container">
  <div class="auth-card-wrapper">
    <h1 class="auth-logo">ClienteOrders</h1>
    <mat-card class="auth-card">
      <router-outlet></router-outlet>
    </mat-card>
  </div>
</div>
```

SCSS:
- `.auth-container`: `min-height: 100vh`, `display: flex`, `align-items: center`, `justify-content: center`, fondo gris claro.
- `.auth-card`: ancho máximo 400px, padding generoso.

## `LoginComponent`

### TypeScript (pseudocódigo)

```typescript
@Component({
  selector: 'app-login',
  standalone: true,
  imports: [
    CommonModule, ReactiveFormsModule, RouterLink,
    MatFormFieldModule, MatInputModule, MatButtonModule,
    MatIconModule, MatProgressSpinnerModule,
  ],
  templateUrl: './login.component.html',
  styleUrl: './login.component.scss',
})
export class LoginComponent {
  private readonly fb = inject(FormBuilder);
  private readonly api = inject(AuthApiService);
  private readonly auth = inject(AuthService);
  private readonly router = inject(Router);
  private readonly route = inject(ActivatedRoute);
  private readonly snackbar = inject(MatSnackBar);

  readonly hidePassword = signal(true);
  readonly loading = signal(false);
  readonly errorMessage = signal<string | null>(null);

  readonly form = this.fb.nonNullable.group({
    email: ['', [Validators.required, Validators.email]],
    password: ['', [Validators.required]],
  });

  submit(): void {
    if (this.form.invalid) return;

    this.loading.set(true);
    this.errorMessage.set(null);

    this.api.login(this.form.getRawValue()).subscribe({
      next: (response) => {
        this.auth.setSession(response);
        const returnUrl = this.route.snapshot.queryParamMap.get('returnUrl') ?? '/dashboard';
        this.router.navigateByUrl(returnUrl);
      },
      error: (err: HttpErrorResponse) => {
        this.loading.set(false);
        if (err.status === 401) {
          this.errorMessage.set('Email o contraseña incorrectos.');
        } else {
          this.errorMessage.set('Ocurrió un error. Intenta nuevamente.');
        }
      },
    });
  }

  togglePasswordVisibility(): void {
    this.hidePassword.update((v) => !v);
  }
}
```

### Template (pseudocódigo)

```html
<h2>Iniciar sesión</h2>

<form [formGroup]="form" (ngSubmit)="submit()">
  <mat-form-field appearance="outline">
    <mat-label>Email</mat-label>
    <input matInput type="email" formControlName="email" autocomplete="email" />
    @if (form.controls.email.hasError('required') && form.controls.email.touched) {
      <mat-error>El email es requerido.</mat-error>
    }
    @if (form.controls.email.hasError('email')) {
      <mat-error>Formato de email inválido.</mat-error>
    }
  </mat-form-field>

  <mat-form-field appearance="outline">
    <mat-label>Contraseña</mat-label>
    <input matInput [type]="hidePassword() ? 'password' : 'text'"
           formControlName="password" autocomplete="current-password" />
    <button type="button" mat-icon-button matSuffix (click)="togglePasswordVisibility()">
      <mat-icon>{{ hidePassword() ? 'visibility_off' : 'visibility' }}</mat-icon>
    </button>
    @if (form.controls.password.hasError('required') && form.controls.password.touched) {
      <mat-error>La contraseña es requerida.</mat-error>
    }
  </mat-form-field>

  @if (errorMessage()) {
    <div class="error-banner">{{ errorMessage() }}</div>
  }

  <button mat-flat-button color="primary" type="submit"
          [disabled]="form.invalid || loading()" class="full-width">
    @if (loading()) {
      <mat-spinner diameter="20"></mat-spinner>
    } @else {
      Iniciar sesión
    }
  </button>
</form>

<div class="auth-footer">
  ¿No tienes cuenta? <a routerLink="/auth/register">Regístrate</a>
</div>
```

## `RegisterComponent`

Estructura similar a Login. Diferencias:

### Form

```typescript
readonly form = this.fb.nonNullable.group({
  fullName: ['', [Validators.required, Validators.minLength(2), Validators.maxLength(200)]],
  email: ['', [Validators.required, Validators.email, Validators.maxLength(256)]],
  password: ['', [
    Validators.required,
    Validators.minLength(8),
    Validators.pattern(/^(?=.*[A-Z])(?=.*\d).+$/),
  ]],
  confirmPassword: ['', [Validators.required]],
}, {
  validators: [matchPasswordsValidator('password', 'confirmPassword')],
});
```

### Validator custom

`shared/validators/match-passwords.validator.ts`:

```typescript
export function matchPasswordsValidator(passwordKey: string, confirmKey: string): ValidatorFn {
  return (group: AbstractControl): ValidationErrors | null => {
    const password = group.get(passwordKey)?.value;
    const confirm = group.get(confirmKey)?.value;
    if (!password || !confirm) return null;
    return password === confirm ? null : { passwordsMismatch: true };
  };
}
```

### Mensajes de error específicos

- `fullName.required` → "El nombre es requerido."
- `email.required` / `email.email` → como en Login.
- `password.minlength` → "La contraseña debe tener al menos 8 caracteres."
- `password.pattern` → "Debe contener al menos una mayúscula y un número."
- `passwordsMismatch` (en el form) → "Las contraseñas no coinciden."

### Submit

Al hacer submit exitoso, tras `auth.setSession(response)`, navegar a `/dashboard` (sin returnUrl porque viene de registro). Mostrar snackbar de bienvenida: `"¡Cuenta creada exitosamente!"`.

### Manejo de errores específicos

```typescript
error: (err: HttpErrorResponse) => {
  this.loading.set(false);
  if (err.status === 409) {
    this.errorMessage.set('Este email ya está registrado.');
  } else if (err.status === 400 && err.error?.errors) {
    // Mapear errores de validación del backend a los campos del form (opcional)
    this.errorMessage.set('Por favor revisa los datos ingresados.');
  } else {
    this.errorMessage.set('Ocurrió un error al crear la cuenta.');
  }
}
```

## Aplicación del guard en routes globales

En `app.routes.ts` (ya documentado en `10-frontend-architecture.md`):

```typescript
{
  path: '',
  component: MainLayoutComponent,
  canActivate: [authGuard],
  children: [/* dashboard, customers, orders */],
}
```

## Verificación funcional

Checklist tras implementar el feature:

```
[ ] /auth/login renderiza correctamente con Material
[ ] /auth/register renderiza correctamente
[ ] Validaciones de form muestran mensajes en español
[ ] Login con credenciales válidas redirige a /dashboard
[ ] Login con credenciales inválidas muestra error 401 inline
[ ] Token se guarda en localStorage
[ ] Recargar la página mantiene la sesión
[ ] Acceder a /dashboard sin token redirige a /auth/login con returnUrl
[ ] Después de login con returnUrl, redirige a la URL original
[ ] Cualquier request a la API incluye el header Authorization: Bearer ...
[ ] Si el backend responde 401 a cualquier endpoint, se hace logout y redirect
[ ] Logout limpia el localStorage y los signals
[ ] Register con email duplicado muestra error 409 amigable
[ ] Botón de visibility de password funciona
```

## Reglas a respetar

1. **Nunca decodificar el JWT en el frontend para extraer datos sensibles.** El usuario completo viene en `AuthResponse.user`.
2. **Nunca confiar en el frontend para autorización.** El guard solo da UX; el backend siempre valida.
3. **Toda llamada al backend pasa por el interceptor.** No hagas `fetch` directo ni bypaseés `HttpClient`.
4. **El AuthService NO sabe de routing.** Solo maneja estado. Quien decide a dónde navegar es el componente o el guard.
5. **Storage del token solo en `AuthService`.** Ningún componente ni service lee `localStorage` directamente.

## Próximo paso

Ir a `12-frontend-customers-feature.md` para implementar el feature de clientes.
