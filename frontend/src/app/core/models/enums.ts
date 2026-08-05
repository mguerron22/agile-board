// Enumeraciones alineadas 1:1 con los valores string del backend
// (JsonStringEnumConverter). No se traducen los valores enviados/recibidos.

export enum ProjectStatus {
    Planning = 'Planning',
    Active = 'Active',
    Completed = 'Completed',
    Cancelled = 'Cancelled'
}

export enum TaskPriority {
    Low = 'Low',
    Medium = 'Medium',
    High = 'High',
    Critical = 'Critical'
}

export enum ProjectRole {
    Owner = 'Owner',
    Member = 'Member'
}
