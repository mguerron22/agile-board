import { HttpParams } from '@angular/common/http';

export type QueryParamValue = string | number | boolean | null | undefined;

/**
 * Construye HttpParams a partir de un objeto, omitiendo valores nulos, indefinidos
 * o cadenas vacías. Centraliza la construcción de query params tipada.
 */
export function buildHttpParams(values: Record<string, QueryParamValue>): HttpParams {
    let params = new HttpParams();
    for (const [key, value] of Object.entries(values)) {
        if (value !== null && value !== undefined && value !== '') {
            params = params.set(key, String(value));
        }
    }
    return params;
}
