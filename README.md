# AgileBoard — Plataforma de gestión Scrum / Kanban

Monorepo de una plataforma de gestión de proyectos **Scrum** con tableros **Kanban en tiempo real**:

- **Backend** — .NET 8, **arquitectura hexagonal**, EF Core + PostgreSQL, JWT, SignalR, reportes PDF/Excel. *(Documentado en detalle en este README.)*
- **Frontend** — Angular 17 + PrimeNG (plantilla **Sakai**), tablero con drag & drop optimista y SignalR. *(Ver [`frontend/README.md`](frontend/README.md).)*

Todo se levanta con un solo `docker compose up --build -d` (PostgreSQL + API + SPA con Nginx). El **modelo de datos** está al final: [Diagrama de base de datos](#diagrama-de-base-de-datos).

> **Declaración de uso de inteligencia artificial:** este proyecto se construyó con asistencia de **Claude (Anthropic)** en el diseño de arquitectura, la generación de código (backend y frontend), la configuración de EF Core y migraciones, las pruebas y la documentación. Todas las decisiones se revisaron y validaron compilando, ejecutando las pruebas (`dotnet test` / `ng test`) y probando contra el stack real. El detalle por capa está en este README (backend) y en [`frontend/README.md`](frontend/README.md).

---

## 1. Descripción del proyecto

AgileBoard permite autenticar usuarios, crear y administrar proyectos, configurar las columnas de cada tablero, crear y mover tareas (dentro de una columna y entre columnas) con el orden **persistido y normalizado**, sincronizar los cambios en tiempo real vía SignalR y generar reportes del proyecto en PDF y Excel. El acceso está protegido: solo los miembros de un proyecto pueden operarlo, y ciertas acciones quedan reservadas al propietario.

## 2. Stack tecnológico

| Área | Tecnología |
|------|------------|
| Runtime / lenguaje | .NET 8 · C# 12 |
| API | ASP.NET Core Web API (controladores) |
| Persistencia | Entity Framework Core 8 · Npgsql · PostgreSQL 16 |
| Autenticación | JWT Bearer (HMAC-SHA256) |
| Tiempo real | SignalR |
| Reportes | QuestPDF (PDF) · ClosedXML (Excel) |
| Validación | FluentValidation |
| Pruebas | xUnit · FluentAssertions · NSubstitute |
| Documentación API | Swagger / OpenAPI (Swashbuckle) |
| Contenedores | Docker · Docker Compose |

## 3. Arquitectura

Arquitectura **hexagonal (puertos y adaptadores)** en 4 proyectos + pruebas:

```
AgileBoard.sln
src/
├── AgileBoard.Domain          Entidades, enums, value objects, excepciones, PositionCalculator
├── AgileBoard.Application      Casos de uso, DTOs, PUERTOS (interfaces), validadores, autorización
├── AgileBoard.Infrastructure   ADAPTADORES: EF Core, repos, JWT, hash, PDF/Excel, migraciones, seed
└── AgileBoard.Api              Controladores, Program.cs, JWT, SignalR Hub, middleware, Swagger
tests/
└── AgileBoard.UnitTests        24 pruebas (dominio, aplicación, reportes)
```

- **Domain**: lógica de negocio pura. Sin dependencias de frameworks. Entidades ricas con métodos de comportamiento e invariantes que fallan rápido.
- **Application**: orquesta los casos de uso y define los **puertos** (repositorios, `IUnitOfWork`, `IPasswordHasher`, `ITokenService`, `IBoardRealtimeNotifier`, puertos de reportes). Depende **solo** de Domain.
- **Infrastructure**: implementa los puertos con EF Core, Npgsql, JWT, PBKDF2, QuestPDF y ClosedXML.
- **Api**: adaptadores de entrada (controladores, Hub SignalR) y composición de dependencias.

### ¿Cómo se respeta la arquitectura hexagonal?

- Las dependencias apuntan **hacia adentro**: `Api → Infrastructure → Application → Domain`. El dominio no conoce a nadie.
- Application define **interfaces** (puertos); Infrastructure las **implementa** (adaptadores). Los servicios de aplicación dependen de abstracciones, nunca de EF, SignalR, QuestPDF o ClosedXML.
- Los controladores son **delgados**: traducen HTTP ↔ casos de uso y eligen el código de estado. No contienen lógica de negocio ni consultas EF.

## 4. Dependencias entre proyectos

```
Domain          → (ninguna dependencia externa de framework)
Application      → Domain
Infrastructure   → Application, Domain
Api              → Application, Infrastructure, Domain
UnitTests        → Application, Domain, Infrastructure
```

Verificable: `Domain` y `Application` **no** referencian EF Core, ASP.NET, SignalR, QuestPDF ni ClosedXML.

## 5. Instrucciones de ejecución

Dos formas: **Docker** (recomendada, incluye PostgreSQL) o **local** (requiere un PostgreSQL propio).

## 6. Ejecución con Docker

```bash
cp .env.example .env
docker compose up --build -d
```

Esto levanta **PostgreSQL + API + Frontend (Nginx)**. La API espera a que PostgreSQL esté *healthy*, **aplica las migraciones** y siembra los usuarios. Verificación:

```bash
docker compose ps
```
```bash
curl http://localhost:8080/health
```

- **Aplicación (SPA):** `http://localhost:8090` — login `admin@agileboard.local` / `Admin123*`.
- **API / Swagger:** `http://localhost:8080/swagger`
- El navegador consume `/api` y `/hubs` a través de Nginx (mismo origen, sin CORS).
- Detener y limpiar (incluye el volumen de datos): `docker compose down -v`

## 7. Ejecución local

Requiere un PostgreSQL accesible. Configure la cadena de conexión (por `appsettings.Development.json` o variable de entorno) y aplique las migraciones:

```bash
dotnet ef database update --project src/AgileBoard.Infrastructure --startup-project src/AgileBoard.Api
```
```bash
dotnet run --project src/AgileBoard.Api
```

La API queda disponible en la URL que muestre la consola (p. ej. `http://localhost:5062`), con Swagger en `/swagger`.

> En ejecución local las migraciones **no** se aplican automáticamente (la bandera `Database:ApplyMigrationsAtStartup` está desactivada), para no exigir PostgreSQL en cada arranque. En Docker sí se aplican.

## 8. Variables de entorno

Definidas en `.env.example` (valores funcionales para desarrollo; sin secretos reales):

| Variable | Descripción |
|----------|-------------|
| `POSTGRES_DB` / `POSTGRES_USER` / `POSTGRES_PASSWORD` | Credenciales de PostgreSQL |
| `POSTGRES_PORT` / `API_PORT` | Puertos publicados |
| `ASPNETCORE_ENVIRONMENT` | `Development` habilita Swagger |
| `JWT_ISSUER` / `JWT_AUDIENCE` / `JWT_SIGNING_KEY` / `JWT_EXPIRATION_MINUTES` | Configuración del JWT (clave ≥ 32 bytes) |
| `CORS_ALLOWED_ORIGIN` | Origen permitido del frontend |

La API las lee como `ConnectionStrings__Postgres`, `Jwt__SigningKey`, etc. **No hay contraseñas reales versionadas**: `.env` está en `.gitignore`.

## 9. Migraciones

Se construyen de forma **incremental** (no una sola migración monolítica):

1. `InitialIdentityAndProjects` — Users, Projects, ProjectMembers.
2. `AddBoardColumnsAndTasks` — BoardColumns, BoardTasks + índices de posición.
3. `AddOrderingIndexes` — `IX_Projects_Name`, `IX_BoardTasks_Priority`.
4. `SeedInitialUsers` — usuarios semilla.

Crear una nueva migración:
```bash
dotnet ef migrations add <Nombre> --project src/AgileBoard.Infrastructure --startup-project src/AgileBoard.Api --output-dir Persistence/Migrations
```
Aplicar:
```bash
dotnet ef database update --project src/AgileBoard.Infrastructure --startup-project src/AgileBoard.Api
```
La base se crea **desde cero** aplicando las migraciones en orden. No se usa `EnsureCreated()`.

## 10. Credenciales precargadas

Sembradas por migración con la contraseña **hasheada** (PBKDF2). Texto plano solo aquí, como credenciales de desarrollo:

| Correo | Contraseña | Rol |
|--------|-----------|-----|
| `admin@agileboard.local` | `Admin123*` | Administrador |
| `member@agileboard.local` | `Member123*` | Miembro |

## 11. Autenticación JWT

- `POST /api/auth/login` recibe correo y contraseña, **normaliza** el correo, valida existencia, hash y estado activo, y emite un JWT. Ante cualquier fallo devuelve el **mismo mensaje genérico** (no revela si falló el correo o la contraseña) con HTTP 401.
- `GET /api/auth/me` devuelve el usuario autenticado. Nunca se expone `PasswordHash`.
- Claims mínimos: `sub`, `email`, `name`, `jti`.
- Se validan issuer, audience, firma y expiración, con tolerancia de reloj acotada (`ClockSkew`).
- Todos los endpoints de negocio requieren `[Authorize]`. Públicos: solo `POST /api/auth/login` y `GET /health`.
- Swagger incluye el botón **Authorize** para ingresar el Bearer token.

## 12. Uso de SignalR

- Hub en `/hubs/boards`, protegido con **el mismo JWT** de la API. Como los navegadores no envían headers en el handshake WebSocket, el token se acepta también por query string (`access_token`) únicamente en rutas `/hubs`.
- Operaciones del Hub: `JoinBoard(projectId)` y `LeaveBoard(projectId)`.
- Eventos emitidos: `ProjectUpdated`, `ColumnCreated/Updated/Deleted`, `ColumnsReordered`, `TaskCreated/Updated/Deleted`, `TaskMoved`, `UserJoinedBoard`, `UserLeftBoard`.

### ¿Por qué SignalR?

Ofrece un canal bidireccional con *fallback* automático (WebSockets → SSE → long polling), gestión de **grupos** integrada e integración nativa con la autenticación de ASP.NET Core. Para sincronizar un tablero Kanban entre varios usuarios es la opción de menor fricción en el ecosistema .NET frente a montar WebSockets crudos o *polling*.

### ¿Cómo se evita que SignalR se filtre a Application?

Application define el **puerto** `IBoardRealtimeNotifier` (métodos como `TaskMovedAsync`). La implementación `SignalRBoardNotifier` (que usa `IHubContext`) vive en la **capa Api**, junto al Hub. Los servicios de aplicación dependen solo de la abstracción: **nunca** referencian `IHubContext`.

## 13. Estrategia de grupos por tablero

Cada proyecto es un grupo SignalR llamado `board:{projectId}`. Antes de unir una conexión a un grupo, el Hub **verifica que el usuario autenticado sea miembro** del proyecto (`IProjectMemberRepository.IsMemberAsync`). Los eventos se envían siempre `Clients.Group("board:{projectId}")`.

### ¿Cómo se evita que un usuario reciba eventos de otro tablero?

Por dos barreras: (1) el Hub rechaza `JoinBoard` si el usuario no es miembro, por lo que su conexión nunca entra al grupo; (2) las notificaciones se emiten exclusivamente al grupo del proyecto, no a `Clients.All`. Una sesión solo recibe eventos de los tableros a los que pertenece y se suscribió.

## 14. Estrategia de ordenamiento

- Posiciones **enteras densas y contiguas** (`0, 1, 2, …`), relativas al proyecto (columnas) o a la columna (tareas).
- Toda la aritmética de orden vive en un servicio de dominio puro, `PositionCalculator` (`Normalize`, `Reorder`, `MoveAcross`), reutilizable y comprobable por pruebas unitarias sin base de datos.
- Al crear una tarea, la posición se calcula en el **servidor** (al final de la columna); el cliente no decide una posición arbitraria.
- Al eliminar o mover, las posiciones restantes se **normalizan** para que no queden huecos ni duplicados.

### ¿Cómo se garantiza el orden de tareas?

Cada operación de movimiento/eliminación se ejecuta dentro de una **transacción**: se cargan las tareas afectadas (rastreadas), `PositionCalculator` produce las nuevas posiciones densas, se aplican a las entidades y se confirma. El evento de SignalR se emite **después** del commit. Así nunca quedan dos tareas con posición inconsistente.

## 15. Estrategia de concurrencia

- Las operaciones de ordenamiento son **transaccionales**, con nivel de aislamiento **`RepeatableRead`**.
- Se usa la columna de sistema **`xmin`** de PostgreSQL como **token de concurrencia optimista** (sin columna extra en el esquema). Si dos usuarios mueven tareas simultáneamente sobre las mismas filas, EF Core detecta el conflicto en `SaveChanges`.
- `UnitOfWork` traduce `DbUpdateConcurrencyException` en `ConflictException`, que la API responde como **HTTP 409** (conflicto recuperable: el cliente reintenta con el estado fresco).

## 16. Estrategia de índices

| Índice | Propósito |
|--------|-----------|
| `IX_Users_NormalizedEmail` (único) | Login y unicidad de correo |
| `IX_Projects_Name` | Búsqueda parcial de proyectos por nombre (`ILIKE`) |
| PK `ProjectMembers (ProjectId, UserId)` | Miembros por proyecto/usuario **e impedir duplicados** |
| `IX_BoardColumns_ProjectId_Position` | Columnas por proyecto y posición |
| `IX_BoardTasks_BoardColumnId_Position` | Tareas por columna y posición |
| FK `BoardTasks.AssigneeUserId` (auto-indexado) | Tareas por responsable |
| `IX_BoardTasks_Priority` | Filtro por prioridad |

## 17. Patrón de exportación

Cumple **Open/Closed**: agregar un tercer formato **no** requiere modificar PDF ni Excel.

- `IProjectReportDataProvider` obtiene los datos con **una sola consulta** y produce el DTO común.
- `IProjectReportExporter` es la estrategia de exportación; cada implementación declara `Format`, `ContentType`, `FileExtension` y `Export`.
- `IProjectReportExporterResolver` selecciona el exportador por formato entre los registrados.

`ReportService` (Application) orquesta: verifica acceso → obtiene datos → resuelve exportador → genera. No hay un `switch` gigante en el controlador.

### ¿Cómo se mantiene extensible el sistema de reportes?

Un nuevo formato (p. ej. CSV) se agrega creando `CsvProjectReportExporter : IProjectReportExporter` y registrándolo en el contenedor DI. El resolver lo detecta automáticamente; ni el servicio ni los exportadores existentes cambian.

### Un solo DTO, una sola consulta

Tanto el PDF como el Excel se construyen a partir del **mismo** `ProjectReportDto` (con `ProjectReportTaskDto`), alimentado por una única consulta proyectada. Esto garantiza consistencia entre formatos y evita duplicar acceso a datos.

## 18. Generación de PDF

Con **QuestPDF** (licencia Community). El documento incluye encabezado, datos del proyecto, fecha de generación, tabla de tareas (columna, título, responsable, prioridad, fecha de creación) y **numeración de páginas**. Responde `Content-Type: application/pdf` y nombre `proyecto-{projectId}-{fecha}.pdf`.

## 19. Generación de Excel

Con **ClosedXML**. La hoja "Reporte" incluye encabezados legibles, datos del proyecto, tabla de tareas con **filtros automáticos**, anchos de columna ajustados y formato de fechas. Responde `Content-Type: application/vnd.openxmlformats-officedocument.spreadsheetml.sheet` y nombre `proyecto-{projectId}-{fecha}.xlsx`.

### ¿Por qué ClosedXML?

Es una API de alto nivel sobre OpenXML que **no** depende de Microsoft Office ni de interop COM (por lo tanto corre en Linux/contenedores), con soporte directo para autofiltros, formatos de celda y ajuste de columnas. Frente a `EPPlus` (licencia comercial desde la v5) o al SDK OpenXML crudo (muy verboso), ClosedXML ofrece el mejor equilibrio simplicidad/licencia para este caso.

## 20. Ejecución de pruebas

```bash
dotnet test AgileBoard.sln
```

**24 pruebas** (xUnit + FluentAssertions + NSubstitute): algoritmo de reordenamiento (adelante, atrás, entre columnas), reglas de dominio (fechas, propietario, duplicados), autorización por proyecto, no eliminar columna con tareas, responsable no miembro, filtro de proyectos por nombre, y resolución/generación real de exportadores PDF y Excel.

## 21. Decisiones arquitectónicas

- **Servicios de aplicación con métodos = casos de uso** (sin MediatR/CQRS): se evita complejidad innecesaria.
- **`IUnitOfWork` + `ITransaction`** abstraen la transacción sin filtrar EF a Application.
- **Autorización por proyecto en Application** (`ProjectAccessService`), invocada en cada caso de uso; nunca se confía en identificadores del cliente sin verificar la relación con el proyecto.
- **Hash PBKDF2** (`Rfc2898DeriveBytes`, HMAC-SHA256, 100k iteraciones): estándar NIST, incluido en la BCL, formato autocontenido (sal e iteraciones embebidas), comparación en tiempo constante. No se inventó criptografía propia.
- **Enums persistidos como texto** para legibilidad y estabilidad.
- **Repositorios de doble modo**: proyecciones `AsNoTracking` para lecturas (evitan N+1), entidades rastreadas para mutaciones.
- **Validación en el borde** (filtro FluentValidation) y **revalidación** de reglas críticas en Domain/Application.

## 22. Alternativas descartadas

- **Posiciones fraccionales / LexoRank** en lugar de enteros densos: evita reescrituras masivas, pero añade complejidad y deriva de precisión. Para el volumen esperado, enteros densos normalizados son más simples y predecibles.
- **`EnsureCreated()`**: descartado por requerir migraciones incrementales reales.
- **`EPPlus`** para Excel: licencia comercial desde la v5 → se eligió ClosedXML.
- **FluentAssertions 8.x**: pasó a licencia comercial; se fijó la **6.12.2** (última libre).
- **Una única migración monolítica**: descartada en favor de migraciones incrementales.
- **Inyectar `IHubContext` en Application**: descartado; se usa el puerto `IBoardRealtimeNotifier`.

## 23. Limitaciones conocidas

- El backend no incluye frontend (por diseño); expone CORS y SignalR listos para Angular.
- Las migraciones se aplican automáticamente solo en Docker (bandera de configuración); en local se aplican manualmente.
- No hay refresh tokens ni revocación de JWT (fuera de alcance); el token expira por tiempo.
- Las pruebas del filtrado por nombre usan un doble en memoria; el `ILIKE` real de PostgreSQL se validaría con pruebas de integración (fuera de alcance de las unitarias).
- La aplicación de migraciones al arranque es adecuada para este ejercicio; en producción multi-instancia convendría un paso de despliegue dedicado.

## 24. Declaración del uso de inteligencia artificial

Este backend se construyó con asistencia de un modelo de inteligencia artificial (Claude, de Anthropic) para el diseño de la arquitectura, la generación de código, la configuración de EF Core/migraciones, la redacción de pruebas y esta documentación. Todas las decisiones técnicas fueron revisadas y validadas mediante compilación y ejecución de las pruebas.

## 25. Ejemplos de llamadas HTTP

Ver el archivo [`AgileBoard.http`](AgileBoard.http) con ejemplos ejecutables de **todos** los endpoints (login, proyectos, miembros, columnas, tareas, movimiento, reordenamiento, tablero y reportes). Compatible con la extensión *REST Client* de VS Code o el cliente `.http` de Rider.

### Lista de endpoints

```
POST   /api/auth/login                              (público)
GET    /api/auth/me
GET    /api/projects                                (paginado: pageNumber, pageSize, search, status)
POST   /api/projects
GET    /api/projects/{projectId}
PUT    /api/projects/{projectId}
DELETE /api/projects/{projectId}                    (solo propietario)
GET    /api/projects/{projectId}/members
POST   /api/projects/{projectId}/members            (solo propietario)
DELETE /api/projects/{projectId}/members/{userId}   (solo propietario)
GET    /api/projects/{projectId}/columns
POST   /api/projects/{projectId}/columns
GET    /api/projects/{projectId}/columns/{columnId}
PUT    /api/projects/{projectId}/columns/{columnId}
DELETE /api/projects/{projectId}/columns/{columnId}
PUT    /api/projects/{projectId}/columns/reorder
GET    /api/projects/{projectId}/tasks              (filtros: assigneeUserId, priority, search)
POST   /api/projects/{projectId}/tasks
GET    /api/projects/{projectId}/tasks/{taskId}
PUT    /api/projects/{projectId}/tasks/{taskId}
DELETE /api/projects/{projectId}/tasks/{taskId}
PUT    /api/projects/{projectId}/tasks/{taskId}/move
GET    /api/projects/{projectId}/board
GET    /api/projects/{projectId}/reports/pdf        (filtros: assigneeUserId, priority, search)
GET    /api/projects/{projectId}/reports/excel      (filtros: assigneeUserId, priority, search)
GET    /health                                      (público)
Hub:   /hubs/boards                                 (JWT; JoinBoard / LeaveBoard)
```

---

## Diagrama de base de datos

![Modelo de base de datos de AgileBoard](docs/database-diagram.png)

*Notación entidad-relación (crow's foot) con claves primarias (PK), foráneas (FK) y única (UK), y cardinalidades. Fuente editable: [`docs/database-diagram.mmd`](docs/database-diagram.mmd) · versión SVG: [`docs/database-diagram.svg`](docs/database-diagram.svg).*

Las **migraciones incrementales** generadas por EF Core que construyen este esquema desde cero están en [`src/AgileBoard.Infrastructure/Persistence/Migrations/`](src/AgileBoard.Infrastructure/Persistence/Migrations): `InitialIdentityAndProjects` → `AddBoardColumnsAndTasks` → `AddOrderingIndexes` → `SeedInitialUsers`.

## Plan de commits sugerido

```
chore: create hexagonal backend solution
feat: add core project and user domain models
feat: configure PostgreSQL persistence
feat: add JWT authentication
feat: implement project management
feat: implement project column management
feat: implement task management and ordering
feat: add SignalR board synchronization
feat: add PDF and Excel report exporters
test: add application and domain unit tests
chore: add Docker configuration
docs: complete backend README
```

## Checklist final de validación

- [x] La solución compila (`dotnet build AgileBoard.sln` → 0 errores, 0 advertencias).
- [x] No existen referencias circulares.
- [x] Domain no depende de Infrastructure.
- [x] Application no depende de ASP.NET Core, EF Core, SignalR, QuestPDF ni ClosedXML.
- [x] Infrastructure implementa los puertos de Application.
- [x] Los controladores no contienen lógica de negocio ni EF.
- [x] Todas las consultas son asincrónicas y aceptan `CancellationToken`.
- [x] Las lecturas usan `AsNoTracking`; la paginación y los filtros ocurren en PostgreSQL.
- [x] Las operaciones de ordenamiento son transaccionales y persisten las posiciones.
- [x] No se puede eliminar una columna con tareas (409).
- [x] SignalR usa JWT y separa las conexiones por proyecto; los eventos se emiten tras el commit.
- [x] Los endpoints de negocio usan autorización por proyecto; un usuario no accede a proyectos ajenos.
- [x] Los hashes de contraseña nunca se exponen.
- [x] PDF y Excel usan un solo DTO y una sola consulta; el patrón de exportadores es extensible.
- [x] Las migraciones construyen la base desde cero; existen 2 usuarios precargados.
- [x] Docker Compose inicia PostgreSQL y la API; el health check verifica PostgreSQL.
- [x] Swagger permite autenticarse; no hay secretos reales versionados.
- [x] 24 pruebas ejecutan y pasan, incluida la prueba obligatoria de reordenamiento.
- [x] Sin `TODO`, sin métodos incompletos, namespaces correctos.
