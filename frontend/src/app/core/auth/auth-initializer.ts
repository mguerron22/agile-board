import { firstValueFrom } from 'rxjs';
import { AuthService } from './auth.service';

/**
 * Factory de APP_INITIALIZER: restaura la sesión (valida el token contra /me)
 * antes de que la aplicación se muestre. Los errores ya los absorbe restoreSession.
 */
export function initializeAuthFactory(authService: AuthService): () => Promise<unknown> {
    return () => firstValueFrom(authService.restoreSession());
}
