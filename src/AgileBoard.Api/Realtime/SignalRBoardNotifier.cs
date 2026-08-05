using AgileBoard.Application.Abstractions.Realtime;
using AgileBoard.Application.Contracts.Columns;
using AgileBoard.Application.Contracts.Projects;
using AgileBoard.Application.Contracts.Tasks;
using Microsoft.AspNetCore.SignalR;

namespace AgileBoard.Api.Realtime;

/// <summary>
/// Implementación del puerto <see cref="IBoardRealtimeNotifier"/> sobre SignalR.
/// Vive en la capa de API (junto al Hub), de modo que la capa de aplicación nunca
/// depende de <c>IHubContext</c>. Los eventos se envían al grupo del proyecto.
/// </summary>
public sealed class SignalRBoardNotifier : IBoardRealtimeNotifier
{
    private readonly IHubContext<BoardHub> _hub;

    public SignalRBoardNotifier(IHubContext<BoardHub> hub)
    {
        _hub = hub;
    }

    private IClientProxy Group(Guid projectId) => _hub.Clients.Group(BoardHub.GroupName(projectId));

    public Task ProjectUpdatedAsync(Guid projectId, ProjectSummaryDto project, CancellationToken cancellationToken = default)
        => Group(projectId).SendAsync("ProjectUpdated", project, cancellationToken);

    public Task ColumnCreatedAsync(Guid projectId, BoardColumnDto column, CancellationToken cancellationToken = default)
        => Group(projectId).SendAsync("ColumnCreated", column, cancellationToken);

    public Task ColumnUpdatedAsync(Guid projectId, BoardColumnDto column, CancellationToken cancellationToken = default)
        => Group(projectId).SendAsync("ColumnUpdated", column, cancellationToken);

    public Task ColumnDeletedAsync(Guid projectId, Guid columnId, CancellationToken cancellationToken = default)
        => Group(projectId).SendAsync("ColumnDeleted", new { projectId, columnId }, cancellationToken);

    public Task ColumnsReorderedAsync(Guid projectId, IReadOnlyList<BoardColumnDto> columns, CancellationToken cancellationToken = default)
        => Group(projectId).SendAsync("ColumnsReordered", columns, cancellationToken);

    public Task TaskCreatedAsync(Guid projectId, BoardTaskDto task, CancellationToken cancellationToken = default)
        => Group(projectId).SendAsync("TaskCreated", task, cancellationToken);

    public Task TaskUpdatedAsync(Guid projectId, BoardTaskDto task, CancellationToken cancellationToken = default)
        => Group(projectId).SendAsync("TaskUpdated", task, cancellationToken);

    public Task TaskDeletedAsync(Guid projectId, Guid taskId, CancellationToken cancellationToken = default)
        => Group(projectId).SendAsync("TaskDeleted", new { projectId, taskId }, cancellationToken);

    public Task TaskMovedAsync(Guid projectId, TaskMovedDto move, CancellationToken cancellationToken = default)
        => Group(projectId).SendAsync("TaskMoved", move, cancellationToken);
}
