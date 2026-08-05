import {
    HttpErrorResponse,
    HttpEvent,
    HttpHandler,
    HttpInterceptor,
    HttpRequest
} from '@angular/common/http';
import { Injectable, Injector } from '@angular/core';
import { Router } from '@angular/router';
import { Observable, throwError } from 'rxjs';
import { catchError } from 'rxjs/operators';
import { AppRoutes } from '../constants/app-routes';
import { TokenStorageService } from '../auth/token-storage.service';
import { AuthService } from '../auth/auth.service';

/**
 * Adjunta el Bearer token a las peticiones (excepto al login) y gestiona los 401:
 * limpia la sesión y redirige a /login una sola vez. Los endpoints de auth se
 * excluyen del redirect porque su 401 lo maneja el llamador (login / restoreSession).
 * AuthService se resuelve de forma diferida (Injector) para evitar un ciclo de DI.
 */
@Injectable()
export class AuthInterceptor implements HttpInterceptor {
    private isRedirecting = false;

    constructor(
        private readonly tokenStorage: TokenStorageService,
        private readonly router: Router,
        private readonly injector: Injector
    ) {}

    intercept(request: HttpRequest<unknown>, next: HttpHandler): Observable<HttpEvent<unknown>> {
        const token = this.tokenStorage.getToken();
        const isLoginRequest = request.url.includes('/api/auth/login');
        const isAuthEndpoint = request.url.includes('/api/auth/');

        const authorizedRequest = token && !isLoginRequest
            ? request.clone({ setHeaders: { Authorization: `Bearer ${token}` } })
            : request;

        return next.handle(authorizedRequest).pipe(
            catchError((error: HttpErrorResponse) => {
                if (error.status === 401 && !isAuthEndpoint) {
                    this.handleUnauthorized();
                }
                return throwError(() => error);
            })
        );
    }

    private handleUnauthorized(): void {
        this.injector.get(AuthService).clearSession();
        if (!this.isRedirecting) {
            this.isRedirecting = true;
            void this.router
                .navigate([AppRoutes.login])
                .finally(() => (this.isRedirecting = false));
        }
    }
}
