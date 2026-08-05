using AgileBoard.Application.Abstractions.Persistence;
using AgileBoard.Application.Abstractions.Realtime;
using AgileBoard.Application.Abstractions.Security;
using AgileBoard.Application.Abstractions.Time;
using AgileBoard.Application.Common.Exceptions;
using AgileBoard.Application.Common.Pagination;
using AgileBoard.Application.Contracts.Projects;
using AgileBoard.Domain.Entities;

namespace AgileBoard.Application.Features.Projects;

/// <summary>Implementación de los casos de uso de proyectos.</summary>
public sealed class ProjectService : IProjectService
{
    private readonly IProjectRepository _projects;
    private readonly IProjectAccessService _access;
    private readonly ICurrentUser _currentUser;
    private readonly IDateTimeProvider _clock;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IBoardRealtimeNotifier _notifier;

    public ProjectService(
        IProjectRepository projects,
        IProjectAccessService access,
        ICurrentUser currentUser,
        IDateTimeProvider clock,
        IUnitOfWork unitOfWork,
        IBoardRealtimeNotifier notifier)
    {
        _projects = projects;
        _access = access;
        _currentUser = currentUser;
        _clock = clock;
        _unitOfWork = unitOfWork;
        _notifier = notifier;
    }

    public Task<PagedResult<ProjectSummaryDto>> GetPagedAsync(ProjectListQuery query, CancellationToken cancellationToken = default)
        => _projects.GetPagedForUserAsync(_currentUser.UserId, query, cancellationToken);

    public async Task<ProjectDetailDto> GetByIdAsync(Guid projectId, CancellationToken cancellationToken = default)
    {
        await _access.EnsureMemberAsync(projectId, cancellationToken);

        return await _projects.GetDetailAsync(projectId, cancellationToken)
               ?? throw new NotFoundException($"El proyecto {projectId} no existe.");
    }

    public async Task<ProjectDetailDto> CreateAsync(CreateProjectRequest request, CancellationToken cancellationToken = default)
    {
        var project = Project.Create(
            request.Name,
            request.Description,
            request.StartDate,
            request.ExpectedEndDate,
            _currentUser.UserId,
            _clock.UtcNow);

        _projects.Add(project);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return await _projects.GetDetailAsync(project.Id, cancellationToken)
               ?? throw new NotFoundException($"El proyecto {project.Id} no existe.");
    }

    public async Task<ProjectDetailDto> UpdateAsync(Guid projectId, UpdateProjectRequest request, CancellationToken cancellationToken = default)
    {
        await _access.EnsureMemberAsync(projectId, cancellationToken);

        var project = await _projects.GetByIdAsync(projectId, cancellationToken)
                      ?? throw new NotFoundException($"El proyecto {projectId} no existe.");

        project.Update(
            request.Name,
            request.Description,
            request.StartDate,
            request.ExpectedEndDate,
            request.Status,
            _clock.UtcNow);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        await _notifier.ProjectUpdatedAsync(projectId, ToSummary(project), cancellationToken);

        return await _projects.GetDetailAsync(projectId, cancellationToken)
               ?? throw new NotFoundException($"El proyecto {projectId} no existe.");
    }

    public async Task DeleteAsync(Guid projectId, CancellationToken cancellationToken = default)
    {
        await _access.EnsureOwnerAsync(projectId, cancellationToken);

        var project = await _projects.GetByIdAsync(projectId, cancellationToken)
                      ?? throw new NotFoundException($"El proyecto {projectId} no existe.");

        _projects.Remove(project);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    private static ProjectSummaryDto ToSummary(Project project)
        => new(
            project.Id,
            project.Name,
            project.Description,
            project.Status,
            project.StartDate,
            project.ExpectedEndDate,
            project.OwnerUserId);
}
