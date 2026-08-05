import { Component, EventEmitter, Input, Output, signal } from '@angular/core';
import { FormBuilder, Validators } from '@angular/forms';
import { Observable } from 'rxjs';
import { ApiErrorService } from '../../../../core/http/api-error.service';
import { NotificationService } from '../../../../core/services/notification.service';
import { ColumnsApiService } from '../../services/columns-api.service';
import { BoardColumn } from '../../models/board.models';

@Component({
    selector: 'app-column-form',
    templateUrl: './column-form.component.html'
})
export class ColumnFormComponent {
    @Input({ required: true }) projectId!: string;
    @Output() saved = new EventEmitter<void>();

    readonly visible = signal(false);
    readonly saving = signal(false);
    readonly editingId = signal<string | null>(null);

    readonly form = this.formBuilder.group({
        name: this.formBuilder.nonNullable.control('', [Validators.required, Validators.maxLength(100)])
    });

    constructor(
        private readonly formBuilder: FormBuilder,
        private readonly columnsApi: ColumnsApiService,
        private readonly notification: NotificationService,
        private readonly apiError: ApiErrorService
    ) {}

    get name() {
        return this.form.controls.name;
    }

    get isEditing(): boolean {
        return this.editingId() !== null;
    }

    openCreate(): void {
        this.editingId.set(null);
        this.form.reset({ name: '' });
        this.visible.set(true);
    }

    openEdit(column: BoardColumn): void {
        this.editingId.set(column.id);
        this.form.reset({ name: column.name });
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

        const name = this.form.getRawValue().name;
        this.saving.set(true);

        const editingId = this.editingId();
        const request$: Observable<BoardColumn> = editingId
            ? this.columnsApi.updateColumn(this.projectId, editingId, { name })
            : this.columnsApi.createColumn(this.projectId, { name });

        request$.subscribe({
            next: () => {
                this.saving.set(false);
                this.visible.set(false);
                this.notification.success(editingId ? 'Columna actualizada.' : 'Columna creada.');
                this.saved.emit();
            },
            error: (error: unknown) => {
                const normalized = this.apiError.normalize(error);
                for (const validationError of normalized.validationErrors) {
                    if (validationError.field === 'name') {
                        this.name.setErrors({ server: validationError.messages.join(' ') });
                    }
                }
                this.notification.apiError(normalized);
                this.saving.set(false);
            }
        });
    }
}
