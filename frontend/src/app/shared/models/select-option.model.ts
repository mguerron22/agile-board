// Opción tipada para dropdowns/selects de PrimeNG.
export interface SelectOption<T> {
    label: string;
    value: T;
}

// Severidades válidas del p-tag de PrimeNG 17.
export type TagSeverity = 'success' | 'info' | 'warning' | 'danger';
