namespace AgileBoard.Application.Contracts.Columns;

/// <summary>Representación de una columna del tablero.</summary>
public sealed record BoardColumnDto(
    Guid Id,
    string Name,
    int Position,
    Guid ProjectId,
    DateTime CreatedAt,
    DateTime UpdatedAt);
