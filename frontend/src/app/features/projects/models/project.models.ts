import { ProjectStatus } from '../../../core/models/enums';
import { ProjectMember } from '../../members/models/member.models';

export interface ProjectSummary {
    id: string;
    name: string;
    description: string | null;
    status: ProjectStatus;
    startDate: string;
    expectedEndDate: string | null;
    ownerUserId: string;
}

export interface ProjectDetail {
    id: string;
    name: string;
    description: string | null;
    startDate: string;
    expectedEndDate: string | null;
    status: ProjectStatus;
    ownerUserId: string;
    createdAt: string;
    updatedAt: string;
    members: ProjectMember[];
}

export interface CreateProjectRequest {
    name: string;
    description: string | null;
    startDate: string;
    expectedEndDate: string | null;
}

export interface UpdateProjectRequest {
    name: string;
    description: string | null;
    startDate: string;
    expectedEndDate: string | null;
    status: ProjectStatus;
}

export interface ProjectFilters {
    pageNumber: number;
    pageSize: number;
    search: string | null;
    status: ProjectStatus | null;
}
