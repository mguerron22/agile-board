using AgileBoard.Domain.Enums;

namespace AgileBoard.Application.Contracts.Tasks;

/// <summary>
/// Datos para crear una tarea. La posición no la decide el cliente: la tarea se
/// agrega al final de la columna seleccionada y el servidor calcula la posición.
/// </summary>
public sealed record CreateTaskRequest
{
    public string Title { get; init; } = string.Empty;
    public string? Description { get; init; }
    public TaskPriority Priority { get; init; } = TaskPriority.Medium;
    public Guid? AssigneeUserId { get; init; }
    public Guid BoardColumnId { get; init; }
}
