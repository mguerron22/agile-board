using AgileBoard.Application.Contracts.Members;
using AgileBoard.Domain.Enums;

namespace AgileBoard.Application.Contracts.Projects;

/// <summary>Vista detallada de un proyecto, incluida su lista de miembros.</summary>
public sealed record ProjectDetailDto(
    Guid Id,
    string Name,
    string? Description,
    DateOnly StartDate,
    DateOnly? ExpectedEndDate,
    ProjectStatus Status,
    Guid OwnerUserId,
    DateTime CreatedAt,
    DateTime UpdatedAt,
    IReadOnlyList<ProjectMemberDto> Members);
