import { TaskPriority } from '../../../core/models/enums';

export interface BoardTask {
    id: string;
    title: string;
    description: string | null;
    priority: TaskPriority;
    assigneeUserId: string | null;
    assigneeName: string | null;
    boardColumnId: string;
    position: number;
    createdAt: string;
    updatedAt: string;
}

export interface CreateBoardTaskRequest {
    title: string;
    description: string | null;
    priority: TaskPriority;
    assigneeUserId: string | null;
    boardColumnId: string;
}

export interface UpdateBoardTaskRequest {
    title: string;
    description: string | null;
    priority: TaskPriority;
    assigneeUserId: string | null;
}

export interface MoveBoardTaskRequest {
    targetColumnId: string;
    targetPosition: number;
}

export interface TaskFilters {
    assigneeUserId: string | null;
    priority: TaskPriority | null;
    search: string | null;
}
