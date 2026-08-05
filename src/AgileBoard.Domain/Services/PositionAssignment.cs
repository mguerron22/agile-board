namespace AgileBoard.Domain.Services;

/// <summary>
/// Asignación resultante de un cálculo de orden: identifica un elemento y su
/// nueva posición normalizada (densa, iniciando en 0).
/// </summary>
public readonly record struct PositionAssignment(Guid Id, int Position);

/// <summary>
/// Resultado de mover un elemento entre dos colecciones (columnas). Contiene las
/// asignaciones normalizadas tanto de la columna de origen como de la destino.
/// </summary>
public sealed record MoveResult(
    IReadOnlyList<PositionAssignment> SourceColumn,
    IReadOnlyList<PositionAssignment> TargetColumn);
