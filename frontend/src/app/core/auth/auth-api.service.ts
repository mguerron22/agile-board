import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { ApiEndpoints } from '../constants/api-endpoints';
import { AuthenticatedUser, LoginRequest, LoginResponse } from './models/auth.models';

/** Acceso HTTP a los endpoints de autenticación. Devuelve observables tipados. */
@Injectable({ providedIn: 'root' })
export class AuthApiService {
    constructor(private readonly http: HttpClient) {}

    login(request: LoginRequest): Observable<LoginResponse> {
        return this.http.post<LoginResponse>(ApiEndpoints.auth.login(), request);
    }

    getCurrentUser(): Observable<AuthenticatedUser> {
        return this.http.get<AuthenticatedUser>(ApiEndpoints.auth.me());
    }
}
