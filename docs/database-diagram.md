# Diagrama de base de datos — AgileBoard

Diagrama entidad-relación del modelo persistido en PostgreSQL.

```mermaid
erDiagram
    User ||--o{ Project : "es propietario (OwnerUserId)"
    User ||--o{ ProjectMember : "participa"
    Project ||--o{ ProjectMember : "tiene miembros"
    Project ||--o{ BoardColumn : "tiene columnas"
    BoardColumn ||--o{ BoardTask : "contiene tareas"
    User ||--o{ BoardTask : "es responsable (AssigneeUserId)"

    User {
        uuid Id PK
        string Name
        string Email
        string NormalizedEmail UK "IX_Users_NormalizedEmail (único)"
        string PasswordHash
        timestamptz CreatedAt
        timestamptz UpdatedAt
        bool IsActive
    }

    Project {
        uuid Id PK
        string Name "IX_Projects_Name"
        string Description
        date StartDate
        date ExpectedEndDate
        string Status "Planning|Active|Completed|Cancelled"
        uuid OwnerUserId FK
        timestamptz CreatedAt
        timestamptz UpdatedAt
    }

    ProjectMember {
        uuid ProjectId PK,FK
        uuid UserId PK,FK
        string Role "Owner|Member"
        timestamptz JoinedAt
    }

    BoardColumn {
        uuid Id PK
        string Name
        int Position "IX_BoardColumns_ProjectId_Position"
        uuid ProjectId FK
        timestamptz CreatedAt
        timestamptz UpdatedAt
    }

    BoardTask {
        uuid Id PK
        string Title
        string Description
        string Priority "Low|Medium|High|Critical (IX_BoardTasks_Priority)"
        uuid AssigneeUserId FK
        uuid BoardColumnId FK "IX_BoardTasks_BoardColumnId_Position"
        int Position
        timestamptz CreatedAt
        timestamptz UpdatedAt
    }
```

## Cardinalidades

- **User 1 — N Project** mediante `OwnerUserId` (propietario). Borrado `RESTRICT`.
- **User N — N Project** mediante `ProjectMember` (PK compuesta `ProjectId + UserId`, que impide duplicados).
- **Project 1 — N BoardColumn**. Borrado `CASCADE`.
- **BoardColumn 1 — N BoardTask**. Borrado `CASCADE` (la regla "no eliminar columna con tareas" se aplica en la capa de aplicación).
- **User 1 — N BoardTask** mediante `AssigneeUserId` (responsable, opcional). Borrado `RESTRICT`.

## Exportar el diagrama como PNG o SVG

**Opción A — Mermaid CLI** (requiere Node.js):

```bash
npm install -g @mermaid-js/mermaid-cli
mmdc -i docs/database-diagram.md -o docs/database-diagram.png
mmdc -i docs/database-diagram.md -o docs/database-diagram.svg
```

**Opción B — Editor en línea:** copie el bloque ` ```mermaid ` en [mermaid.live](https://mermaid.live) y use *Actions → Export PNG/SVG*.

**Opción C — VS Code:** instale la extensión *Markdown Preview Mermaid Support* y exporte desde la vista previa.

Una vez generada la imagen, puede incrustarla en el README con:

```markdown
![Diagrama de base de datos](docs/database-diagram.png)
```
