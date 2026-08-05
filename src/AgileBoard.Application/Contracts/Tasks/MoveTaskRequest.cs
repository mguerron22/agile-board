namespace AgileBoard.Application.Contracts.Tasks;

/// <summary>
/// Solicitud para mover o reordenar una tarea. Si <see cref="TargetColumnId"/>
/// coincide con la columna actual, se reordena dentro de ella; en caso contrario
/// se mueve a otra columna. <see cref="TargetPosition"/> debe ser mayor o igual a 0.
/// </summary>
public sealed record MoveTaskRequest
{
    public Guid TargetColumnId { get; init; }
    public int TargetPosition { get; init; }
}
