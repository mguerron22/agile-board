using AgileBoard.Domain.Enums;

namespace AgileBoard.Application.Contracts.Tasks;

/// <summary>Representación de una tarea del tablero, con el nombre del responsable.</summary>
public sealed record BoardTaskDto(
    Guid Id,
    string Title,
    string? Description,
    TaskPriority Priority,
    Guid? AssigneeUserId,
    string? AssigneeName,
    Guid BoardColumnId,
    int Position,
    DateTime CreatedAt,
    DateTime UpdatedAt);
