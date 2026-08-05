import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { ApiEndpoints } from '../../../core/constants/api-endpoints';
import { AddProjectMemberRequest, ProjectMember } from '../models/member.models';

/** Acceso HTTP a los endpoints de miembros de un proyecto. */
@Injectable({ providedIn: 'root' })
export class MembersApiService {
    constructor(private readonly http: HttpClient) {}

    getMembers(projectId: string): Observable<ProjectMember[]> {
        return this.http.get<ProjectMember[]>(ApiEndpoints.projects.members(projectId));
    }

    addMember(projectId: string, request: AddProjectMemberRequest): Observable<ProjectMember> {
        return this.http.post<ProjectMember>(ApiEndpoints.projects.members(projectId), request);
    }

    removeMember(projectId: string, userId: string): Observable<void> {
        return this.http.delete<void>(ApiEndpoints.projects.member(projectId, userId));
    }
}
