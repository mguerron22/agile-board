// Configuración de desarrollo. `ng build` la reemplaza por environment.prod.ts.
// apiUrl es el ORIGEN del backend; ApiEndpoints le antepone '/api/...'.
export const environment = {
    production: false,
    apiUrl: 'http://localhost:8080',
    signalRUrl: 'http://localhost:8080/hubs/boards'
};
