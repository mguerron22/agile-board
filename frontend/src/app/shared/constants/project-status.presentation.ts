import { ProjectStatus } from '../../core/models/enums';
import { SelectOption, TagSeverity } from '../models/select-option.model';

// Presentación centralizada del estado del proyecto.
export const PROJECT_STATUS_LABELS: Record<ProjectStatus, string> = {
    [ProjectStatus.Planning]: 'Planificación',
    [ProjectStatus.Active]: 'Activo',
    [ProjectStatus.Completed]: 'Completado',
    [ProjectStatus.Cancelled]: 'Cancelado'
};

export const PROJECT_STATUS_SEVERITY: Record<ProjectStatus, TagSeverity> = {
    [ProjectStatus.Planning]: 'warning',
    [ProjectStatus.Active]: 'success',
    [ProjectStatus.Completed]: 'info',
    [ProjectStatus.Cancelled]: 'danger'
};

export const PROJECT_STATUS_OPTIONS: SelectOption<ProjectStatus>[] = [
    { label: PROJECT_STATUS_LABELS[ProjectStatus.Planning], value: ProjectStatus.Planning },
    { label: PROJECT_STATUS_LABELS[ProjectStatus.Active], value: ProjectStatus.Active },
    { label: PROJECT_STATUS_LABELS[ProjectStatus.Completed], value: ProjectStatus.Completed },
    { label: PROJECT_STATUS_LABELS[ProjectStatus.Cancelled], value: ProjectStatus.Cancelled }
];
