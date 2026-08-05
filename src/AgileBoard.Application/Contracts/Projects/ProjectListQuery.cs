using AgileBoard.Domain.Enums;

namespace AgileBoard.Application.Contracts.Projects;

/// <summary>
/// Parámetros de consulta para el listado paginado de proyectos. La búsqueda por
/// nombre es de coincidencia parcial y el filtro por estado es opcional.
/// </summary>
public sealed record ProjectListQuery
{
    public int PageNumber { get; init; } = 1;
    public int PageSize { get; init; } = 10;
    public string? Search { get; init; }
    public ProjectStatus? Status { get; init; }
}
