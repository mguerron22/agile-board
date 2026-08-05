import { TestBed } from '@angular/core/testing';
import { HttpClientTestingModule, HttpTestingController } from '@angular/common/http/testing';
import { Router } from '@angular/router';
import { AuthService } from './auth.service';
import { TokenStorageService } from './token-storage.service';
import { ApiEndpoints } from '../constants/api-endpoints';

describe('AuthService', () => {
    let service: AuthService;
    let httpMock: HttpTestingController;
    let tokenStorage: TokenStorageService;

    beforeEach(() => {
        const routerSpy = jasmine.createSpyObj<Router>('Router', ['navigate']);
        TestBed.configureTestingModule({
            imports: [HttpClientTestingModule],
            providers: [AuthService, TokenStorageService, { provide: Router, useValue: routerSpy }]
        });
        service = TestBed.inject(AuthService);
        httpMock = TestBed.inject(HttpTestingController);
        tokenStorage = TestBed.inject(TokenStorageService);
        tokenStorage.clearSession();
    });

    afterEach(() => {
        httpMock.verify();
        tokenStorage.clearSession();
    });

    it('guarda el token y el usuario tras un login exitoso', () => {
        service.login({ email: 'a@b.com', password: 'secret' }).subscribe();

        const request = httpMock.expectOne(ApiEndpoints.auth.login());
        expect(request.request.method).toBe('POST');
        request.flush({
            token: 'tkn',
            expiresAtUtc: '2030-01-01T00:00:00Z',
            user: { id: 'u1', name: 'Admin', email: 'a@b.com' }
        });

        expect(tokenStorage.getToken()).toBe('tkn');
        expect(service.currentUser?.id).toBe('u1');
        expect(service.isAuthenticated()).toBeTrue();
    });

    it('restoreSession limpia la sesión si /me responde 401', () => {
        tokenStorage.saveToken('invalid');
        let result: unknown = 'pending';
        service.restoreSession().subscribe(user => (result = user));

        const request = httpMock.expectOne(ApiEndpoints.auth.me());
        request.flush(null, { status: 401, statusText: 'Unauthorized' });

        expect(result).toBeNull();
        expect(tokenStorage.getToken()).toBeNull();
        expect(service.isAuthenticated()).toBeFalse();
    });
});
