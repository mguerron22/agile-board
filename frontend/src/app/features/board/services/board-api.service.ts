import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { ApiEndpoints } from '../../../core/constants/api-endpoints';
import { BoardView } from '../models/board-view.models';

/** Acceso HTTP al endpoint del tablero completo. */
@Injectable({ providedIn: 'root' })
export class BoardApiService {
    constructor(private readonly http: HttpClient) {}

    getBoard(projectId: string): Observable<BoardView> {
        return this.http.get<BoardView>(ApiEndpoints.projects.board(projectId));
    }
}
