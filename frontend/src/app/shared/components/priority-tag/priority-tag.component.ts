import { Component, Input } from '@angular/core';
import { TaskPriority } from '../../../core/models/enums';
import { TASK_PRIORITY_LABELS, TASK_PRIORITY_SEVERITY } from '../../constants/task-priority.presentation';
import { TagSeverity } from '../../models/select-option.model';

@Component({
    selector: 'app-priority-tag',
    template: `<p-tag [value]="label" [severity]="severity"></p-tag>`
})
export class PriorityTagComponent {
    @Input({ required: true }) priority!: TaskPriority;

    get label(): string {
        return TASK_PRIORITY_LABELS[this.priority];
    }

    get severity(): TagSeverity {
        return TASK_PRIORITY_SEVERITY[this.priority];
    }
}
