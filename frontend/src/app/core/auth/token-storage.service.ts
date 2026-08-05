import { Injectable } from '@angular/core';
import { StorageKeys } from '../constants/storage-keys';

/**
 * Acceso centralizado al token JWT. Se usa localStorage porque la sesión debe
 * sobrevivir a recargas y compartirse entre pestañas (necesario para probar la
 * sincronización SignalR con dos sesiones). En un entorno productivo con mayores
 * requisitos de seguridad podrían usarse cookies HttpOnly si el backend lo soporta.
 * Ningún componente accede al storage directamente: siempre a través de este servicio.
 */
@Injectable({ providedIn: 'root' })
export class TokenStorageService {
    private readonly storage: Storage = localStorage;

    getToken(): string | null {
        return this.storage.getItem(StorageKeys.accessToken);
    }

    saveToken(token: string): void {
        this.storage.setItem(StorageKeys.accessToken, token);
    }

    removeToken(): void {
        this.storage.removeItem(StorageKeys.accessToken);
    }

    clearSession(): void {
        this.removeToken();
    }
}
