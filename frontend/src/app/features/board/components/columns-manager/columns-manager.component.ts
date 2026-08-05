import { Component, Input, OnInit, ViewChild, signal } from '@angular/core';
import { CdkDragDrop, moveItemInArray } from '@angular/cdk/drag-drop';
import { ConfirmationService } from 'primeng/api';
import { ApiErrorService } from '../../../../core/http/api-error.service';
import { NotificationService } from '../../../../core/services/notification.service';
import { ColumnsApiService } from '../../services/columns-api.service';
import { BoardColumn } from '../../models/board.models';
import { ColumnFormComponent } from '../column-form/column-form.component';

@Component({
    selector: 'app-columns-manager',
    templateUrl: './columns-manager.component.html',
    styleUrls: ['./columns-manager.component.scss']
})
export class ColumnsManagerComponent implements OnInit {
    @Input({ required: true }) projectId!: string;
    @ViewChild(ColumnFormComponent) columnForm!: ColumnFormComponent;

    readonly columns = signal<BoardColumn[]>([]);
    readonly loading = signal(false);
    readonly saving = signal(false);

    constructor(
        private readonly columnsApi: ColumnsApiService,
        private readonly confirmation: ConfirmationService,
        private readonly notification: NotificationService,
        private readonly apiError: ApiErrorService
    ) {}

    ngOnInit(): void {
        this.load();
    }

    load(): void {
        this.loading.set(true);
        this.columnsApi.getColumns(this.projectId).subscribe({
            next: columns => {
                this.columns.set(columns);
                this.loading.set(false);
            },
            error: (error: unknown) => {
                this.notification.apiError(this.apiError.normalize(error));
                this.loading.set(false);
            }
        });
    }

    openCreate(): void {
        this.columnForm.openCreate();
    }

    openEdit(column: BoardColumn): void {
        this.columnForm.openEdit(column);
    }

    onSaved(): void {
        this.load();
    }

    confirmDelete(column: BoardColumn): void {
        this.confirmation.confirm({
            header: 'Eliminar columna',
            message: `¿Eliminar la columna "${column.name}"?`,
            icon: 'pi pi-exclamation-triangle',
            acceptLabel: 'Eliminar',
            rejectLabel: 'Cancelar',
            acceptButtonStyleClass: 'p-button-danger',
            accept: () => this.deleteColumn(column)
        });
    }

    /**
     * Reordenamiento optimista con reversión: se guarda una copia previa, se aplica
     * el movimiento en memoria y se persiste. Si el backend falla, se restaura la
     * copia exactamente y se informa.
     */
    drop(event: CdkDragDrop<BoardColumn[]>): void {
        if (event.previousIndex === event.currentIndex || this.saving()) {
            return;
        }

        const snapshot = this.columns();
        const reordered = [...snapshot];
        moveItemInArray(reordered, event.previousIndex, event.currentIndex);
        this.columns.set(reordered);

        const request = {
            columns: reordered.map((column, index) => ({ columnId: column.id, position: index }))
        };

        this.saving.set(true);
        this.columnsApi.reorderColumns(this.projectId, request).subscribe({
            next: () => {
                this.columns.set(reordered.map((column, index) => ({ ...column, position: index })));
                this.saving.set(false);
            },
            error: (error: unknown) => {
                this.columns.set(snapshot);
                this.notification.apiError(this.apiError.normalize(error));
                this.saving.set(false);
            }
        });
    }

    private deleteColumn(column: BoardColumn): void {
        this.columnsApi.deleteColumn(this.projectId, column.id).subscribe({
            next: () => {
                this.notification.success('Columna eliminada.');
                this.load();
            },
            error: (error: unknown) => this.notification.apiError(this.apiError.normalize(error))
        });
    }
}
