import { Component, EventEmitter, Input, Output, signal } from '@angular/core';
import { FormBuilder, Validators } from '@angular/forms';
import { Observable } from 'rxjs';
import { ApiErrorService } from '../../../../core/http/api-error.service';
import { NotificationService } from '../../../../core/services/notification.service';
import { TaskPriority } from '../../../../core/models/enums';
import { TASK_PRIORITY_OPTIONS } from '../../../../shared/constants/task-priority.presentation';
import { SelectOption } from '../../../../shared/models/select-option.model';
import { ProjectMember } from '../../../members/models/member.models';
import { TasksApiService } from '../../services/tasks-api.service';
import { BoardColumnView } from '../../models/board-view.models';
import { BoardTask } from '../../models/task.models';

@Component({
    selector: 'app-task-form',
    templateUrl: './task-form.component.html'
})
export class TaskFormComponent {
    @Input({ required: true }) projectId!: string;
    @Input() columns: BoardColumnView[] = [];
    @Input() members: ProjectMember[] = [];
    @Output() saved = new EventEmitter<BoardTask>();

    readonly visible = signal(false);
    readonly saving = signal(false);
    readonly editingId = signal<string | null>(null);
    readonly priorityOptions = TASK_PRIORITY_OPTIONS;

    readonly form = this.formBuilder.group({
        title: this.formBuilder.nonNullable.control('', [Validators.required, Validators.maxLength(200)]),
        description: this.formBuilder.nonNullable.control('', [Validators.maxLength(2000)]),
        priority: this.formBuilder.nonNullable.control<TaskPriority>(TaskPriority.Medium, [Validators.required]),
        assigneeUserId: this.formBuilder.control<string | null>(null),
        boardColumnId: this.formBuilder.control<string | null>(null, [Validators.required])
    });

    constructor(
        private readonly formBuilder: FormBuilder,
        private readonly tasksApi: TasksApiService,
        private readonly notification: NotificationService,
        private readonly apiError: ApiErrorService
    ) {}

    get title() {
        return this.form.controls.title;
    }

    get description() {
        return this.form.controls.description;
    }

    get isEditing(): boolean {
        return this.editingId() !== null;
    }

    get assigneeOptions(): SelectOption<string>[] {
        return this.members.map(member => ({ label: member.name, value: member.userId }));
    }

    get columnOptions(): SelectOption<string>[] {
        return this.columns.map(column => ({ label: column.name, value: column.id }));
    }

    openCreate(columnId: string): void {
        this.editingId.set(null);
        this.form.reset({
            title: '',
            description: '',
            priority: TaskPriority.Medium,
            assigneeUserId: null,
            boardColumnId: columnId
        });
        this.visible.set(true);
    }

    openEdit(task: BoardTask): void {
        this.editingId.set(task.id);
        this.form.reset({
            title: task.title,
            description: task.description ?? '',
            priority: task.priority,
            assigneeUserId: task.assigneeUserId,
            boardColumnId: task.boardColumnId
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
        const description = value.description.trim() === '' ? null : value.description;
        this.saving.set(true);

        const editingId = this.editingId();
        const request$: Observable<BoardTask> = editingId
            ? this.tasksApi.updateTask(this.projectId, editingId, {
                  title: value.title,
                  description,
                  priority: value.priority,
                  assigneeUserId: value.assigneeUserId
              })
            : this.tasksApi.createTask(this.projectId, {
                  title: value.title,
                  description,
                  priority: value.priority,
                  assigneeUserId: value.assigneeUserId,
                  boardColumnId: value.boardColumnId as string
              });

        request$.subscribe({
            next: task => {
                this.saving.set(false);
                this.visible.set(false);
                this.notification.success(editingId ? 'Tarea actualizada.' : 'Tarea creada.');
                this.saved.emit(task);
            },
            error: (error: unknown) => {
                const normalized = this.apiError.normalize(error);
                for (const validationError of normalized.validationErrors) {
                    this.form.get(validationError.field)?.setErrors({ server: validationError.messages.join(' ') });
                }
                this.notification.apiError(normalized);
                this.saving.set(false);
            }
        });
    }
}
