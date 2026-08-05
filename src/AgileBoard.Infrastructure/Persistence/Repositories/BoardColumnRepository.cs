using AgileBoard.Application.Abstractions.Persistence;
using AgileBoard.Application.Contracts.Columns;
using AgileBoard.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace AgileBoard.Infrastructure.Persistence.Repositories;

public sealed class BoardColumnRepository : IBoardColumnRepository
{
    private readonly AgileBoardDbContext _context;

    public BoardColumnRepository(AgileBoardDbContext context)
    {
        _context = context;
    }

    public Task<BoardColumn?> GetAsync(Guid projectId, Guid columnId, CancellationToken cancellationToken = default)
        => _context.Set<BoardColumn>()
            .FirstOrDefaultAsync(c => c.Id == columnId && c.ProjectId == projectId, cancellationToken);

    public async Task<IReadOnlyList<BoardColumn>> GetByProjectOrderedAsync(Guid projectId, CancellationToken cancellationToken = default)
        => await _context.Set<BoardColumn>()
            .Where(c => c.ProjectId == projectId)
            .OrderBy(c => c.Position)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<BoardColumnDto>> GetDtosByProjectAsync(Guid projectId, CancellationToken cancellationToken = default)
        => await _context.Set<BoardColumn>()
            .AsNoTracking()
            .Where(c => c.ProjectId == projectId)
            .OrderBy(c => c.Position)
            .Select(c => new BoardColumnDto(c.Id, c.Name, c.Position, c.ProjectId, c.CreatedAt, c.UpdatedAt))
            .ToListAsync(cancellationToken);

    public Task<int> CountAsync(Guid projectId, CancellationToken cancellationToken = default)
        => _context.Set<BoardColumn>().CountAsync(c => c.ProjectId == projectId, cancellationToken);

    public Task<bool> HasTasksAsync(Guid columnId, CancellationToken cancellationToken = default)
        => _context.Set<BoardTask>().AnyAsync(t => t.BoardColumnId == columnId, cancellationToken);

    public Task<bool> ExistsInProjectAsync(Guid projectId, Guid columnId, CancellationToken cancellationToken = default)
        => _context.Set<BoardColumn>().AnyAsync(c => c.Id == columnId && c.ProjectId == projectId, cancellationToken);

    public void Add(BoardColumn column)
        => _context.Set<BoardColumn>().Add(column);

    public void Remove(BoardColumn column)
        => _context.Set<BoardColumn>().Remove(column);
}
