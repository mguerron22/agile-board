// Configuración de producción. En contenedores, el navegador consume la API y
// SignalR en el mismo origen a través de Nginx (/api y /hubs). apiUrl vacío =>
// ApiEndpoints genera rutas relativas '/api/...'.
export const environment = {
    production: true,
    apiUrl: '',
    signalRUrl: '/hubs/boards'
};
