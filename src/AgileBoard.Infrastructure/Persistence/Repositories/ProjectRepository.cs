using AgileBoard.Application.Abstractions.Persistence;
using AgileBoard.Application.Common.Pagination;
using AgileBoard.Application.Contracts.Members;
using AgileBoard.Application.Contracts.Projects;
using AgileBoard.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace AgileBoard.Infrastructure.Persistence.Repositories;

public sealed class ProjectRepository : IProjectRepository
{
    private readonly AgileBoardDbContext _context;

    public ProjectRepository(AgileBoardDbContext context)
    {
        _context = context;
    }

    public Task<Project?> GetByIdAsync(Guid projectId, CancellationToken cancellationToken = default)
        => _context.Set<Project>().FirstOrDefaultAsync(p => p.Id == projectId, cancellationToken);

    public Task<Project?> GetByIdWithMembersAsync(Guid projectId, CancellationToken cancellationToken = default)
        => _context.Set<Project>()
            .Include(p => p.Members)
            .FirstOrDefaultAsync(p => p.Id == projectId, cancellationToken);

    public Task<ProjectDetailDto?> GetDetailAsync(Guid projectId, CancellationToken cancellationToken = default)
        => _context.Set<Project>()
            .AsNoTracking()
            .Where(p => p.Id == projectId)
            .Select(p => new ProjectDetailDto(
                p.Id,
                p.Name,
                p.Description,
                p.StartDate,
                p.ExpectedEndDate,
                p.Status,
                p.OwnerUserId,
                p.CreatedAt,
                p.UpdatedAt,
                (from m in _context.Set<ProjectMember>()
                 join u in _context.Set<User>() on m.UserId equals u.Id
                 where m.ProjectId == p.Id
                 orderby m.Role, u.Name
                 select new ProjectMemberDto(u.Id, u.Name, u.Email, m.Role, m.JoinedAt))
                .ToList()))
            .FirstOrDefaultAsync(cancellationToken);

    public async Task<PagedResult<ProjectSummaryDto>> GetPagedForUserAsync(
        Guid userId,
        ProjectListQuery query,
        CancellationToken cancellationToken = default)
    {
        var pageNumber = PaginationDefaults.NormalizePageNumber(query.PageNumber);
        var pageSize = PaginationDefaults.NormalizePageSize(query.PageSize);

        var projects = _context.Set<Project>()
            .AsNoTracking()
            .Where(p => _context.Set<ProjectMember>().Any(m => m.ProjectId == p.Id && m.UserId == userId));

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var pattern = $"%{query.Search.Trim()}%";
            projects = projects.Where(p => EF.Functions.ILike(p.Name, pattern));
        }

        if (query.Status.HasValue)
        {
            projects = projects.Where(p => p.Status == query.Status.Value);
        }

        var totalItems = await projects.CountAsync(cancellationToken);

        var items = await projects
            .OrderByDescending(p => p.CreatedAt)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Select(p => new ProjectSummaryDto(
                p.Id,
                p.Name,
                p.Description,
                p.Status,
                p.StartDate,
                p.ExpectedEndDate,
                p.OwnerUserId))
            .ToListAsync(cancellationToken);

        return new PagedResult<ProjectSummaryDto>(items, pageNumber, pageSize, totalItems);
    }

    public Task<bool> ExistsAsync(Guid projectId, CancellationToken cancellationToken = default)
        => _context.Set<Project>().AnyAsync(p => p.Id == projectId, cancellationToken);

    public void Add(Project project)
        => _context.Set<Project>().Add(project);

    public void Remove(Project project)
        => _context.Set<Project>().Remove(project);
}
