using AgileBoard.Domain.Enums;
using AgileBoard.Domain.Exceptions;

namespace AgileBoard.Domain.Entities;

/// <summary>
/// Membresía de un usuario en un proyecto. Clave primaria compuesta por
/// (ProjectId, UserId), lo que impide duplicados a nivel de base de datos.
/// </summary>
public sealed class ProjectMember
{
    public Guid ProjectId { get; private set; }
    public Guid UserId { get; private set; }
    public ProjectRole Role { get; private set; }
    public DateTime JoinedAt { get; private set; }

    // Constructor requerido por EF Core.
    private ProjectMember()
    {
    }

    private ProjectMember(Guid projectId, Guid userId, ProjectRole role, DateTime joinedAt)
    {
        if (projectId == Guid.Empty)
        {
            throw new DomainException("El identificador del proyecto es obligatorio.");
        }

        if (userId == Guid.Empty)
        {
            throw new DomainException("El identificador del usuario es obligatorio.");
        }

        ProjectId = projectId;
        UserId = userId;
        Role = role;
        JoinedAt = joinedAt;
    }

    public static ProjectMember Create(Guid projectId, Guid userId, ProjectRole role, DateTime now)
        => new(projectId, userId, role, now);

    public static ProjectMember CreateOwner(Guid projectId, Guid userId, DateTime now)
        => new(projectId, userId, ProjectRole.Owner, now);

    public bool IsOwner => Role == ProjectRole.Owner;
}
