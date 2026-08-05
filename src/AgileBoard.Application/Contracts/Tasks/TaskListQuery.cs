using AgileBoard.Domain.Enums;

namespace AgileBoard.Application.Contracts.Tasks;

/// <summary>Filtros opcionales para el listado de tareas de un proyecto.</summary>
public sealed record TaskListQuery
{
    public Guid? AssigneeUserId { get; init; }
    public TaskPriority? Priority { get; init; }
    public string? Search { get; init; }
}
