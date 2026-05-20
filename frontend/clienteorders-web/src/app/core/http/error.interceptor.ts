import { HttpErrorResponse, HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { MatSnackBar } from '@angular/material/snack-bar';
import { Router } from '@angular/router';
import { catchError, throwError } from 'rxjs';

import { AuthService } from '../auth/auth.service';
import { ApiError } from '../models/api-error.model';

type ProblemDetailsResponse = Partial<ApiError> & {
  message?: string;
  error?: string;
};

export const errorInterceptor: HttpInterceptorFn = (req, next) => {
  const auth = inject(AuthService);
  const router = inject(Router);
  const snackbar = inject(MatSnackBar);

  return next(req).pipe(
    catchError((error: unknown) => {
      if (error instanceof HttpErrorResponse) {
        if (error.status === 401) {
          auth.logout();
          void router.navigateByUrl('/auth/login');
        } else if (error.status === 403) {
          snackbar.open('No tienes permiso para realizar esta accion.', 'Cerrar', {
            duration: 5000,
          });
        } else if (error.status === 0) {
          snackbar.open('No se pudo conectar con el servidor.', 'Cerrar', {
            duration: 5000,
          });
        } else if (error.status >= 500) {
          snackbar.open('Error del servidor. Intenta nuevamente.', 'Cerrar', {
            duration: 5000,
          });
        }
      }

      return throwError(() => normalizeHttpError(error));
    }),
  );
};

function normalizeHttpError(error: unknown): ApiError {
  if (!(error instanceof HttpErrorResponse)) {
    return {
      status: 0,
      title: 'Error inesperado',
      detail: 'No se pudo completar la operacion.',
    };
  }

  const body: unknown = error.error;
  if (isProblemDetailsResponse(body)) {
    return {
      status: error.status,
      title: body.title ?? body.message ?? body.error ?? 'Error de la API',
      detail: body.detail,
      errors: body.errors,
    };
  }

  return {
    status: error.status,
    title: error.statusText || 'Error de la API',
    detail: typeof body === 'string' ? body : undefined,
  };
}

function isProblemDetailsResponse(value: unknown): value is ProblemDetailsResponse {
  return typeof value === 'object' && value !== null;
}
