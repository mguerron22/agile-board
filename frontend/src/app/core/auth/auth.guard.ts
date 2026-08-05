import { inject } from '@angular/core';
import { CanActivateFn, Router, UrlTree } from '@angular/router';
import { Observable, of } from 'rxjs';
import { map } from 'rxjs/operators';
import { AppRoutes } from '../constants/app-routes';
import { AuthService } from './auth.service';

/**
 * Protege rutas que requieren sesión. Si no hay usuario en memoria, intenta
 * restaurar la sesión (/me). Si falla, redirige a /login conservando returnUrl.
 */
export const authGuard: CanActivateFn = (_route, state): Observable<boolean | UrlTree> => {
    const authService = inject(AuthService);
    const router = inject(Router);

    if (authService.isAuthenticated()) {
        return of(true);
    }

    return authService.restoreSession().pipe(
        map(user =>
            user
                ? true
                : router.createUrlTree([AppRoutes.login], { queryParams: { returnUrl: state.url } })
        )
    );
};
