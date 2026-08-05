import { Component, EventEmitter, Output, signal } from '@angular/core';
import { FormBuilder, Validators } from '@angular/forms';
import { Observable } from 'rxjs';
import { ProjectStatus } from '../../../../core/models/enums';
import { ApiErrorService } from '../../../../core/http/api-error.service';
import { NotificationService } from '../../../../core/services/notification.service';
import { fromDateOnly, toDateOnly } from '../../../../core/utils/date.util';
import { PROJECT_STATUS_OPTIONS } from '../../../../shared/constants/project-status.presentation';
import { dateRangeValidator } from '../../../../shared/validators/date-range.validator';
import { ProjectsApiService } from '../../services/projects-api.service';
import { ProjectDetail } from '../../models/project.models';

@Component({
    selector: 'app-project-form',
    templateUrl: './project-form.component.html'
})
export class ProjectFormComponent {
    @Output() saved = new EventEmitter<ProjectDetail>();

    readonly visible = signal(false);
    readonly saving = signal(false);
    readonly editingId = signal<string | null>(null);
    readonly statusOptions = PROJECT_STATUS_OPTIONS;

    readonly form = this.formBuilder.group(
        {
            name: this.formBuilder.nonNullable.control('', [Validators.required, Validators.maxLength(200)]),
            description: this.formBuilder.nonNullable.control('', [Validators.maxLength(2000)]),
            startDate: this.formBuilder.control<Date | null>(null, [Validators.required]),
            expectedEndDate: this.formBuilder.control<Date | null>(null),
            status: this.formBuilder.nonNullable.control<ProjectStatus>(ProjectStatus.Planning, [Validators.required])
        },
        { validators: dateRangeValidator('startDate', 'expectedEndDate') }
    );

    constructor(
        private readonly formBuilder: FormBuilder,
        private readonly projectsApi: ProjectsApiService,
        private readonly notification: NotificationService,
        private readonly apiError: ApiErrorService
    ) {}

    get name() {
        return this.form.controls.name;
    }

    get description() {
        return this.form.controls.description;
    }

    get startDate() {
        return this.form.controls.startDate;
    }

    get isEditing(): boolean {
        return this.editingId() !== null;
    }

    openCreate(): void {
        this.editingId.set(null);
        this.form.reset({
            name: '',
            description: '',
            startDate: null,
            expectedEndDate: null,
            status: ProjectStatus.Planning
        });
        this.visible.set(true);
    }

    openEdit(project: ProjectDetail): void {
        this.editingId.set(project.id);
        this.form.reset({
            name: project.name,
            description: project.description ?? '',
            startDate: fromDateOnly(project.startDate),
            expectedEndDate: fromDateOnly(project.expectedEndDate),
            status: project.status
        });
        this.visible.set(true);
    }

    close(): void {
        this.visible.set(false);
    }

    submit(): void {
        if (this.form.invalid || this.saving()) {
            this.form.markAllAsTouched();
            return;
        }

        const value = this.form.getRawValue();
        const startDate = toDateOnly(value.startDate);
        if (startDate === null) {
            this.startDate.setErrors({ required: true });
            return;
        }
        const expectedEndDate = toDateOnly(value.expectedEndDate);

        this.saving.set(true);

        const editingId = this.editingId();
        const request$: Observable<ProjectDetail> = editingId
            ? this.projectsApi.updateProject(editingId, {
                  name: value.name,
                  description: value.description.trim() === '' ? null : value.description,
                  startDate,
                  expectedEndDate,
                  status: value.status
              })
            : this.projectsApi.createProject({
                  name: value.name,
                  description: value.description.trim() === '' ? null : value.description,
                  startDate,
                  expectedEndDate
              });

        request$.subscribe({
            next: project => {
                this.saving.set(false);
                this.visible.set(false);
                this.notification.success(
                    editingId ? 'Proyecto actualizado.' : 'Proyecto creado.'
                );
                this.saved.emit(project);
            },
            error: (error: unknown) => this.handleError(error)
        });
    }

    private handleError(error: unknown): void {
        const normalized = this.apiError.normalize(error);
        for (const validationError of normalized.validationErrors) {
            const control = this.form.get(validationError.field);
            control?.setErrors({ server: validationError.messages.join(' ') });
        }
        this.notification.apiError(normalized);
        this.saving.set(false);
    }
}
