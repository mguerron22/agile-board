import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { ApiEndpoints } from '../../../core/constants/api-endpoints';
import { PagedResponse } from '../../../core/models/paged-response.model';
import { buildHttpParams } from '../../../core/utils/http-params.util';
import {
    CreateProjectRequest,
    ProjectDetail,
    ProjectFilters,
    ProjectSummary,
    UpdateProjectRequest
} from '../models/project.models';

/** Acceso HTTP a los endpoints de proyectos. Devuelve observables tipados. */
@Injectable({ providedIn: 'root' })
export class ProjectsApiService {
    constructor(private readonly http: HttpClient) {}

    getProjects(filters: ProjectFilters): Observable<PagedResponse<ProjectSummary>> {
        const params = buildHttpParams({
            pageNumber: filters.pageNumber,
            pageSize: filters.pageSize,
            search: filters.search,
            status: filters.status
        });
        return this.http.get<PagedResponse<ProjectSummary>>(ApiEndpoints.projects.list(), { params });
    }

    getProject(projectId: string): Observable<ProjectDetail> {
        return this.http.get<ProjectDetail>(ApiEndpoints.projects.byId(projectId));
    }

    createProject(request: CreateProjectRequest): Observable<ProjectDetail> {
        return this.http.post<ProjectDetail>(ApiEndpoints.projects.list(), request);
    }

    updateProject(projectId: string, request: UpdateProjectRequest): Observable<ProjectDetail> {
        return this.http.put<ProjectDetail>(ApiEndpoints.projects.byId(projectId), request);
    }

    deleteProject(projectId: string): Observable<void> {
        return this.http.delete<void>(ApiEndpoints.projects.byId(projectId));
    }
}
