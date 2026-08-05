using System.Data;
using AgileBoard.Application.Abstractions.Persistence;
using AgileBoard.Application.Abstractions.Realtime;
using AgileBoard.Application.Abstractions.Security;
using AgileBoard.Application.Abstractions.Time;
using AgileBoard.Application.Common.Exceptions;
using AgileBoard.Application.Contracts.Columns;
using AgileBoard.Domain.Entities;
using AgileBoard.Domain.Services;

namespace AgileBoard.Application.Features.Columns;

/// <summary>
/// Implementación de la administración de columnas. Las operaciones que alteran
/// el orden (eliminar, reordenar) se ejecutan en una transacción y normalizan las
/// posiciones restantes con <see cref="PositionCalculator"/>. Las notificaciones
/// de tiempo real se emiten después de confirmar la transacción.
/// </summary>
public sealed class ColumnService : IColumnService
{
    private readonly IBoardColumnRepository _columns;
    private readonly IProjectAccessService _access;
    private readonly IDateTimeProvider _clock;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IBoardRealtimeNotifier _notifier;

    public ColumnService(
        IBoardColumnRepository columns,
        IProjectAccessService access,
        IDateTimeProvider clock,
        IUnitOfWork unitOfWork,
        IBoardRealtimeNotifier notifier)
    {
        _columns = columns;
        _access = access;
        _clock = clock;
        _unitOfWork = unitOfWork;
        _notifier = notifier;
    }

    public async Task<IReadOnlyList<BoardColumnDto>> GetColumnsAsync(Guid projectId, CancellationToken cancellationToken = default)
    {
        await _access.EnsureMemberAsync(projectId, cancellationToken);
        return await _columns.GetDtosByProjectAsync(projectId, cancellationToken);
    }

    public async Task<BoardColumnDto> GetColumnAsync(Guid projectId, Guid columnId, CancellationToken cancellationToken = default)
    {
        await _access.EnsureMemberAsync(projectId, cancellationToken);

        var column = await _columns.GetAsync(projectId, columnId, cancellationToken)
                     ?? throw new NotFoundException($"La columna {columnId} no existe en el proyecto.");

        return ToDto(column);
    }

    public async Task<BoardColumnDto> CreateAsync(Guid projectId, CreateColumnRequest request, CancellationToken cancellationToken = default)
    {
        await _access.EnsureMemberAsync(projectId, cancellationToken);

        var now = _clock.UtcNow;
        var position = await _columns.CountAsync(projectId, cancellationToken);

        var column = BoardColumn.Create(projectId, request.Name, position, now);
        _columns.Add(column);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var dto = ToDto(column);
        await _notifier.ColumnCreatedAsync(projectId, dto, cancellationToken);
        return dto;
    }

    public async Task<BoardColumnDto> UpdateAsync(Guid projectId, Guid columnId, UpdateColumnRequest request, CancellationToken cancellationToken = default)
    {
        await _access.EnsureMemberAsync(projectId, cancellationToken);

        var column = await _columns.GetAsync(projectId, columnId, cancellationToken)
                     ?? throw new NotFoundException($"La columna {columnId} no existe en el proyecto.");

        column.Rename(request.Name, _clock.UtcNow);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var dto = ToDto(column);
        await _notifier.ColumnUpdatedAsync(projectId, dto, cancellationToken);
        return dto;
    }

    public async Task DeleteAsync(Guid projectId, Guid columnId, CancellationToken cancellationToken = default)
    {
        await _access.EnsureMemberAsync(projectId, cancellationToken);

        var columns = await _columns.GetByProjectOrderedAsync(projectId, cancellationToken);
        var target = columns.FirstOrDefault(c => c.Id == columnId)
                     ?? throw new NotFoundException($"La columna {columnId} no existe en el proyecto.");

        if (await _columns.HasTasksAsync(columnId, cancellationToken))
        {
            throw new ConflictException("No se puede eliminar una columna que contiene tareas.");
        }

        var now = _clock.UtcNow;

        await using var transaction = await _unitOfWork.BeginTransactionAsync(IsolationLevel.RepeatableRead, cancellationToken);

        _columns.Remove(target);

        var remaining = columns.Where(c => c.Id != columnId).ToList();
        var assignments = PositionCalculator.Normalize(remaining.Select(c => c.Id).ToList());
        ApplyColumnPositions(remaining, assignments, now);

        await _unitOfWork.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        await _notifier.ColumnDeletedAsync(projectId, columnId, cancellationToken);

        var reordered = remaining
            .OrderBy(c => c.Position)
            .Select(ToDto)
            .ToList();
        await _notifier.ColumnsReorderedAsync(projectId, reordered, cancellationToken);
    }

    public async Task ReorderAsync(Guid projectId, ReorderColumnsRequest request, CancellationToken cancellationToken = default)
    {
        await _access.EnsureMemberAsync(projectId, cancellationToken);

        var columns = await _columns.GetByProjectOrderedAsync(projectId, cancellationToken);

        var requestIds = request.Columns.Select(c => c.ColumnId).ToList();
        if (requestIds.Distinct().Count() != requestIds.Count)
        {
            throw new ValidationException("No se permiten columnas repetidas en el reordenamiento.");
        }

        var projectColumnIds = columns.Select(c => c.Id).ToHashSet();
        if (requestIds.Count != columns.Count || !requestIds.All(projectColumnIds.Contains))
        {
            throw new ValidationException("La lista de reordenamiento debe incluir exactamente las columnas del proyecto.");
        }

        var orderedIds = request.Columns
            .OrderBy(c => c.Position)
            .Select(c => c.ColumnId)
            .ToList();

        var assignments = PositionCalculator.Normalize(orderedIds);
        var now = _clock.UtcNow;

        await using var transaction = await _unitOfWork.BeginTransactionAsync(IsolationLevel.RepeatableRead, cancellationToken);

        ApplyColumnPositions(columns, assignments, now);

        await _unitOfWork.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        var reordered = columns
            .OrderBy(c => c.Position)
            .Select(ToDto)
            .ToList();
        await _notifier.ColumnsReorderedAsync(projectId, reordered, cancellationToken);
    }

    private static void ApplyColumnPositions(
        IReadOnlyCollection<BoardColumn> columns,
        IReadOnlyList<PositionAssignment> assignments,
        DateTime now)
    {
        var positionById = assignments.ToDictionary(a => a.Id, a => a.Position);

        foreach (var column in columns)
        {
            if (positionById.TryGetValue(column.Id, out var position) && column.Position != position)
            {
                column.MoveTo(position, now);
            }
        }
    }

    private static BoardColumnDto ToDto(BoardColumn column)
        => new(column.Id, column.Name, column.Position, column.ProjectId, column.CreatedAt, column.UpdatedAt);
}
