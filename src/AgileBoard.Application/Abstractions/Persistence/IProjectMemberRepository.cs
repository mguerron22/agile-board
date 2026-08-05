using AgileBoard.Application.Contracts.Members;

namespace AgileBoard.Application.Abstractions.Persistence;

/// <summary>Consultas de membresía de proyecto usadas por la autorización.</summary>
public interface IProjectMemberRepository
{
    Task<bool> IsMemberAsync(Guid projectId, Guid userId, CancellationToken cancellationToken = default);

    Task<bool> IsOwnerAsync(Guid projectId, Guid userId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<ProjectMemberDto>> GetByProjectAsync(Guid projectId, CancellationToken cancellationToken = default);
}
