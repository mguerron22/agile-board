using AgileBoard.Domain.Enums;

namespace AgileBoard.Application.Common.Filtering;

/// <summary>
/// Filtro reutilizable para tareas. Se comparte entre el listado de tareas y la
/// generación de reportes, garantizando que ambos apliquen los mismos criterios.
/// </summary>
public sealed record TaskFilter(
    Guid? AssigneeUserId = null,
    TaskPriority? Priority = null,
    string? Search = null)
{
    public static readonly TaskFilter None = new();
}
