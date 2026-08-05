import { Injectable } from '@angular/core';
import { Router } from '@angular/router';
import { BehaviorSubject, Observable, of } from 'rxjs';
import { catchError, map, tap } from 'rxjs/operators';
import { AppRoutes } from '../constants/app-routes';
import { TokenStorageService } from './token-storage.service';
import { AuthApiService } from './auth-api.service';
import { AuthenticatedUser, LoginRequest } from './models/auth.models';

/**
 * Estado central de la sesión. Expone el usuario actual como observable de solo
 * lectura; los componentes no conocen el almacenamiento del token. La validez de
 * la sesión no se deduce decodificando el JWT: se confirma contra /api/auth/me.
 */
@Injectable({ providedIn: 'root' })
export class AuthService {
    private readonly currentUserSubject = new BehaviorSubject<AuthenticatedUser | null>(null);

    readonly currentUser$: Observable<AuthenticatedUser | null> = this.currentUserSubject.asObservable();
    readonly isAuthenticated$: Observable<boolean> = this.currentUser$.pipe(map(user => user !== null));

    constructor(
        private readonly authApi: AuthApiService,
        private readonly tokenStorage: TokenStorageService,
        private readonly router: Router
    ) {}

    get currentUser(): AuthenticatedUser | null {
        return this.currentUserSubject.value;
    }

    isAuthenticated(): boolean {
        return this.currentUserSubject.value !== null;
    }

    getAccessToken(): string | null {
        return this.tokenStorage.getToken();
    }

    login(request: LoginRequest): Observable<AuthenticatedUser> {
        return this.authApi.login(request).pipe(
            tap(response => {
                this.tokenStorage.saveToken(response.token);
                this.currentUserSubject.next(response.user);
            }),
            map(response => response.user)
        );
    }

    getCurrentUser(): Observable<AuthenticatedUser> {
        return this.authApi.getCurrentUser().pipe(
            tap(user => this.currentUserSubject.next(user))
        );
    }

    /**
     * Restaura la sesión al iniciar la app: si hay token, valida contra /me.
     * Si /me falla (p. ej. 401), limpia la sesión y devuelve null.
     */
    restoreSession(): Observable<AuthenticatedUser | null> {
        const token = this.tokenStorage.getToken();
        if (!token) {
            this.currentUserSubject.next(null);
            return of(null);
        }

        return this.authApi.getCurrentUser().pipe(
            tap(user => this.currentUserSubject.next(user)),
            catchError(() => {
                this.clearSession();
                return of(null);
            })
        );
    }

    logout(): void {
        this.clearSession();
        void this.router.navigate([AppRoutes.login]);
    }

    /** Limpia el estado de sesión sin navegar. Usado también por el interceptor ante 401. */
    clearSession(): void {
        this.tokenStorage.clearSession();
        this.currentUserSubject.next(null);
    }
}
