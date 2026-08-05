using System.Data;
using AgileBoard.Application.Abstractions.Persistence;
using AgileBoard.Application.Abstractions.Realtime;
using AgileBoard.Application.Abstractions.Security;
using AgileBoard.Application.Abstractions.Time;
using AgileBoard.Application.Common.Exceptions;
using AgileBoard.Application.Common.Filtering;
using AgileBoard.Application.Contracts.Tasks;
using AgileBoard.Domain.Entities;
using AgileBoard.Domain.Services;

namespace AgileBoard.Application.Features.Tasks;

/// <summary>
/// Implementación de la administración de tareas. La creación calcula la posición
/// en el servidor (al final de la columna); la eliminación y el movimiento
/// normalizan las posiciones dentro de una transacción usando
/// <see cref="PositionCalculator"/>. Los eventos de tiempo real se emiten tras
/// confirmar la persistencia.
/// </summary>
public sealed class TaskService : ITaskService
{
    private readonly IBoardTaskRepository _tasks;
    private readonly IBoardColumnRepository _columns;
    private readonly IProjectMemberRepository _members;
    private readonly IProjectAccessService _access;
    private readonly IDateTimeProvider _clock;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IBoardRealtimeNotifier _notifier;

    public TaskService(
        IBoardTaskRepository tasks,
        IBoardColumnRepository columns,
        IProjectMemberRepository members,
        IProjectAccessService access,
        IDateTimeProvider clock,
        IUnitOfWork unitOfWork,
        IBoardRealtimeNotifier notifier)
    {
        _tasks = tasks;
        _columns = columns;
        _members = members;
        _access = access;
        _clock = clock;
        _unitOfWork = unitOfWork;
        _notifier = notifier;
    }

    public async Task<IReadOnlyList<BoardTaskDto>> GetTasksAsync(Guid projectId, TaskListQuery query, CancellationToken cancellationToken = default)
    {
        await _access.EnsureMemberAsync(projectId, cancellationToken);

        var filter = new TaskFilter(query.AssigneeUserId, query.Priority, query.Search);
        return await _tasks.GetDtosAsync(projectId, filter, cancellationToken);
    }

    public async Task<BoardTaskDto> GetTaskAsync(Guid projectId, Guid taskId, CancellationToken cancellationToken = default)
    {
        await _access.EnsureMemberAsync(projectId, cancellationToken);

        return await _tasks.GetDtoAsync(projectId, taskId, cancellationToken)
               ?? throw new NotFoundException($"La tarea {taskId} no existe en el proyecto.");
    }

    public async Task<BoardTaskDto> CreateAsync(Guid projectId, CreateTaskRequest request, CancellationToken cancellationToken = default)
    {
        await _access.EnsureMemberAsync(projectId, cancellationToken);

        await EnsureColumnBelongsToProjectAsync(projectId, request.BoardColumnId, cancellationToken);
        await EnsureAssigneeIsMemberAsync(projectId, request.AssigneeUserId, cancellationToken);

        var now = _clock.UtcNow;
        var position = await _tasks.CountInColumnAsync(request.BoardColumnId, cancellationToken);

        var task = BoardTask.Create(
            request.BoardColumnId,
            request.Title,
            request.Description,
            request.Priority,
            request.AssigneeUserId,
            position,
            now);

        _tasks.Add(task);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var dto = await _tasks.GetDtoAsync(projectId, task.Id, cancellationToken) ?? ToDto(task);
        await _notifier.TaskCreatedAsync(projectId, dto, cancellationToken);
        return dto;
    }

    public async Task<BoardTaskDto> UpdateAsync(Guid projectId, Guid taskId, UpdateTaskRequest request, CancellationToken cancellationToken = default)
    {
        await _access.EnsureMemberAsync(projectId, cancellationToken);

        var task = await _tasks.GetForProjectAsync(projectId, taskId, cancellationToken)
                   ?? throw new NotFoundException($"La tarea {taskId} no existe en el proyecto.");

        await EnsureAssigneeIsMemberAsync(projectId, request.AssigneeUserId, cancellationToken);

        var now = _clock.UtcNow;
        task.UpdateDetails(request.Title, request.Description, request.Priority, now);
        task.AssignTo(request.AssigneeUserId, now);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var dto = await _tasks.GetDtoAsync(projectId, task.Id, cancellationToken) ?? ToDto(task);
        await _notifier.TaskUpdatedAsync(projectId, dto, cancellationToken);
        return dto;
    }

    public async Task DeleteAsync(Guid projectId, Guid taskId, CancellationToken cancellationToken = default)
    {
        await _access.EnsureMemberAsync(projectId, cancellationToken);

        var task = await _tasks.GetForProjectAsync(projectId, taskId, cancellationToken)
                   ?? throw new NotFoundException($"La tarea {taskId} no existe en el proyecto.");

        var columnId = task.BoardColumnId;
        var now = _clock.UtcNow;

        await using var transaction = await _unitOfWork.BeginTransactionAsync(IsolationLevel.RepeatableRead, cancellationToken);

        var tasksInColumn = await _tasks.GetByColumnOrderedAsync(columnId, cancellationToken);
        _tasks.Remove(task);

        var remaining = tasksInColumn.Where(t => t.Id != taskId).ToList();
        var assignments = PositionCalculator.Normalize(remaining.Select(t => t.Id).ToList());
        ApplyTaskPositions(remaining, assignments, now);

        await _unitOfWork.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        await _notifier.TaskDeletedAsync(projectId, taskId, cancellationToken);
    }

    public async Task MoveAsync(Guid projectId, Guid taskId, MoveTaskRequest request, CancellationToken cancellationToken = default)
    {
        await _access.EnsureMemberAsync(projectId, cancellationToken);

        var task = await _tasks.GetForProjectAsync(projectId, taskId, cancellationToken)
                   ?? throw new NotFoundException($"La tarea {taskId} no existe en el proyecto.");

        await EnsureColumnBelongsToProjectAsync(projectId, request.TargetColumnId, cancellationToken);

        var sourceColumnId = task.BoardColumnId;
        var targetColumnId = request.TargetColumnId;
        var now = _clock.UtcNow;

        await using var transaction = await _unitOfWork.BeginTransactionAsync(IsolationLevel.RepeatableRead, cancellationToken);

        if (sourceColumnId == targetColumnId)
        {
            var tasksInColumn = await _tasks.GetByColumnOrderedAsync(sourceColumnId, cancellationToken);
            var assignments = PositionCalculator.Reorder(
                tasksInColumn.Select(t => t.Id).ToList(),
                taskId,
                request.TargetPosition);

            ApplyTaskPositions(tasksInColumn, assignments, now);
        }
        else
        {
            var sourceTasks = await _tasks.GetByColumnOrderedAsync(sourceColumnId, cancellationToken);
            var targetTasks = await _tasks.GetByColumnOrderedAsync(targetColumnId, cancellationToken);

            var result = PositionCalculator.MoveAcross(
                sourceTasks.Select(t => t.Id).ToList(),
                targetTasks.Select(t => t.Id).ToList(),
                taskId,
                request.TargetPosition);

            var byId = sourceTasks.Concat(targetTasks).ToDictionary(t => t.Id, t => t);

            foreach (var assignment in result.SourceColumn)
            {
                if (byId.TryGetValue(assignment.Id, out var entity) && entity.Position != assignment.Position)
                {
                    entity.SetPosition(assignment.Position, now);
                }
            }

            foreach (var assignment in result.TargetColumn)
            {
                if (assignment.Id == taskId)
                {
                    task.MoveTo(targetColumnId, assignment.Position, now);
                }
                else if (byId.TryGetValue(assignment.Id, out var entity) && entity.Position != assignment.Position)
                {
                    entity.SetPosition(assignment.Position, now);
                }
            }
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        var move = new TaskMovedDto(taskId, sourceColumnId, targetColumnId, task.Position);
        await _notifier.TaskMovedAsync(projectId, move, cancellationToken);
    }

    private async Task EnsureColumnBelongsToProjectAsync(Guid projectId, Guid columnId, CancellationToken cancellationToken)
    {
        if (!await _columns.ExistsInProjectAsync(projectId, columnId, cancellationToken))
        {
            throw new ValidationException("La columna indicada no pertenece al proyecto.");
        }
    }

    private async Task EnsureAssigneeIsMemberAsync(Guid projectId, Guid? assigneeUserId, CancellationToken cancellationToken)
    {
        if (assigneeUserId is not { } userId)
        {
            return;
        }

        if (!await _members.IsMemberAsync(projectId, userId, cancellationToken))
        {
            throw new ValidationException("El responsable debe ser miembro del proyecto.");
        }
    }

    private static void ApplyTaskPositions(
        IReadOnlyCollection<BoardTask> tasks,
        IReadOnlyList<PositionAssignment> assignments,
        DateTime now)
    {
        var positionById = assignments.ToDictionary(a => a.Id, a => a.Position);

        foreach (var task in tasks)
        {
            if (positionById.TryGetValue(task.Id, out var position) && task.Position != position)
            {
                task.SetPosition(position, now);
            }
        }
    }

    private static BoardTaskDto ToDto(BoardTask task)
        => new(
            task.Id,
            task.Title,
            task.Description,
            task.Priority,
            task.AssigneeUserId,
            null,
            task.BoardColumnId,
            task.Position,
            task.CreatedAt,
            task.UpdatedAt);
}
