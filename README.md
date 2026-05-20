# ClienteOrders App

Aplicación web de gestión de clientes y pedidos con autenticación JWT, dashboard de estadísticas y arquitectura de microservicios.

---

## Arquitectura general

```
Browser → http://localhost:80 (Nginx)
            ├── /api/auth/*  → Auth API       (puerto 5001)
            ├── /api/*       → ClienteOrders API (puerto 5004)
            └── /*           → Angular SPA

Auth API ←──────────────────── ClienteOrders API
(GET /api/auth/me)              comunicación REST entre microservicios

Auth API + ClienteOrders API ──► SQL Server 2022 (puerto 1433)
```

| Tecnología | Versión |
|---|---|
| .NET | 9.0 |
| Angular | 21 |
| Angular Material | 21 |
| SQL Server | 2022 |
| Docker Compose | v3 |

---

## Estructura de carpetas

```
/
├── backend/          ← Solución .NET (dos microservicios)
├── frontend/         ← Aplicación Angular 21
└── docker/           ← Dockerfiles, Nginx y Docker Compose
```

---

## backend/

### Propósito

Contiene la solución .NET `ClienteOrders.sln` dividida en dos microservicios independientes más las capas compartidas de dominio, aplicación e infraestructura siguiendo **Clean Architecture**.

### Estructura

```
backend/
├── ClienteOrders.sln
├── src/
│   ├── ClienteOrders.Domain/          ← Entidades y enums (sin dependencias externas)
│   │   ├── Entities/                  User, Customer, Order, OrderItem
│   │   ├── Enums/                     OrderStatus (Pending, Completed, Cancelled)
│   │   └── Common/                    AuditableEntity (Id, CreatedAt, UpdatedAt)
│   │
│   ├── ClienteOrders.Application/     ← Casos de uso, CQRS, DTOs, validadores
│   │   ├── Auth/                      Register y Login (Commands + Handlers + DTOs)
│   │   ├── Customers/                 CRUD completo (Commands, Queries, DTOs)
│   │   ├── Orders/                    CRUD + Complete + Cancel (Commands, Queries, DTOs)
│   │   ├── Dashboard/                 Estadísticas (Query + DTO)
│   │   └── Common/                    Interfaces (IAppDbContext, IJwtTokenService, IPasswordHasher)
│   │                                  Excepciones (NotFoundException, ConflictException, etc.)
│   │
│   ├── ClienteOrders.Infrastructure/  ← Acceso a datos y servicios externos
│   │   ├── Persistence/               AppDbContext, configuraciones EF Core, migraciones
│   │   └── Auth/                      JwtTokenService (genera tokens), PasswordHasher (BCrypt)
│   │
│   ├── ClienteOrders.Auth.API/        ← MICROSERVICIO DE AUTENTICACIÓN (puerto 5001)
│   │   └── Controllers/AuthController
│   │       POST /api/auth/register
│   │       POST /api/auth/login
│   │       GET  /api/auth/me          ← Usado por ClienteOrders.API vía REST
│   │
│   └── ClienteOrders.API/             ← MICROSERVICIO DE CLIENTES Y PEDIDOS (puerto 5004)
│       ├── Controllers/
│       │   ├── CustomersController    GET/POST/PUT/DELETE /api/customers
│       │   ├── OrdersController       GET/POST/PUT/DELETE /api/orders
│       │   │                          POST /api/orders/{id}/complete
│       │   │                          POST /api/orders/{id}/cancel
│       │   └── DashboardController    GET /api/dashboard/statistics
│       │                              GET /api/dashboard/current-user  ← llama Auth.API
│       └── Services/AuthServiceClient ← HttpClient hacia Auth.API
│
└── tests/
    ├── ClienteOrders.UnitTests/       ← Tests de dominio y handlers
    └── ClienteOrders.IntegrationTests/ ← Smoke tests de la API
```

### Endpoints principales

#### Auth API — `http://localhost:5001`

| Verbo | Ruta | Auth | Descripción |
|---|---|---|---|
| POST | `/api/auth/register` | No | Registra un nuevo usuario |
| POST | `/api/auth/login` | No | Inicia sesión, devuelve JWT |
| GET | `/api/auth/me` | Sí | Identidad del usuario autenticado |

#### ClienteOrders API — `http://localhost:5004`

| Verbo | Ruta | Descripción |
|---|---|---|
| GET | `/api/customers` | Lista clientes (`?includeInactive=true`) |
| POST | `/api/customers` | Crea cliente |
| PUT | `/api/customers/{id}` | Edita cliente |
| DELETE | `/api/customers/{id}` | Elimina cliente |
| GET | `/api/orders` | Lista pedidos (`?status=&customerId=&dateFrom=&dateTo=`) |
| POST | `/api/orders` | Crea pedido |
| PUT | `/api/orders/{id}` | Edita pedido (solo si está Pending) |
| POST | `/api/orders/{id}/complete` | Marca pedido como completado |
| POST | `/api/orders/{id}/cancel` | Cancela pedido |
| DELETE | `/api/orders/{id}` | Elimina pedido |
| GET | `/api/dashboard/statistics` | Estadísticas generales |
| GET | `/api/dashboard/current-user` | Llama Auth.API vía REST y devuelve usuario actual |

### Cómo levantar el backend en local (desarrollo)

**Requisitos:** .NET 9 SDK, SQL Server corriendo en `localhost:1433`

```bash
# Levantar SQL Server si no está corriendo
cd docker
docker compose -f docker-compose.dev.yml up -d

# Terminal 1 — Auth API
cd backend/src/ClienteOrders.Auth.API
dotnet run
# Disponible en http://localhost:5001
# Swagger en http://localhost:5001/swagger

# Terminal 2 — ClienteOrders API
cd backend/src/ClienteOrders.API
dotnet run
# Disponible en http://localhost:5004
# Swagger en http://localhost:5004/swagger
```

### Ejecutar los tests

```bash
cd backend

# Todos los tests
dotnet test ClienteOrders.sln

# Solo unitarios
dotnet test tests/ClienteOrders.UnitTests/

# Solo integración
dotnet test tests/ClienteOrders.IntegrationTests/
```

---

## frontend/

### Propósito

Aplicación **Angular 21** con Angular Material que consume los dos microservicios del backend. Nginx actúa como reverse proxy en producción (Docker), por lo que el frontend solo usa rutas relativas `/api/*` sin necesidad de conocer los puertos reales.

### Estructura

```
frontend/clienteorders-web/
├── src/app/
│   ├── core/
│   │   ├── auth/              AuthService, authGuard, authInterceptor (agrega JWT)
│   │   └── http/              errorInterceptor (maneja 401, 403, 5xx globalmente)
│   │
│   ├── features/
│   │   ├── auth/              Login y Register (páginas + servicio + rutas)
│   │   ├── customers/         Lista, formulario de creación/edición (dialog)
│   │   ├── orders/            Lista con filtros, formulario, detalle de pedido
│   │   └── dashboard/         KPI cards + gráficas de actividad (ngx-charts)
│   │
│   ├── layout/
│   │   └── main-layout/       Sidenav + toolbar + logout
│   │
│   └── shared/
│       ├── components/        ConfirmDialog, EmptyState, PageHeader
│       └── validators/        matchPasswordsValidator
│
└── src/environments/
    └── environment.ts         apiUrl: '/api'  ← URL relativa, funciona con proxy
```

### Rutas de la aplicación

| Ruta | Componente | Auth |
|---|---|---|
| `/auth/login` | LoginComponent | No |
| `/auth/register` | RegisterComponent | No |
| `/dashboard` | DashboardHomeComponent | Sí |
| `/customers` | CustomersListComponent | Sí |
| `/orders` | OrdersListComponent | Sí |
| `/orders/new` | OrderFormComponent | Sí |
| `/orders/:id` | OrderDetailComponent | Sí |
| `/orders/:id/edit` | OrderFormComponent | Sí |

### Cómo levantar el frontend en local (desarrollo)

**Requisitos:** Node.js 20+ y los dos backends corriendo

```bash
cd frontend/clienteorders-web
npm install
npm start
# Disponible en http://localhost:4200
```

> En desarrollo el frontend usa un proxy configurado en `proxy.conf.json` que redirige
> `/api/auth/*` → `http://localhost:5001` y `/api/*` → `http://localhost:5004`.

---

## docker/

### Propósito

Orquesta los cuatro servicios del stack completo con un único comando. Nginx expone el frontend en el puerto 80 y actúa como reverse proxy hacia ambos microservicios, de modo que el navegador siempre habla con un único host.

### Estructura

```
docker/
├── docker-compose.yml         ← Stack completo (4 servicios)
├── docker-compose.dev.yml     ← Solo SQL Server (para desarrollo local)
├── Dockerfile.auth-api        ← Build multi-stage de Auth.API
├── Dockerfile.api             ← Build multi-stage de ClienteOrders.API
├── Dockerfile.frontend        ← Build Angular + Nginx
└── nginx.conf                 ← Reverse proxy: /api/auth → 5001, /api → 5004
```

### Servicios en docker-compose.yml

| Servicio | Imagen / Build | Puerto | Descripción |
|---|---|---|---|
| `sqlserver` | `mcr.microsoft.com/mssql/server:2022-latest` | 1433 | Base de datos SQL Server 2022 |
| `auth-api` | `Dockerfile.auth-api` | 5001 | Microservicio de autenticación |
| `clienteorders-api` | `Dockerfile.api` | 5004 | Microservicio de clientes y pedidos |
| `frontend` | `Dockerfile.frontend` | 80 | Angular + Nginx (reverse proxy) |

### Levantar el stack completo

**Requisito:** Docker Desktop corriendo.

```bash
cd docker

# Primera vez o cuando hay cambios en el código
docker compose up --build

# Sin cambios (levanta con imágenes ya construidas)
docker compose up

# En segundo plano
docker compose up -d --build

# Ver logs de un servicio específico
docker compose logs -f auth-api
docker compose logs -f clienteorders-api

# Detener todo
docker compose down

# Detener y eliminar volúmenes (borra la base de datos)
docker compose down -v
```

### URLs una vez levantado

| Recurso | URL |
|---|---|
| Aplicación web | http://localhost |
| Auth API Swagger | http://localhost:5001/swagger |
| ClienteOrders API Swagger | http://localhost:5004/swagger |

### Levantar solo la base de datos (modo desarrollo)

```bash
cd docker
docker compose -f docker-compose.dev.yml up -d
```

Luego corre los backends y frontend en local como se describe en sus secciones.

---

## Flujo de inicio de sesión completo

```
1. Usuario abre http://localhost → Angular carga
2. Redirige a /auth/login
3. POST /api/auth/login → Nginx → Auth API (5001) → responde JWT
4. Angular guarda el JWT en localStorage
5. Todas las requests siguientes llevan Authorization: Bearer {token}
6. GET /api/customers → Nginx → ClienteOrders API (5004) → valida JWT localmente
7. GET /api/dashboard/current-user → ClienteOrders API → llama Auth API /me → devuelve usuario
```

---

## Variables de entorno relevantes

Configuradas en `docker-compose.yml`. Para desarrollo local, editar los `appsettings.Development.json` de cada proyecto.

| Variable | Valor por defecto | Descripción |
|---|---|---|
| `ConnectionStrings__DefaultConnection` | `Server=sqlserver,1433;...` | Cadena de conexión SQL Server |
| `Jwt__Secret` | `ClienteOrdersDevSecretKey-...` | Clave de firma del JWT (mínimo 32 caracteres) |
| `Jwt__Issuer` | `ClienteOrders.API` | Emisor del token |
| `Jwt__Audience` | `ClienteOrders.Web` | Audiencia del token |
| `Jwt__ExpirationMinutes` | `60` | Tiempo de vida del JWT en minutos |
| `Services__AuthApi` | `http://auth-api:5001` | URL del Auth API (usada por ClienteOrders API) |
