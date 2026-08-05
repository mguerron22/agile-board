namespace AgileBoard.Application.Contracts.Tasks;

/// <summary>
/// Notificación del resultado de un movimiento de tarea, emitida por tiempo real
/// tras confirmar la transacción.
/// </summary>
public sealed record TaskMovedDto(
    Guid TaskId,
    Guid SourceColumnId,
    Guid TargetColumnId,
    int TargetPosition);
