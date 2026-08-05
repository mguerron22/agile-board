import { Component, Input } from '@angular/core';
import { ProjectStatus } from '../../../core/models/enums';
import { PROJECT_STATUS_LABELS, PROJECT_STATUS_SEVERITY } from '../../constants/project-status.presentation';
import { TagSeverity } from '../../models/select-option.model';

@Component({
    selector: 'app-status-tag',
    template: `<p-tag [value]="label" [severity]="severity"></p-tag>`
})
export class StatusTagComponent {
    @Input({ required: true }) status!: ProjectStatus;

    get label(): string {
        return PROJECT_STATUS_LABELS[this.status];
    }

    get severity(): TagSeverity {
        return PROJECT_STATUS_SEVERITY[this.status];
    }
}
