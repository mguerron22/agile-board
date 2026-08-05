import { TestBed } from '@angular/core/testing';
import {
    ActivatedRouteSnapshot,
    provideRouter,
    RouterStateSnapshot,
    UrlTree
} from '@angular/router';
import { Observable, of } from 'rxjs';
import { authGuard } from './auth.guard';
import { AuthService } from './auth.service';

describe('authGuard', () => {
    function runGuard(auth: Partial<AuthService>): Observable<boolean | UrlTree> {
        TestBed.configureTestingModule({
            providers: [provideRouter([]), { provide: AuthService, useValue: auth }]
        });
        return TestBed.runInInjectionContext(
            () =>
                authGuard(
                    {} as ActivatedRouteSnapshot,
                    { url: '/projects' } as RouterStateSnapshot
                ) as unknown as Observable<boolean | UrlTree>
        );
    }

    it('permite el acceso cuando ya hay sesión', done => {
        runGuard({ isAuthenticated: () => true, restoreSession: () => of(null) }).subscribe(result => {
            expect(result).toBeTrue();
            done();
        });
    });

    it('bloquea y redirige a /login cuando no hay sesión', done => {
        runGuard({ isAuthenticated: () => false, restoreSession: () => of(null) }).subscribe(result => {
            expect(result instanceof UrlTree).toBeTrue();
            done();
        });
    });
});
