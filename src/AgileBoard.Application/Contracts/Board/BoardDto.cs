using AgileBoard.Application.Contracts.Members;
using AgileBoard.Application.Contracts.Projects;
using AgileBoard.Application.Contracts.Tasks;

namespace AgileBoard.Application.Contracts.Board;

/// <summary>Columna del tablero con sus tareas ya ordenadas.</summary>
public sealed record BoardColumnWithTasksDto(
    Guid Id,
    string Name,
    int Position,
    IReadOnlyList<BoardTaskDto> Tasks);

/// <summary>
/// Representación completa del tablero Kanban en una sola respuesta: proyecto,
/// miembros y columnas ordenadas con sus tareas ordenadas. Preparada para
/// renderizarse directamente en el frontend.
/// </summary>
public sealed record BoardDto(
    ProjectSummaryDto Project,
    IReadOnlyList<ProjectMemberDto> Members,
    IReadOnlyList<BoardColumnWithTasksDto> Columns);
