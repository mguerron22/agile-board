// Contrato de error del backend (RFC 7807 ProblemDetails) y su forma normalizada
// para consumo en la UI.

export interface ApiProblemDetails {
    type?: string;
    title?: string;
    status?: number;
    detail?: string;
}

// Diccionario campo -> mensajes, tal como lo envía el backend en validaciones.
export type ApiValidationErrors = Record<string, string[]>;

export interface ApiValidationProblemDetails extends ApiProblemDetails {
    errors?: ApiValidationErrors;
}

// Error de validación normalizado por campo.
export interface ApiValidationError {
    field: string;
    messages: string[];
}

// Resultado normalizado que consumen componentes y facades.
export interface NormalizedApiError {
    status: number;
    title: string;
    detail: string;
    validationErrors: ApiValidationError[];
    isNetworkError: boolean;
}
