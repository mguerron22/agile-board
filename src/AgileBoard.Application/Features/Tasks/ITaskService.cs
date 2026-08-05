using AgileBoard.Application.Contracts.Tasks;

namespace AgileBoard.Application.Features.Tasks;

/// <summary>Casos de uso de administración de tareas del tablero.</summary>
public interface ITaskService
{
    Task<IReadOnlyList<BoardTaskDto>> GetTasksAsync(Guid projectId, TaskListQuery query, CancellationToken cancellationToken = default);

    Task<BoardTaskDto> GetTaskAsync(Guid projectId, Guid taskId, CancellationToken cancellationToken = default);

    Task<BoardTaskDto> CreateAsync(Guid projectId, CreateTaskRequest request, CancellationToken cancellationToken = default);

    Task<BoardTaskDto> UpdateAsync(Guid projectId, Guid taskId, UpdateTaskRequest request, CancellationToken cancellationToken = default);

    Task DeleteAsync(Guid projectId, Guid taskId, CancellationToken cancellationToken = default);

    Task MoveAsync(Guid projectId, Guid taskId, MoveTaskRequest request, CancellationToken cancellationToken = default);
}
