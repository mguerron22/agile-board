import { TestBed } from '@angular/core/testing';
import { HTTP_INTERCEPTORS, HttpClient } from '@angular/common/http';
import { HttpClientTestingModule, HttpTestingController } from '@angular/common/http/testing';
import { Router } from '@angular/router';
import { AuthInterceptor } from './auth.interceptor';
import { TokenStorageService } from '../auth/token-storage.service';
import { AuthService } from '../auth/auth.service';

describe('AuthInterceptor', () => {
    let http: HttpClient;
    let httpMock: HttpTestingController;
    let routerSpy: jasmine.SpyObj<Router>;
    let authSpy: jasmine.SpyObj<AuthService>;
    let tokenSpy: jasmine.SpyObj<TokenStorageService>;

    beforeEach(() => {
        tokenSpy = jasmine.createSpyObj<TokenStorageService>('TokenStorageService', ['getToken']);
        tokenSpy.getToken.and.returnValue('tkn');
        routerSpy = jasmine.createSpyObj<Router>('Router', ['navigate']);
        routerSpy.navigate.and.returnValue(Promise.resolve(true));
        authSpy = jasmine.createSpyObj<AuthService>('AuthService', ['clearSession']);

        TestBed.configureTestingModule({
            imports: [HttpClientTestingModule],
            providers: [
                { provide: HTTP_INTERCEPTORS, useClass: AuthInterceptor, multi: true },
                { provide: TokenStorageService, useValue: tokenSpy },
                { provide: Router, useValue: routerSpy },
                { provide: AuthService, useValue: authSpy }
            ]
        });

        http = TestBed.inject(HttpClient);
        httpMock = TestBed.inject(HttpTestingController);
    });

    afterEach(() => httpMock.verify());

    it('adjunta el Bearer token a las peticiones', () => {
        http.get('/api/projects').subscribe();
        const request = httpMock.expectOne('/api/projects');
        expect(request.request.headers.get('Authorization')).toBe('Bearer tkn');
        request.flush({});
    });

    it('ante 401 limpia la sesión y redirige a /login', () => {
        http.get('/api/projects').subscribe({ next: () => undefined, error: () => undefined });
        const request = httpMock.expectOne('/api/projects');
        request.flush(null, { status: 401, statusText: 'Unauthorized' });

        expect(authSpy.clearSession).toHaveBeenCalled();
        expect(routerSpy.navigate).toHaveBeenCalledWith(['/login']);
    });
});
