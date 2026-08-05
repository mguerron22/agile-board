using AgileBoard.Application.Abstractions.Persistence;
using AgileBoard.Application.Abstractions.Security;
using AgileBoard.Application.Common.Exceptions;

namespace AgileBoard.Application.Common.Security;

/// <summary>
/// Implementación de la autorización por proyecto. Vive en Application porque es
/// lógica de negocio de acceso, y se apoya en los repositorios y en el usuario
/// autenticado. Nunca confía en identificadores del cliente sin comprobar la
/// relación con el proyecto.
/// </summary>
public sealed class ProjectAccessService : IProjectAccessService
{
    private readonly IProjectRepository _projects;
    private readonly IProjectMemberRepository _members;
    private readonly ICurrentUser _currentUser;

    public ProjectAccessService(
        IProjectRepository projects,
        IProjectMemberRepository members,
        ICurrentUser currentUser)
    {
        _projects = projects;
        _members = members;
        _currentUser = currentUser;
    }

    public async Task EnsureMemberAsync(Guid projectId, CancellationToken cancellationToken = default)
    {
        if (!await _projects.ExistsAsync(projectId, cancellationToken))
        {
            throw new NotFoundException($"El proyecto {projectId} no existe.");
        }

        if (!await _members.IsMemberAsync(projectId, _currentUser.UserId, cancellationToken))
        {
            throw new ForbiddenException("No tiene acceso a este proyecto.");
        }
    }

    public async Task EnsureOwnerAsync(Guid projectId, CancellationToken cancellationToken = default)
    {
        if (!await _projects.ExistsAsync(projectId, cancellationToken))
        {
            throw new NotFoundException($"El proyecto {projectId} no existe.");
        }

        if (!await _members.IsOwnerAsync(projectId, _currentUser.UserId, cancellationToken))
        {
            throw new ForbiddenException("Solo el propietario puede realizar esta operación.");
        }
    }
}
