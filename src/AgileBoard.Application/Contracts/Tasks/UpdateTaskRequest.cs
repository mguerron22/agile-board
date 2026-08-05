using AgileBoard.Domain.Enums;

namespace AgileBoard.Application.Contracts.Tasks;

/// <summary>Datos para actualizar los detalles de una tarea (no su posición).</summary>
public sealed record UpdateTaskRequest
{
    public string Title { get; init; } = string.Empty;
    public string? Description { get; init; }
    public TaskPriority Priority { get; init; } = TaskPriority.Medium;
    public Guid? AssigneeUserId { get; init; }
}
