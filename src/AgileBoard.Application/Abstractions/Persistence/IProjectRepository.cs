using AgileBoard.Application.Common.Pagination;
using AgileBoard.Application.Contracts.Projects;
using AgileBoard.Domain.Entities;

namespace AgileBoard.Application.Abstractions.Persistence;

/// <summary>Acceso a la persistencia de proyectos.</summary>
public interface IProjectRepository
{
    /// <summary>Obtiene el proyecto rastreado para modificarlo.</summary>
    Task<Project?> GetByIdAsync(Guid projectId, CancellationToken cancellationToken = default);

    /// <summary>Obtiene el proyecto con sus miembros rastreados (para administrarlos).</summary>
    Task<Project?> GetByIdWithMembersAsync(Guid projectId, CancellationToken cancellationToken = default);

    /// <summary>Proyección de solo lectura con el detalle del proyecto y sus miembros.</summary>
    Task<ProjectDetailDto?> GetDetailAsync(Guid projectId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Listado paginado de los proyectos donde el usuario es miembro. La paginación
    /// y el filtrado se resuelven en la base de datos.
    /// </summary>
    Task<PagedResult<ProjectSummaryDto>> GetPagedForUserAsync(
        Guid userId,
        ProjectListQuery query,
        CancellationToken cancellationToken = default);

    Task<bool> ExistsAsync(Guid projectId, CancellationToken cancellationToken = default);

    void Add(Project project);

    void Remove(Project project);
}
