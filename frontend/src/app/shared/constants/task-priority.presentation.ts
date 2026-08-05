import { TaskPriority } from '../../core/models/enums';
import { SelectOption, TagSeverity } from '../models/select-option.model';

// Presentación centralizada de la prioridad (etiqueta en español, severidad, orden).
export const TASK_PRIORITY_LABELS: Record<TaskPriority, string> = {
    [TaskPriority.Low]: 'Baja',
    [TaskPriority.Medium]: 'Media',
    [TaskPriority.High]: 'Alta',
    [TaskPriority.Critical]: 'Crítica'
};

export const TASK_PRIORITY_SEVERITY: Record<TaskPriority, TagSeverity> = {
    [TaskPriority.Low]: 'success',
    [TaskPriority.Medium]: 'info',
    [TaskPriority.High]: 'warning',
    [TaskPriority.Critical]: 'danger'
};

export const TASK_PRIORITY_ORDER: Record<TaskPriority, number> = {
    [TaskPriority.Low]: 0,
    [TaskPriority.Medium]: 1,
    [TaskPriority.High]: 2,
    [TaskPriority.Critical]: 3
};

export const TASK_PRIORITY_OPTIONS: SelectOption<TaskPriority>[] = [
    { label: TASK_PRIORITY_LABELS[TaskPriority.Low], value: TaskPriority.Low },
    { label: TASK_PRIORITY_LABELS[TaskPriority.Medium], value: TaskPriority.Medium },
    { label: TASK_PRIORITY_LABELS[TaskPriority.High], value: TaskPriority.High },
    { label: TASK_PRIORITY_LABELS[TaskPriority.Critical], value: TaskPriority.Critical }
];
