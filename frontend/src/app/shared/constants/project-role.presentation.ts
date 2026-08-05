import { ProjectRole } from '../../core/models/enums';

// Presentación centralizada del rol del miembro.
export const PROJECT_ROLE_LABELS: Record<ProjectRole, string> = {
    [ProjectRole.Owner]: 'Propietario',
    [ProjectRole.Member]: 'Miembro'
};
