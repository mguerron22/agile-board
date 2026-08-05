import { AbstractControl, ValidationErrors, ValidatorFn } from '@angular/forms';

/**
 * Valida que la fecha final (endKey) no sea anterior a la inicial (startKey).
 * Se aplica a nivel de FormGroup. Devuelve { dateRange: true } si es inválida.
 */
export function dateRangeValidator(startKey: string, endKey: string): ValidatorFn {
    return (group: AbstractControl): ValidationErrors | null => {
        const start = group.get(startKey)?.value as Date | null;
        const end = group.get(endKey)?.value as Date | null;

        if (start instanceof Date && end instanceof Date && end < start) {
            return { dateRange: true };
        }
        return null;
    };
}
