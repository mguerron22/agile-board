import { Component, DestroyRef, OnDestroy, OnInit, ViewChild, computed, inject, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { Observable } from 'rxjs';
import { ActivatedRoute, Router } from '@angular/router';
import { CdkDragDrop } from '@angular/cdk/drag-drop';
import { FormBuilder } from '@angular/forms';
import { ConfirmationService } from 'primeng/api';
import { ApiErrorService } from '../../../../core/http/api-error.service';
import { NotificationService } from '../../../../core/services/notification.service';
import { AppRoutes } from '../../../../core/constants/app-routes';
import { TaskPriority } from '../../../../core/models/enums';
import { TASK_PRIORITY_OPTIONS } from '../../../../shared/constants/task-priority.presentation';
import { SelectOption } from '../../../../shared/models/select-option.model';
import { FileDownloadService } from '../../../../core/services/file-download.service';
import { DownloadedFile } from '../../../../core/models/downloaded-file.model';
import { ReportsApiService } from '../../../reports/services/reports-api.service';
import { BoardApiService } from '../../services/board-api.service';
import { TasksApiService } from '../../services/tasks-api.service';
import { BoardStateService } from '../../services/board-state.service';
import { BoardRealtimeService } from '../../services/board-realtime.service';
import { RealtimeStatus } from '../../models/board-realtime.models';
import { BoardTask } from '../../models/task.models';
import { TaskFormComponent } from '../../components/task-form/task-form.component';

@Component({
    selector: 'app-board-page',
    templateUrl: './board-page.component.html',
    styleUrls: ['./board-page.component.scss'],
    providers: [BoardStateService]
})
export class BoardPageComponent implements OnInit, OnDestroy {
    @ViewChild(TaskFormComponent) taskForm!: TaskFormComponent;

    readonly priorityOptions = TASK_PRIORITY_OPTIONS;
    readonly downloading = signal(false);
    readonly connectedUserIds = signal<string[]>([]);
    readonly connectedUsers = computed(() => {
        const members = this.state.members();
        return this.connectedUserIds().map(id => members.find(m => m.userId === id)?.name ?? 'Usuario');
    });
    readonly connectedNames = computed(() => this.connectedUsers().join(', '));
    projectId = '';

    private readonly destroyRef = inject(DestroyRef);

    readonly filterForm = this.formBuilder.group({
        search: this.formBuilder.nonNullable.control(''),
        assigneeUserId: this.formBuilder.control<string | null>(null),
        priority: this.formBuilder.control<TaskPriority | null>(null)
    });

    constructor(
        private readonly route: ActivatedRoute,
        private readonly router: Router,
        private readonly boardApi: BoardApiService,
        private readonly tasksApi: TasksApiService,
        readonly state: BoardStateService,
        readonly realtime: BoardRealtimeService,
        private readonly reportsApi: ReportsApiService,
        private readonly fileDownload: FileDownloadService,
        private readonly notification: NotificationService,
        private readonly apiError: ApiErrorService,
        private readonly confirmation: ConfirmationService,
        private readonly formBuilder: FormBuilder
    ) {}

    ngOnInit(): void {
        this.projectId = this.route.snapshot.paramMap.get('projectId') ?? '';
        this.filterForm.valueChanges.pipe(takeUntilDestroyed(this.destroyRef)).subscribe(value => {
            this.state.setFilters({
                search: (value.search ?? '').trim() === '' ? null : (value.search ?? '').trim(),
                assigneeUserId: value.assigneeUserId ?? null,
                priority: value.priority ?? null
            });
        });
        this.loadBoard();
        this.setupRealtime();
    }

    ngOnDestroy(): void {
        void this.realtime.leaveBoard(this.projectId);
        void this.realtime.disconnect();
    }

    statusLabel(status: RealtimeStatus): string {
        switch (status) {
            case 'connected':
                return 'Conectado';
            case 'connecting':
                return 'Conectando…';
            case 'reconnecting':
                return 'Reconectando…';
            default:
                return 'Desconectado';
        }
    }

    /**
     * Suscribe los eventos de SignalR y los aplica al estado mediante mutaciones
     * idempotentes: el "eco" del propio cambio reconcilia al mismo estado final sin
     * duplicar. Al reconectar se recarga el tablero para asegurar consistencia.
     */
    private setupRealtime(): void {
        this.realtime.taskCreated$
            .pipe(takeUntilDestroyed(this.destroyRef))
            .subscribe(task => this.state.upsertTask(task));
        this.realtime.taskUpdated$
            .pipe(takeUntilDestroyed(this.destroyRef))
            .subscribe(task => this.state.upsertTask(task));
        this.realtime.taskDeleted$
            .pipe(takeUntilDestroyed(this.destroyRef))
            .subscribe(event => this.state.removeTask(event.taskId));
        this.realtime.taskMoved$
            .pipe(takeUntilDestroyed(this.destroyRef))
            .subscribe(event =>
                this.state.applyMove(event.taskId, event.sourceColumnId, event.targetColumnId, event.targetPosition)
            );
        this.realtime.columnCreated$
            .pipe(takeUntilDestroyed(this.destroyRef))
            .subscribe(column => this.state.addColumn(column));
        this.realtime.columnUpdated$
            .pipe(takeUntilDestroyed(this.destroyRef))
            .subscribe(column => this.state.updateColumn(column));
        this.realtime.columnDeleted$
            .pipe(takeUntilDestroyed(this.destroyRef))
            .subscribe(event => this.state.removeColumn(event.columnId));
        this.realtime.columnsReordered$
            .pipe(takeUntilDestroyed(this.destroyRef))
            .subscribe(columns => this.state.reorderColumns(columns));
        this.realtime.projectUpdated$
            .pipe(takeUntilDestroyed(this.destroyRef))
            .subscribe(project => this.state.updateProject(project));
        this.realtime.reconnected$
            .pipe(takeUntilDestroyed(this.destroyRef))
            .subscribe(() => {
                this.connectedUserIds.set([]);
                this.loadBoard();
            });

        this.realtime.userJoined$
            .pipe(takeUntilDestroyed(this.destroyRef))
            .subscribe(event =>
                this.connectedUserIds.update(ids => (ids.includes(event.userId) ? ids : [...ids, event.userId]))
            );
        this.realtime.userLeft$
            .pipe(takeUntilDestroyed(this.destroyRef))
            .subscribe(event => this.connectedUserIds.update(ids => ids.filter(id => id !== event.userId)));

        void this.realtime.connect().then(() => this.realtime.joinBoard(this.projectId));
    }

    get assigneeOptions(): SelectOption<string>[] {
        return this.state.members().map(member => ({ label: member.name, value: member.userId }));
    }

    loadBoard(): void {
        this.state.setLoading(true);
        this.boardApi.getBoard(this.projectId).subscribe({
            next: board => {
                this.state.setBoard(board);
                this.state.setLoading(false);
            },
            error: (error: unknown) => {
                this.state.setLoading(false);
                this.notification.apiError(this.apiError.normalize(error));
                void this.router.navigateByUrl(AppRoutes.projects);
            }
        });
    }

    clearFilters(): void {
        this.filterForm.reset({ search: '', assigneeUserId: null, priority: null });
    }

    downloadPdf(): void {
        this.download(this.reportsApi.downloadPdf(this.projectId, this.state.filters()));
    }

    downloadExcel(): void {
        this.download(this.reportsApi.downloadExcel(this.projectId, this.state.filters()));
    }

    private download(request: Observable<DownloadedFile>): void {
        this.downloading.set(true);
        request.subscribe({
            next: file => {
                this.fileDownload.save(file);
                this.downloading.set(false);
            },
            error: (error: unknown) => {
                this.notification.apiError(this.apiError.normalize(error));
                this.downloading.set(false);
            }
        });
    }

    back(): void {
        void this.router.navigateByUrl(AppRoutes.projectDetail(this.projectId));
    }

    addTask(columnId: string): void {
        this.taskForm.openCreate(columnId);
    }

    editTask(task: BoardTask): void {
        this.taskForm.openEdit(task);
    }

    onTaskSaved(task: BoardTask): void {
        this.state.upsertTask(task);
    }

    confirmDelete(task: BoardTask): void {
        this.confirmation.confirm({
            header: 'Eliminar tarea',
            message: `¿Eliminar la tarea "${task.title}"?`,
            icon: 'pi pi-exclamation-triangle',
            acceptLabel: 'Eliminar',
            rejectLabel: 'Cancelar',
            acceptButtonStyleClass: 'p-button-danger',
            accept: () => this.deleteTask(task)
        });
    }

    /** Drag & drop optimista con reversión: se aplica el movimiento en memoria y se
     * persiste; si el backend falla, se restaura exactamente el estado previo. */
    onTaskDropped(event: CdkDragDrop<BoardTask[]>): void {
        const sourceColumnId = event.previousContainer.id;
        const targetColumnId = event.container.id;
        const targetPosition = event.currentIndex;

        if (sourceColumnId === targetColumnId && event.previousIndex === event.currentIndex) {
            return;
        }

        const task = event.item.data as BoardTask;
        const snapshot = this.state.snapshot();

        this.state.applyMove(task.id, sourceColumnId, targetColumnId, targetPosition);
        this.state.setSaving(true);

        this.tasksApi.moveTask(this.projectId, task.id, { targetColumnId, targetPosition }).subscribe({
            next: () => this.state.setSaving(false),
            error: (error: unknown) => {
                this.state.restore(snapshot);
                this.state.setSaving(false);
                this.notification.apiError(this.apiError.normalize(error));
            }
        });
    }

    private deleteTask(task: BoardTask): void {
        this.tasksApi.deleteTask(this.projectId, task.id).subscribe({
            next: () => {
                this.state.removeTask(task.id);
                this.notification.success('Tarea eliminada.');
            },
            error: (error: unknown) => this.notification.apiError(this.apiError.normalize(error))
        });
    }
}
