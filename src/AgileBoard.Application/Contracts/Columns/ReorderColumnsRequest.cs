namespace AgileBoard.Application.Contracts.Columns;

/// <summary>Elemento de reordenamiento: la columna y su nueva posición.</summary>
public sealed record ColumnPositionItem
{
    public Guid ColumnId { get; init; }
    public int Position { get; init; }
}

/// <summary>
/// Solicitud para reordenar las columnas de un proyecto. Debe incluir todas las
/// columnas del proyecto, sin identificadores ni posiciones repetidas.
/// </summary>
public sealed record ReorderColumnsRequest
{
    public IReadOnlyList<ColumnPositionItem> Columns { get; init; } = Array.Empty<ColumnPositionItem>();
}
