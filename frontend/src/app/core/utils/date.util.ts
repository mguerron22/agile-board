// Conversión entre Date (usado por p-calendar) y el formato 'yyyy-MM-dd' que el
// backend espera para los campos de tipo date (DateOnly).

export function toDateOnly(value: Date | null | undefined): string | null {
    if (!value) {
        return null;
    }
    const year = value.getFullYear();
    const month = String(value.getMonth() + 1).padStart(2, '0');
    const day = String(value.getDate()).padStart(2, '0');
    return `${year}-${month}-${day}`;
}

export function fromDateOnly(value: string | null | undefined): Date | null {
    if (!value) {
        return null;
    }
    const parts = value.split('-').map(Number);
    if (parts.length !== 3 || parts.some(Number.isNaN)) {
        return null;
    }
    const [year, month, day] = parts;
    return new Date(year, month - 1, day);
}
