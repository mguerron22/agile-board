using AgileBoard.Application.Abstractions.Persistence;
using AgileBoard.Application.Abstractions.Security;
using AgileBoard.Application.Abstractions.Time;
using AgileBoard.Application.Common.Exceptions;
using AgileBoard.Application.Contracts.Members;
using AgileBoard.Domain.Entities;
using AgileBoard.Domain.Enums;

namespace AgileBoard.Application.Features.Members;

/// <summary>
/// Implementación de la administración de miembros. Solo el propietario puede
/// agregar o eliminar miembros. El usuario a agregar puede identificarse por
/// correo o por identificador (prevalece el correo si se envían ambos).
/// </summary>
public sealed class MemberService : IMemberService
{
    private readonly IProjectRepository _projects;
    private readonly IProjectMemberRepository _members;
    private readonly IUserRepository _users;
    private readonly IProjectAccessService _access;
    private readonly IDateTimeProvider _clock;
    private readonly IUnitOfWork _unitOfWork;

    public MemberService(
        IProjectRepository projects,
        IProjectMemberRepository members,
        IUserRepository users,
        IProjectAccessService access,
        IDateTimeProvider clock,
        IUnitOfWork unitOfWork)
    {
        _projects = projects;
        _members = members;
        _users = users;
        _access = access;
        _clock = clock;
        _unitOfWork = unitOfWork;
    }

    public async Task<IReadOnlyList<ProjectMemberDto>> GetMembersAsync(Guid projectId, CancellationToken cancellationToken = default)
    {
        await _access.EnsureMemberAsync(projectId, cancellationToken);
        return await _members.GetByProjectAsync(projectId, cancellationToken);
    }

    public async Task<ProjectMemberDto> AddMemberAsync(Guid projectId, AddMemberRequest request, CancellationToken cancellationToken = default)
    {
        await _access.EnsureOwnerAsync(projectId, cancellationToken);

        var user = await ResolveUserAsync(request, cancellationToken)
                   ?? throw new NotFoundException("El usuario indicado no existe.");

        var project = await _projects.GetByIdWithMembersAsync(projectId, cancellationToken)
                      ?? throw new NotFoundException($"El proyecto {projectId} no existe.");

        var now = _clock.UtcNow;
        var member = project.AddMember(user.Id, now);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return new ProjectMemberDto(user.Id, user.Name, user.Email, member.Role, member.JoinedAt);
    }

    public async Task RemoveMemberAsync(Guid projectId, Guid userId, CancellationToken cancellationToken = default)
    {
        await _access.EnsureOwnerAsync(projectId, cancellationToken);

        var project = await _projects.GetByIdWithMembersAsync(projectId, cancellationToken)
                      ?? throw new NotFoundException($"El proyecto {projectId} no existe.");

        project.RemoveMember(userId, _clock.UtcNow);

        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    private async Task<User?> ResolveUserAsync(AddMemberRequest request, CancellationToken cancellationToken)
    {
        if (!string.IsNullOrWhiteSpace(request.Email))
        {
            var normalized = request.Email.Trim().ToUpperInvariant();
            return await _users.GetByNormalizedEmailAsync(normalized, cancellationToken);
        }

        if (request.UserId is { } userId && userId != Guid.Empty)
        {
            return await _users.GetByIdAsync(userId, cancellationToken);
        }

        throw new ValidationException("Debe indicar el correo o el identificador del usuario a agregar.");
    }
}
