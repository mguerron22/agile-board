// Modelos de autenticación alineados con el backend.

export interface LoginRequest {
    email: string;
    password: string;
}

export interface AuthenticatedUser {
    id: string;
    name: string;
    email: string;
}

export interface LoginResponse {
    token: string;
    expiresAtUtc: string;
    user: AuthenticatedUser;
}

export interface JwtSession {
    token: string;
    expiresAtUtc: string;
    user: AuthenticatedUser;
}
