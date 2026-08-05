import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { ApiEndpoints } from '../../../core/constants/api-endpoints';
import { buildHttpParams } from '../../../core/utils/http-params.util';
import {
    BoardTask,
    CreateBoardTaskRequest,
    MoveBoardTaskRequest,
    TaskFilters,
    UpdateBoardTaskRequest
} from '../models/task.models';

/** Acceso HTTP a los endpoints de tareas. */
@Injectable({ providedIn: 'root' })
export class TasksApiService {
    constructor(private readonly http: HttpClient) {}

    getTasks(projectId: string, filters: TaskFilters): Observable<BoardTask[]> {
        const params = buildHttpParams({
            assigneeUserId: filters.assigneeUserId,
            priority: filters.priority,
            search: filters.search
        });
        return this.http.get<BoardTask[]>(ApiEndpoints.projects.tasks(projectId), { params });
    }

    getTask(projectId: string, taskId: string): Observable<BoardTask> {
        return this.http.get<BoardTask>(ApiEndpoints.projects.task(projectId, taskId));
    }

    createTask(projectId: string, request: CreateBoardTaskRequest): Observable<BoardTask> {
        return this.http.post<BoardTask>(ApiEndpoints.projects.tasks(projectId), request);
    }

    updateTask(projectId: string, taskId: string, request: UpdateBoardTaskRequest): Observable<BoardTask> {
        return this.http.put<BoardTask>(ApiEndpoints.projects.task(projectId, taskId), request);
    }

    deleteTask(projectId: string, taskId: string): Observable<void> {
        return this.http.delete<void>(ApiEndpoints.projects.task(projectId, taskId));
    }

    moveTask(projectId: string, taskId: string, request: MoveBoardTaskRequest): Observable<void> {
        return this.http.put<void>(ApiEndpoints.projects.moveTask(projectId, taskId), request);
    }
}
