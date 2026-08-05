import { Injectable, signal } from '@angular/core';
import { HubConnection, HubConnectionBuilder, HubConnectionState } from '@microsoft/signalr';
import { Observable, Subject } from 'rxjs';
import { environment } from '../../../../environments/environment';
import { TokenStorageService } from '../../../core/auth/token-storage.service';
import { ProjectSummary } from '../../projects/models/project.models';
import { BoardColumn } from '../models/board.models';
import { BoardTask } from '../models/task.models';
import {
    BoardUserEvent,
    ColumnDeletedEvent,
    RealtimeStatus,
    TaskDeletedEvent,
    TaskMovedEvent
} from '../models/board-realtime.models';

/**
 * Servicio especializado de tiempo real del tablero. Aísla la conexión SignalR del
 * componente. Usa el mismo JWT de la API (accessTokenFactory) y reconexión
 * automática. Al reconectar, vuelve a unirse al tablero actual y notifica para que
 * la vista se reconcilie. Expone los eventos como observables tipados.
 */
@Injectable({ providedIn: 'root' })
export class BoardRealtimeService {
    private connection: HubConnection | null = null;
    private currentProjectId: string | null = null;

    private readonly _status = signal<RealtimeStatus>('disconnected');
    readonly status = this._status.asReadonly();

    private readonly projectUpdatedSubject = new Subject<ProjectSummary>();
    private readonly columnCreatedSubject = new Subject<BoardColumn>();
    private readonly columnUpdatedSubject = new Subject<BoardColumn>();
    private readonly columnDeletedSubject = new Subject<ColumnDeletedEvent>();
    private readonly columnsReorderedSubject = new Subject<BoardColumn[]>();
    private readonly taskCreatedSubject = new Subject<BoardTask>();
    private readonly taskUpdatedSubject = new Subject<BoardTask>();
    private readonly taskDeletedSubject = new Subject<TaskDeletedEvent>();
    private readonly taskMovedSubject = new Subject<TaskMovedEvent>();
    private readonly userJoinedSubject = new Subject<BoardUserEvent>();
    private readonly userLeftSubject = new Subject<BoardUserEvent>();
    private readonly reconnectedSubject = new Subject<void>();

    readonly projectUpdated$: Observable<ProjectSummary> = this.projectUpdatedSubject.asObservable();
    readonly columnCreated$: Observable<BoardColumn> = this.columnCreatedSubject.asObservable();
    readonly columnUpdated$: Observable<BoardColumn> = this.columnUpdatedSubject.asObservable();
    readonly columnDeleted$: Observable<ColumnDeletedEvent> = this.columnDeletedSubject.asObservable();
    readonly columnsReordered$: Observable<BoardColumn[]> = this.columnsReorderedSubject.asObservable();
    readonly taskCreated$: Observable<BoardTask> = this.taskCreatedSubject.asObservable();
    readonly taskUpdated$: Observable<BoardTask> = this.taskUpdatedSubject.asObservable();
    readonly taskDeleted$: Observable<TaskDeletedEvent> = this.taskDeletedSubject.asObservable();
    readonly taskMoved$: Observable<TaskMovedEvent> = this.taskMovedSubject.asObservable();
    readonly userJoined$: Observable<BoardUserEvent> = this.userJoinedSubject.asObservable();
    readonly userLeft$: Observable<BoardUserEvent> = this.userLeftSubject.asObservable();
    readonly reconnected$: Observable<void> = this.reconnectedSubject.asObservable();

    constructor(private readonly tokenStorage: TokenStorageService) {}

    async connect(): Promise<void> {
        if (this.connection && this.connection.state === HubConnectionState.Connected) {
            return;
        }

        const connection = new HubConnectionBuilder()
            .withUrl(environment.signalRUrl, {
                accessTokenFactory: () => this.tokenStorage.getToken() ?? ''
            })
            .withAutomaticReconnect()
            .build();

        this.registerHandlers(connection);

        connection.onreconnecting(() => this._status.set('reconnecting'));
        connection.onreconnected(async () => {
            this._status.set('connected');
            if (this.currentProjectId) {
                await connection.invoke('JoinBoard', this.currentProjectId);
            }
            this.reconnectedSubject.next();
        });
        connection.onclose(() => this._status.set('disconnected'));

        this.connection = connection;
        this._status.set('connecting');

        try {
            await connection.start();
            this._status.set('connected');
        } catch {
            this._status.set('disconnected');
        }
    }

    async joinBoard(projectId: string): Promise<void> {
        this.currentProjectId = projectId;
        if (this.connection && this.connection.state === HubConnectionState.Connected) {
            await this.connection.invoke('JoinBoard', projectId);
        }
    }

    async leaveBoard(projectId: string): Promise<void> {
        if (this.connection && this.connection.state === HubConnectionState.Connected) {
            try {
                await this.connection.invoke('LeaveBoard', projectId);
            } catch {
                // La conexión pudo cerrarse; se ignora.
            }
        }
        if (this.currentProjectId === projectId) {
            this.currentProjectId = null;
        }
    }

    async disconnect(): Promise<void> {
        this.currentProjectId = null;
        if (this.connection) {
            try {
                await this.connection.stop();
            } catch {
                // Se ignora cualquier error al cerrar.
            }
            this.connection = null;
        }
        this._status.set('disconnected');
    }

    private registerHandlers(connection: HubConnection): void {
        connection.on('ProjectUpdated', (project: ProjectSummary) => this.projectUpdatedSubject.next(project));
        connection.on('ColumnCreated', (column: BoardColumn) => this.columnCreatedSubject.next(column));
        connection.on('ColumnUpdated', (column: BoardColumn) => this.columnUpdatedSubject.next(column));
        connection.on('ColumnDeleted', (event: ColumnDeletedEvent) => this.columnDeletedSubject.next(event));
        connection.on('ColumnsReordered', (columns: BoardColumn[]) => this.columnsReorderedSubject.next(columns));
        connection.on('TaskCreated', (task: BoardTask) => this.taskCreatedSubject.next(task));
        connection.on('TaskUpdated', (task: BoardTask) => this.taskUpdatedSubject.next(task));
        connection.on('TaskDeleted', (event: TaskDeletedEvent) => this.taskDeletedSubject.next(event));
        connection.on('TaskMoved', (event: TaskMovedEvent) => this.taskMovedSubject.next(event));
        connection.on('UserJoinedBoard', (event: BoardUserEvent) => this.userJoinedSubject.next(event));
        connection.on('UserLeftBoard', (event: BoardUserEvent) => this.userLeftSubject.next(event));
    }
}
