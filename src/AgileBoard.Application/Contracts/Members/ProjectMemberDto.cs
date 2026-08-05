using AgileBoard.Domain.Enums;

namespace AgileBoard.Application.Contracts.Members;

/// <summary>Miembro de un proyecto con su información de usuario y rol.</summary>
public sealed record ProjectMemberDto(
    Guid UserId,
    string Name,
    string Email,
    ProjectRole Role,
    DateTime JoinedAt);
