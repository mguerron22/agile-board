using AgileBoard.Domain.Enums;

namespace AgileBoard.Application.Contracts.Projects;

/// <summary>Datos para actualizar un proyecto existente.</summary>
public sealed record UpdateProjectRequest
{
    public string Name { get; init; } = string.Empty;
    public string? Description { get; init; }
    public DateOnly StartDate { get; init; }
    public DateOnly? ExpectedEndDate { get; init; }
    public ProjectStatus Status { get; init; }
}
