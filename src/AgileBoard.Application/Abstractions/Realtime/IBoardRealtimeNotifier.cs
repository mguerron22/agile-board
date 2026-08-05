using AgileBoard.Application.Contracts.Columns;
using AgileBoard.Application.Contracts.Projects;
using AgileBoard.Application.Contracts.Tasks;

namespace AgileBoard.Application.Abstractions.Realtime;

/// <summary>
/// Puerto de notificación en tiempo real del tablero. Aísla SignalR de la capa de
/// aplicación: los servicios dependen de esta abstracción y nunca de IHubContext.
/// Las notificaciones se emiten siempre después de confirmar la persistencia.
/// </summary>
public interface IBoardRealtimeNotifier
{
    Task ProjectUpdatedAsync(Guid projectId, ProjectSummaryDto project, CancellationToken cancellationToken = default);

    Task ColumnCreatedAsync(Guid projectId, BoardColumnDto column, CancellationToken cancellationToken = default);

    Task ColumnUpdatedAsync(Guid projectId, BoardColumnDto column, CancellationToken cancellationToken = default);

    Task ColumnDeletedAsync(Guid projectId, Guid columnId, CancellationToken cancellationToken = default);

    Task ColumnsReorderedAsync(Guid projectId, IReadOnlyList<BoardColumnDto> columns, CancellationToken cancellationToken = default);

    Task TaskCreatedAsync(Guid projectId, BoardTaskDto task, CancellationToken cancellationToken = default);

    Task TaskUpdatedAsync(Guid projectId, BoardTaskDto task, CancellationToken cancellationToken = default);

    Task TaskDeletedAsync(Guid projectId, Guid taskId, CancellationToken cancellationToken = default);

    Task TaskMovedAsync(Guid projectId, TaskMovedDto move, CancellationToken cancellationToken = default);
}
