using AgileBoard.Application.Abstractions.Persistence;
using AgileBoard.Application.Common.Filtering;
using AgileBoard.Application.Contracts.Tasks;
using AgileBoard.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace AgileBoard.Infrastructure.Persistence.Repositories;

public sealed class BoardTaskRepository : IBoardTaskRepository
{
    private readonly AgileBoardDbContext _context;

    public BoardTaskRepository(AgileBoardDbContext context)
    {
        _context = context;
    }

    public Task<BoardTask?> GetForProjectAsync(Guid projectId, Guid taskId, CancellationToken cancellationToken = default)
        => _context.Set<BoardTask>()
            .Where(t => t.Id == taskId
                        && _context.Set<BoardColumn>().Any(c => c.Id == t.BoardColumnId && c.ProjectId == projectId))
            .FirstOrDefaultAsync(cancellationToken);

    public Task<BoardTaskDto?> GetDtoAsync(Guid projectId, Guid taskId, CancellationToken cancellationToken = default)
        => (from t in _context.Set<BoardTask>().AsNoTracking()
            join c in _context.Set<BoardColumn>() on t.BoardColumnId equals c.Id
            where t.Id == taskId && c.ProjectId == projectId
            select new BoardTaskDto(
                t.Id,
                t.Title,
                t.Description,
                t.Priority,
                t.AssigneeUserId,
                _context.Set<User>().Where(u => u.Id == t.AssigneeUserId).Select(u => u.Name).FirstOrDefault(),
                t.BoardColumnId,
                t.Position,
                t.CreatedAt,
                t.UpdatedAt))
            .FirstOrDefaultAsync(cancellationToken);

    public async Task<IReadOnlyList<BoardTask>> GetByColumnOrderedAsync(Guid columnId, CancellationToken cancellationToken = default)
        => await _context.Set<BoardTask>()
            .Where(t => t.BoardColumnId == columnId)
            .OrderBy(t => t.Position)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<BoardTaskDto>> GetDtosAsync(
        Guid projectId,
        TaskFilter filter,
        CancellationToken cancellationToken = default)
    {
        var query = from t in _context.Set<BoardTask>().AsNoTracking()
                    join c in _context.Set<BoardColumn>() on t.BoardColumnId equals c.Id
                    where c.ProjectId == projectId
                    select new { Task = t, Column = c };

        if (filter.AssigneeUserId.HasValue)
        {
            query = query.Where(x => x.Task.AssigneeUserId == filter.AssigneeUserId.Value);
        }

        if (filter.Priority.HasValue)
        {
            query = query.Where(x => x.Task.Priority == filter.Priority.Value);
        }

        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            var pattern = $"%{filter.Search.Trim()}%";
            query = query.Where(x => EF.Functions.ILike(x.Task.Title, pattern));
        }

        return await query
            .OrderBy(x => x.Column.Position)
            .ThenBy(x => x.Task.Position)
            .Select(x => new BoardTaskDto(
                x.Task.Id,
                x.Task.Title,
                x.Task.Description,
                x.Task.Priority,
                x.Task.AssigneeUserId,
                _context.Set<User>().Where(u => u.Id == x.Task.AssigneeUserId).Select(u => u.Name).FirstOrDefault(),
                x.Task.BoardColumnId,
                x.Task.Position,
                x.Task.CreatedAt,
                x.Task.UpdatedAt))
            .ToListAsync(cancellationToken);
    }

    public Task<int> CountInColumnAsync(Guid columnId, CancellationToken cancellationToken = default)
        => _context.Set<BoardTask>().CountAsync(t => t.BoardColumnId == columnId, cancellationToken);

    public void Add(BoardTask task)
        => _context.Set<BoardTask>().Add(task);

    public void Remove(BoardTask task)
        => _context.Set<BoardTask>().Remove(task);
}
