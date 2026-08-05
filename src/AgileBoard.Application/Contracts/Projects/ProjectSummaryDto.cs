using AgileBoard.Domain.Enums;

namespace AgileBoard.Application.Contracts.Projects;

/// <summary>Vista resumida de un proyecto, usada en listados y en el tablero.</summary>
public sealed record ProjectSummaryDto(
    Guid Id,
    string Name,
    string? Description,
    ProjectStatus Status,
    DateOnly StartDate,
    DateOnly? ExpectedEndDate,
    Guid OwnerUserId);
