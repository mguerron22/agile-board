# AgileBoard — Frontend (`agile-board-web`)

SPA de gestión de proyectos **Scrum** y tableros **Kanban**, construida sobre la plantilla **Sakai (PrimeNG)** con **Angular 17**, conectada al backend **.NET 8** de la solución AgileBoard.

---

## 1. Descripción

Aplicación de página única que permite iniciar sesión (JWT), listar proyectos con paginación/filtros en servidor, administrar proyectos, miembros y columnas, y operar un tablero Kanban con **drag & drop optimista**, **sincronización en tiempo real (SignalR)** y **descarga de reportes PDF/Excel**. No contiene lógica de negocio: se adapta a los contratos reales del backend.

## 2. Stack tecnológico

Angular 17 · TypeScript (estricto) · SCSS · PrimeNG 17 · PrimeIcons · plantilla Sakai · Angular Router · HttpClient · Reactive Forms · Angular CDK (drag & drop) · `@microsoft/signalr` · RxJS · Angular Signals · Jasmine/Karma · Docker · Nginx.

## 3. Versión de Node

**Node 20.x** (probado con 20.20.0) y npm 10. Angular 17 requiere Node `^18.13 || ^20.9`.

## 4. Instalación

```bash
cd frontend
npm ci        # o npm install
```

## 5. Ejecución local

Requiere el backend accesible en `http://localhost:8080` (ver README del backend / `docker compose up`).

```bash
npm start
```

App en `http://localhost:4200`. Credenciales de desarrollo: `admin@agileboard.local` / `Admin123*` (y `member@agileboard.local` / `Member123*`).

## 6. Construcción

```bash
npm run build            # build de producción (usa environment.prod.ts) → dist/sakai-ng
```

## 7. Pruebas

```bash
CHROME_BIN="C:/Program Files/Google/Chrome/Application/chrome.exe" \
npm test -- --watch=false --browsers=ChromeHeadlessCI
```

14 pruebas (Jasmine/Karma): estado del tablero (movimiento/ reversión/ no-duplicación), autenticación, interceptor, guard y descarga de reportes.

## 8. Configuración de entornos

Las URLs viven **solo** en `src/environments/`:

```typescript
// environment.ts (desarrollo)
export const environment = { production: false, apiUrl: 'http://localhost:8080', signalRUrl: 'http://localhost:8080/hubs/boards' };

// environment.prod.ts (producción, tras Nginx)
export const environment = { production: true, apiUrl: '', signalRUrl: '/hubs/boards' };
```

`apiUrl` es el **origen** del backend; `ApiEndpoints` le antepone `/api`. En producción `apiUrl=''` → rutas relativas que Nginx enruta. **No hay URLs incrustadas** en componentes, servicios, guards, interceptores ni plantillas. Configuración central en `core/constants/`: `ApiEndpoints`, `AppRoutes`, `StorageKeys`.

### ¿Cómo se manejan las URLs por entorno?

El build de producción (`ng build`) aplica `fileReplacements` (definido en `angular.json`) que sustituye `environment.ts` por `environment.prod.ts`. Así, en dev la app llama a `http://localhost:8080/api/...` y en producción a `/api/...` (mismo origen, proxy de Nginx).

## 9. Estructura de carpetas

```
src/app/
├── core/
│   ├── auth/           AuthService · AuthApiService · TokenStorageService · authGuard · initializer
│   ├── interceptors/   authInterceptor (Bearer + 401)
│   ├── http/           ApiErrorService (ProblemDetails → error normalizado)
│   ├── services/       NotificationService · FileDownloadService
│   ├── models/         enums · PagedResponse · ProblemDetails · DownloadedFile
│   ├── constants/      ApiEndpoints · AppRoutes · StorageKeys
│   └── utils/          buildHttpParams · date.util
├── shared/             SharedModule (StatusTag/PriorityTag) · validators · mapas de presentación
├── features/
│   ├── auth/           LoginComponent (AuthModule, /login)
│   ├── projects/       lista paginada · detalle · formulario (Dialog)
│   ├── members/        MembersManagerComponent
│   ├── board/          tablero, columnas (admin + CDK), tareas, estado (Signals), SignalR
│   └── reports/        ReportsApiService
└── layout/             Sakai (topbar, sidebar, menú, temas)
```

## 10. Autenticación

`POST /api/auth/login` → guarda el JWT y el usuario en un estado central (`AuthService` con `BehaviorSubject`). Al arrancar la app, un `APP_INITIALIZER` valida el token contra `GET /api/auth/me`; si falla (401), limpia la sesión. `GET /api/auth/me` alimenta la topbar. La validez **no** se deduce decodificando el JWT.

### ¿Cómo se centraliza la sesión?

`AuthService` es la única fuente: expone `currentUser$` (observable de solo lectura) e `isAuthenticated()`. El token se guarda/lee **solo** vía `TokenStorageService` (ningún componente toca el storage). Login seguro: mensaje genérico ("Correo o contraseña incorrectos"), sin revelar qué campo falló.

## 11. Interceptor

`authInterceptor` (clase, `HTTP_INTERCEPTORS`) adjunta `Authorization: Bearer {token}` a toda petición (excepto al login). Ante **401** en endpoints de negocio, limpia la sesión y redirige a `/login` **una sola vez** (los 401 de `/api/auth/*` los maneja el login / la restauración). Resuelve `AuthService` con `Injector` diferido para evitar un ciclo de DI.

## 12. Guards

`authGuard` (funcional) protege `/projects`, `/projects/:id` y `/projects/:id/board`. Si no hay sesión en memoria intenta restaurarla; si no puede, redirige a `/login` conservando `returnUrl`.

## 13. Integración con SignalR

`BoardRealtimeService` aísla la conexión (`HubConnectionBuilder`) del componente. Usa **el mismo JWT** (`accessTokenFactory`), se une al grupo del proyecto con `JoinBoard(projectId)` al abrir el tablero y `LeaveBoard` al salir. Expone los eventos (`taskCreated$`, `taskMoved$`, `columnsReordered$`, …) como observables tipados; la página los aplica al estado.

### ¿Cómo se evita duplicar eventos de SignalR?

El backend emite eventos con el **estado final** pero sin identificar el origen. Todas las mutaciones del estado son **idempotentes** (upsert = quitar-por-id + reinsertar; remove = no-op si ausente; move = reubicar). Así, el **"eco" del propio cambio** reconcilia al mismo estado final **sin duplicar** y sin necesitar el connectionId del emisor.

### ¿Cómo se evita dejar conexiones SignalR activas?

Las suscripciones usan `takeUntilDestroyed`; al destruir el tablero se llama `LeaveBoard` + `disconnect()`; el **logout** también hace `disconnect()` antes de limpiar la sesión. No quedan conexiones huérfanas.

## 14. Reconexión

`withAutomaticReconnect()`; en `onreconnected` se re-invoca `JoinBoard(projectId)` y se **recarga el tablero** (`GET /board`) para reconciliar el estado. Indicador de estado en la cabecera: Conectado / Conectando / Reconectando / Desconectado.

## 15. Drag and drop

Con **Angular CDK** (`@angular/cdk/drag-drop`): las columnas se conectan con `cdkDropListGroup`; cada columna es un `cdkDropList` con `[id]="column.id"`. Se permite reordenar dentro de una columna y mover entre columnas; el `move` envía `{ targetColumnId, targetPosition }` a `PUT /tasks/{id}/move`.

### ¿Por qué Angular CDK para el drag and drop?

El CDK es la solución de arrastre **oficial de Angular**: accesible, sin dependencias externas, con soporte nativo de listas conectadas, placeholder y animaciones, e integración directa con el modelo (no manipula el DOM por fuera de Angular). Evita librerías de terceros y encaja con el binding declarativo.

## 16. Actualización optimista

Al soltar una tarjeta: se toma un **snapshot** inmutable del estado, se aplica el movimiento en memoria (posiciones normalizadas 0..n-1) y se persiste. Si el `PUT` responde OK, se conserva; el eco de SignalR reconcilia sin duplicar.

## 17. Reversión de movimientos

### ¿Cómo se revierte un movimiento fallido?

Si el `PUT /move` (o el reorder de columnas) falla, se llama `state.restore(snapshot)` con la copia previa exacta y se muestra un Toast de error. La reversión es visible y verificable (cubierta por prueba unitaria).

## 18. Descarga de reportes

`ReportsApiService` pide el contenido como `blob` (`observe: 'response'`), envía los **filtros activos** del tablero (responsable/prioridad/texto) como query params, y usa el nombre de `Content-Disposition` si está disponible; si no, genera `proyecto-{id}-{fecha}.{ext}`. `FileDownloadService` crea y **libera** el object URL (sin fugas). Botones PDF/Excel en la cabecera del tablero.

## 19. Docker

`Dockerfile` multi-stage: `node:20-alpine` compila la SPA en producción → `nginx:1.27-alpine` sirve los estáticos. Se integra al `docker-compose.yml` de la raíz como servicio `web` (junto a PostgreSQL y la API).

```bash
docker compose up --build -d        # desde la raíz de la solución
```
App en `http://localhost:${FRONTEND_PORT}` (por defecto `8090`).

## 20. Nginx

`nginx.conf`: `try_files … /index.html` (fallback SPA); `location /api/` y `/hubs/` hacen `proxy_pass http://api:8080/…`. El `/hubs/` incluye `Upgrade`/`Connection "Upgrade"` y timeouts largos → **WebSockets de SignalR** funcionan. Como el navegador consume `/api` y `/hubs` en el mismo origen del frontend, **no hay CORS** en producción.

## 21. Decisiones arquitectónicas

- **NgModules con lazy loading** (Sakai 17 es module-based; no se mezcla con standalone).
- **Estado con Angular Signals** en `BoardStateService`, provisto a nivel de la página del tablero (una instancia por vista).
- **Servicios separados por responsabilidad**: API (HTTP tipado, sin Toast ni navegación), estado, notificación, errores, descarga.
- **Token en `localStorage`** (accedido solo por `TokenStorageService`).
- **Validación en el borde** (Reactive Forms) + errores de validación del backend mapeados a los campos.

### ¿Por qué se eligió Signals para el estado?

Angular Signals es estable en 17, ofrece reactividad fina y `computed` (p. ej. `filteredColumns`, `hasActiveFilters`) sin la ceremonia de NgRx. Para un estado acotado a una vista es la opción más simple y mantenible; se descartó NgRx por complejidad innecesaria.

## 22. Alternativas descartadas

- **NgRx**: sobredimensionado para el alcance; Signals + RxJS cubren el caso.
- **Componentes standalone**: Sakai 17 usa NgModules; mezclar sin necesidad añade fricción.
- **Librerías de drag & drop de terceros**: el CDK oficial es suficiente y accesible.
- **Filtrar el tablero en el servidor**: el endpoint `/board` no acepta filtros → se filtra en cliente (`filteredColumns`) y el drag se deshabilita con filtro activo (para no alterar el orden real); los filtros **sí** se envían al backend en los reportes.
- **`cookies HttpOnly`** para el token: preferible en producción, pero requiere soporte del backend; para esta prueba se usa `localStorage` (documentado).

## 23. Uso de Sakai

Se conservó la plantilla Sakai completa: layout principal, topbar, sidebar, menú lateral, sistema de temas y componentes. Solo se reemplazó el contenido (menú → *Proyectos*, topbar → usuario + *Cerrar sesión*, rutas y páginas propias) y se eliminaron las páginas demo. Versión: tag `17.0.0` de `sakai-ng` (Angular 17 / PrimeNG 17).

## 24. Uso de PrimeNG

`p-table` (paginación lazy en servidor), `p-dialog` (formularios), `p-confirmDialog` (eliminaciones), `p-toast` (mensajes), `p-dropdown`, `p-calendar`, `p-password`, `p-inputtext`, `p-inputtextarea`, `p-tag` (prioridad/estado), `p-badge`, `p-progressSpinner`, `p-tooltip`, `p-button`. El mapeo de prioridad/estado a etiqueta+severidad está **centralizado** en `shared/constants/`.

## 25. Declaración de uso de inteligencia artificial

Este frontend se construyó con asistencia de un modelo de IA (Claude, de Anthropic) para el diseño de la arquitectura, la generación de componentes/servicios, la integración con el backend, las pruebas y esta documentación. Todas las decisiones se revisaron y validaron compilando (`ng build`), ejecutando las pruebas (`ng test`) y probando contra el backend real (login, CRUD, edición, reportes y el stack Docker completo).

## 26. Limitaciones conocidas

- El endpoint `/board` no acepta filtros; el filtrado del tablero es en cliente y el drag se deshabilita con filtro activo.
- El token se guarda en `localStorage` (aceptable para la prueba; en producción convendrían cookies `HttpOnly`).
- En **desarrollo cross-origin** (`4200`→`8080`) el navegador no expone `Content-Disposition` salvo que el backend lo publique; la app usa el nombre de archivo generado como respaldo (en producción, mismo origen vía Nginx, sí usa el del encabezado).
- No hay refresh token; la sesión expira por tiempo del JWT.

---

## Guía de pruebas manuales

Con el stack levantado (`docker compose up --build -d`, app en `http://localhost:8090`) o en dev (`npm start` + backend):

1. **Login**: entrar con `admin@agileboard.local` / `Admin123*` → redirige a `/projects`; la topbar muestra el usuario.
2. **Listado**: verificar paginación (cambiar página/tamaño) y filtros por nombre y estado.
3. **Crear proyecto**: botón *Nuevo proyecto* → completar → aparece en la lista (Toast de éxito).
4. **Editar proyecto**: lápiz → cambiar nombre/estado → se refleja en la lista.
5. **Eliminar proyecto**: papelera → confirmar → desaparece (si no es propietario, 403 informado).
6. **Miembros**: abrir detalle → agregar `member@agileboard.local` por correo; quitarlo (no se puede quitar al propietario).
7. **Columnas**: crear varias; **reordenar arrastrando** (se guarda solo); eliminar una con tareas → mensaje 409 y la columna permanece.
8. **Tareas**: en el tablero, crear tarea en una columna; editarla; eliminarla (confirmación).
9. **Mover tarea**: arrastrar entre columnas y dentro de una columna → persiste el orden.
10. **Dos sesiones (SignalR)**: abrir el mismo tablero en dos navegadores (admin y member); mover una tarjeta en uno → aparece en el otro **sin recargar**. Ver el indicador *Conectado*.
11. **Reportes**: aplicar un filtro (p. ej. prioridad *Alta*) y descargar **PDF** y **Excel**; los archivos respetan el filtro.
12. **Reversión**: (opcional, con las devtools) forzar un error en `PUT /move` → la tarjeta vuelve a su posición original y aparece un Toast.
13. **Cerrar sesión**: menú superior → vuelve a `/login`, se corta SignalR y se limpia la sesión.

## Checklist final

- [x] Angular compila (`ng build`, TS estricto, sin `any`).
- [x] Rutas funcionan; login consume el backend; token centralizado; interceptor adjunta el token; guard bloquea rutas; 401 limpia la sesión; logout desconecta SignalR.
- [x] Proyectos paginados en servidor; filtros enviados al backend; formularios con validaciones.
- [x] Miembros y columnas administrables; columnas reordenables (optimista + reversión).
- [x] Tareas: crear/editar/eliminar; mover entre y dentro de columnas; posiciones correctas.
- [x] Actualización optimista y reversión visible ante error.
- [x] SignalR con el mismo JWT; unión solo al tablero propio; reconexión re-une al grupo; handlers no se duplican; conexiones se cierran; eventos idempotentes (sin duplicar tareas).
- [x] PDF y Excel se descargan con los filtros; nombres correctos.
- [x] Errores `ProblemDetails` interpretados; 403 y 409 mostrados.
- [x] ≥5 pruebas reales (14), con la de movimiento y la de reversión.
- [x] Docker construye la app; Nginx sirve rutas SPA y soporta WebSocket de SignalR.
- [x] Sin URLs incrustadas, sin secretos, sin `TODO`.

## Plan de commits sugerido

```
chore: initialize Angular 17 Sakai frontend (agile-board-web)
feat: add environment and API configuration
feat: implement JWT authentication flow
feat: add route guard and HTTP interceptor
feat: implement project management
feat: implement project members and columns
feat: implement kanban board and task management
feat: add optimistic drag and drop with revert
feat: integrate authenticated SignalR realtime
feat: add PDF and Excel report downloads
test: add frontend unit tests
chore: add frontend Docker and nginx configuration
docs: complete frontend README
```
