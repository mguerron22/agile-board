namespace AgileBoard.Application.Contracts.Projects;

/// <summary>Datos para crear un proyecto. El propietario es el usuario autenticado.</summary>
public sealed record CreateProjectRequest
{
    public string Name { get; init; } = string.Empty;
    public string? Description { get; init; }
    public DateOnly StartDate { get; init; }
    public DateOnly? ExpectedEndDate { get; init; }
}
