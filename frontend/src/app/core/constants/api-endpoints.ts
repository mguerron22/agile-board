import { environment } from '../../../environments/environment';

// Construcción centralizada de URLs. `apiUrl` es el origen del backend; aquí se
// antepone '/api'. En producción apiUrl = '' => rutas relativas servidas por Nginx.
const apiBase = `${environment.apiUrl}/api`;

export const ApiEndpoints = {
    auth: {
        login: (): string => `${apiBase}/auth/login`,
        me: (): string => `${apiBase}/auth/me`
    },
    projects: {
        list: (): string => `${apiBase}/projects`,
        byId: (projectId: string): string => `${apiBase}/projects/${projectId}`,
        board: (projectId: string): string => `${apiBase}/projects/${projectId}/board`,
        members: (projectId: string): string => `${apiBase}/projects/${projectId}/members`,
        member: (projectId: string, userId: string): string =>
            `${apiBase}/projects/${projectId}/members/${userId}`,
        columns: (projectId: string): string => `${apiBase}/projects/${projectId}/columns`,
        column: (projectId: string, columnId: string): string =>
            `${apiBase}/projects/${projectId}/columns/${columnId}`,
        reorderColumns: (projectId: string): string =>
            `${apiBase}/projects/${projectId}/columns/reorder`,
        tasks: (projectId: string): string => `${apiBase}/projects/${projectId}/tasks`,
        task: (projectId: string, taskId: string): string =>
            `${apiBase}/projects/${projectId}/tasks/${taskId}`,
        moveTask: (projectId: string, taskId: string): string =>
            `${apiBase}/projects/${projectId}/tasks/${taskId}/move`,
        reportPdf: (projectId: string): string =>
            `${apiBase}/projects/${projectId}/reports/pdf`,
        reportExcel: (projectId: string): string =>
            `${apiBase}/projects/${projectId}/reports/excel`
    },
    health: (): string => `${environment.apiUrl}/health`
} as const;
