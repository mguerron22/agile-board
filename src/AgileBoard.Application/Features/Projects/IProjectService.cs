using AgileBoard.Application.Common.Pagination;
using AgileBoard.Application.Contracts.Projects;

namespace AgileBoard.Application.Features.Projects;

/// <summary>Casos de uso de administración de proyectos.</summary>
public interface IProjectService
{
    Task<PagedResult<ProjectSummaryDto>> GetPagedAsync(ProjectListQuery query, CancellationToken cancellationToken = default);

    Task<ProjectDetailDto> GetByIdAsync(Guid projectId, CancellationToken cancellationToken = default);

    Task<ProjectDetailDto> CreateAsync(CreateProjectRequest request, CancellationToken cancellationToken = default);

    Task<ProjectDetailDto> UpdateAsync(Guid projectId, UpdateProjectRequest request, CancellationToken cancellationToken = default);

    Task DeleteAsync(Guid projectId, CancellationToken cancellationToken = default);
}
