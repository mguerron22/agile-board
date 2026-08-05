// Rutas de la aplicación centralizadas para evitar strings dispersos.
export const AppRoutes = {
    login: '/login',
    projects: '/projects',
    projectDetail: (projectId: string): string => `/projects/${projectId}`,
    board: (projectId: string): string => `/projects/${projectId}/board`,
    notFound: '/notfound'
} as const;
