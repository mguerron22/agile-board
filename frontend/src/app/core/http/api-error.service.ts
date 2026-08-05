import { HttpErrorResponse } from '@angular/common/http';
import { Injectable } from '@angular/core';
import {
    ApiValidationError,
    ApiValidationProblemDetails,
    NormalizedApiError
} from '../models/problem-details.model';

/**
 * Traduce cualquier error HTTP a una forma normalizada consumible por la UI.
 * Interpreta el ProblemDetails del backend (title/detail/status/errors) y los
 * errores de red. Nunca expone stack traces ni contenido técnico sensible.
 */
@Injectable({ providedIn: 'root' })
export class ApiErrorService {
    normalize(error: unknown): NormalizedApiError {
        if (error instanceof HttpErrorResponse) {
            if (error.status === 0) {
                return {
                    status: 0,
                    title: 'Sin conexión',
                    detail: 'No se pudo contactar con el servidor. Verifique su conexión.',
                    validationErrors: [],
                    isNetworkError: true
                };
            }

            const problem = this.extractProblem(error);
            return {
                status: error.status,
                title: problem?.title?.trim() || this.defaultTitle(error.status),
                detail: problem?.detail?.trim() || this.defaultDetail(error.status),
                validationErrors: this.mapValidationErrors(problem?.errors),
                isNetworkError: false
            };
        }

        return {
            status: 0,
            title: 'Error inesperado',
            detail: 'Ocurrió un error inesperado.',
            validationErrors: [],
            isNetworkError: false
        };
    }

    private extractProblem(error: HttpErrorResponse): ApiValidationProblemDetails | null {
        const body: unknown = error.error;
        if (body && typeof body === 'object') {
            return body as ApiValidationProblemDetails;
        }
        return null;
    }

    private mapValidationErrors(errors?: Record<string, string[]>): ApiValidationError[] {
        if (!errors) {
            return [];
        }
        return Object.entries(errors).map(([field, messages]) => ({
            field: this.toCamelCase(field),
            messages: messages ?? []
        }));
    }

    // El backend envía las claves con el nombre de la propiedad (p. ej. "Email").
    // Se normaliza a camelCase para casar con los nombres de los controles del form.
    private toCamelCase(field: string): string {
        if (!field) {
            return field;
        }
        return field.charAt(0).toLowerCase() + field.slice(1);
    }

    private defaultTitle(status: number): string {
        switch (status) {
            case 400:
                return 'Solicitud inválida';
            case 401:
                return 'Sesión no válida';
            case 403:
                return 'Acceso denegado';
            case 404:
                return 'No encontrado';
            case 409:
                return 'Conflicto';
            default:
                return 'Error del servidor';
        }
    }

    private defaultDetail(status: number): string {
        switch (status) {
            case 403:
                return 'No tiene permisos para realizar esta acción.';
            case 404:
                return 'El recurso solicitado no existe.';
            case 409:
                return 'La operación entra en conflicto con el estado actual.';
            default:
                return 'No se pudo completar la operación.';
        }
    }
}
