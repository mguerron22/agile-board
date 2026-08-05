import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { ApiEndpoints } from '../../../core/constants/api-endpoints';
import {
    BoardColumn,
    CreateBoardColumnRequest,
    ReorderColumnsRequest,
    UpdateBoardColumnRequest
} from '../models/board.models';

/** Acceso HTTP a los endpoints de columnas. */
@Injectable({ providedIn: 'root' })
export class ColumnsApiService {
    constructor(private readonly http: HttpClient) {}

    getColumns(projectId: string): Observable<BoardColumn[]> {
        return this.http.get<BoardColumn[]>(ApiEndpoints.projects.columns(projectId));
    }

    createColumn(projectId: string, request: CreateBoardColumnRequest): Observable<BoardColumn> {
        return this.http.post<BoardColumn>(ApiEndpoints.projects.columns(projectId), request);
    }

    updateColumn(
        projectId: string,
        columnId: string,
        request: UpdateBoardColumnRequest
    ): Observable<BoardColumn> {
        return this.http.put<BoardColumn>(ApiEndpoints.projects.column(projectId, columnId), request);
    }

    deleteColumn(projectId: string, columnId: string): Observable<void> {
        return this.http.delete<void>(ApiEndpoints.projects.column(projectId, columnId));
    }

    reorderColumns(projectId: string, request: ReorderColumnsRequest): Observable<void> {
        return this.http.put<void>(ApiEndpoints.projects.reorderColumns(projectId), request);
    }
}
