import { Injectable } from '@angular/core';
import { MessageService } from 'primeng/api';
import { NormalizedApiError } from '../models/problem-details.model';

/**
 * Envoltura sobre MessageService para centralizar los toasts (éxito/error/info).
 * Permite que componentes y facades notifiquen sin repetir la configuración del
 * mensaje ni conocer detalles del error.
 */
@Injectable({ providedIn: 'root' })
export class NotificationService {
    constructor(private readonly messageService: MessageService) {}

    success(detail: string, summary = 'Éxito'): void {
        this.messageService.add({ severity: 'success', summary, detail, life: 3000 });
    }

    info(detail: string, summary = 'Información'): void {
        this.messageService.add({ severity: 'info', summary, detail, life: 3000 });
    }

    warn(detail: string, summary = 'Atención'): void {
        this.messageService.add({ severity: 'warn', summary, detail, life: 4000 });
    }

    error(detail: string, summary = 'Error'): void {
        this.messageService.add({ severity: 'error', summary, detail, life: 5000 });
    }

    apiError(error: NormalizedApiError): void {
        this.error(error.detail, error.title);
    }
}
