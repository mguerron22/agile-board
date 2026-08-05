namespace AgileBoard.Application.Contracts.Columns;

/// <summary>Datos para renombrar una columna.</summary>
public sealed record UpdateColumnRequest
{
    public string Name { get; init; } = string.Empty;
}
