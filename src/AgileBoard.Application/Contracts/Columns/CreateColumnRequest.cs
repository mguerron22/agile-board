namespace AgileBoard.Application.Contracts.Columns;

/// <summary>Datos para crear una columna. La posición la calcula el servidor.</summary>
public sealed record CreateColumnRequest
{
    public string Name { get; init; } = string.Empty;
}
