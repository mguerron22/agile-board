using AgileBoard.Application.Abstractions.Reporting;
using AgileBoard.Application.Abstractions.Time;
using AgileBoard.Application.Common.Filtering;
using AgileBoard.Application.Contracts.Reports;
using AgileBoard.Domain.Entities;
using AgileBoard.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace AgileBoard.Infrastructure.Reporting;

/// <summary>
/// Obtiene los datos del reporte con una sola consulta proyectada. El mismo
/// <see cref="ProjectReportDto"/> alimenta a todos los exportadores.
/// </summary>
public sealed class ProjectReportDataProvider : IProjectReportDataProvider
{
    private readonly AgileBoardDbContext _context;
    private readonly IDateTimeProvider _clock;

    public ProjectReportDataProvider(AgileBoardDbContext context, IDateTimeProvider clock)
    {
        _context = context;
        _clock = clock;
    }

    public async Task<ProjectReportDto?> GetAsync(Guid projectId, TaskFilter filter, CancellationToken cancellationToken = default)
    {
        var project = await _context.Set<Project>()
            .AsNoTracking()
            .Where(p => p.Id == projectId)
            .Select(p => new
            {
                p.Id,
                p.Name,
                p.Description,
                p.StartDate,
                p.ExpectedEndDate,
                p.Status
            })
            .FirstOrDefaultAsync(cancellationToken);

        if (project is null)
        {
            return null;
        }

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

        var tasks = await query
            .OrderBy(x => x.Column.Position)
            .ThenBy(x => x.Task.Position)
            .Select(x => new ProjectReportTaskDto(
                x.Column.Name,
                x.Task.Title,
                _context.Set<User>().Where(u => u.Id == x.Task.AssigneeUserId).Select(u => u.Name).FirstOrDefault(),
                x.Task.Priority,
                x.Task.CreatedAt))
            .ToListAsync(cancellationToken);

        return new ProjectReportDto(
            project.Id,
            project.Name,
            project.Description,
            project.StartDate,
            project.ExpectedEndDate,
            project.Status,
            _clock.UtcNow,
            tasks);
    }
}
