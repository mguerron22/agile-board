using AgileBoard.Application.Contracts.Members;

namespace AgileBoard.Application.Features.Members;

/// <summary>Casos de uso de administración de miembros de un proyecto.</summary>
public interface IMemberService
{
    Task<IReadOnlyList<ProjectMemberDto>> GetMembersAsync(Guid projectId, CancellationToken cancellationToken = default);

    Task<ProjectMemberDto> AddMemberAsync(Guid projectId, AddMemberRequest request, CancellationToken cancellationToken = default);

    Task RemoveMemberAsync(Guid projectId, Guid userId, CancellationToken cancellationToken = default);
}
