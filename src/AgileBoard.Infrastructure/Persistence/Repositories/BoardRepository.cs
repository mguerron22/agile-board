using AgileBoard.Application.Abstractions.Persistence;
using AgileBoard.Application.Contracts.Board;
using AgileBoard.Application.Contracts.Members;
using AgileBoard.Application.Contracts.Projects;
using AgileBoard.Application.Contracts.Tasks;
using AgileBoard.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace AgileBoard.Infrastructure.Persistence.Repositories;

/// <summary>
/// Construye el tablero con consultas proyectadas (sin N+1): una para el proyecto,
/// una para los miembros y una para las columnas con sus tareas anidadas.
/// </summary>
public sealed class BoardRepository : IBoardRepository
{
    private readonly AgileBoardDbContext _context;

    public BoardRepository(AgileBoardDbContext context)
    {
        _context = context;
    }

    public async Task<BoardDto?> GetBoardAsync(Guid projectId, CancellationToken cancellationToken = default)
    {
        var project = await _context.Set<Project>()
            .AsNoTracking()
            .Where(p => p.Id == projectId)
            .Select(p => new ProjectSummaryDto(
                p.Id,
                p.Name,
                p.Description,
                p.Status,
                p.StartDate,
                p.ExpectedEndDate,
                p.OwnerUserId))
            .FirstOrDefaultAsync(cancellationToken);

        if (project is null)
        {
            return null;
        }

        var members = await (from m in _context.Set<ProjectMember>().AsNoTracking()
                             join u in _context.Set<User>() on m.UserId equals u.Id
                             where m.ProjectId == projectId
                             orderby m.Role, u.Name
                             select new ProjectMemberDto(u.Id, u.Name, u.Email, m.Role, m.JoinedAt))
            .ToListAsync(cancellationToken);

        var columns = await _context.Set<BoardColumn>()
            .AsNoTracking()
            .Where(c => c.ProjectId == projectId)
            .OrderBy(c => c.Position)
            .Select(c => new BoardColumnWithTasksDto(
                c.Id,
                c.Name,
                c.Position,
                _context.Set<BoardTask>()
                    .Where(t => t.BoardColumnId == c.Id)
                    .OrderBy(t => t.Position)
                    .Select(t => new BoardTaskDto(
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
                    .ToList()))
            .ToListAsync(cancellationToken);

        return new BoardDto(project, members, columns);
    }
}
