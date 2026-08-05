// Payloads de los eventos de SignalR emitidos por el backend.

export type RealtimeStatus = 'disconnected' | 'connecting' | 'connected' | 'reconnecting';

export interface ColumnDeletedEvent {
    projectId: string;
    columnId: string;
}

export interface TaskDeletedEvent {
    projectId: string;
    taskId: string;
}

export interface TaskMovedEvent {
    taskId: string;
    sourceColumnId: string;
    targetColumnId: string;
    targetPosition: number;
}

export interface BoardUserEvent {
    projectId: string;
    userId: string;
}
