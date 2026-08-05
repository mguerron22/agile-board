using AgileBoard.Application.Abstractions.Persistence;
using AgileBoard.Application.Contracts.Members;
using AgileBoard.Domain.Entities;
using AgileBoard.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace AgileBoard.Infrastructure.Persistence.Repositories;

public sealed class ProjectMemberRepository : IProjectMemberRepository
{
    private readonly AgileBoardDbContext _context;

    public ProjectMemberRepository(AgileBoardDbContext context)
    {
        _context = context;
    }

    public Task<bool> IsMemberAsync(Guid projectId, Guid userId, CancellationToken cancellationToken = default)
        => _context.Set<ProjectMember>()
            .AnyAsync(m => m.ProjectId == projectId && m.UserId == userId, cancellationToken);

    public Task<bool> IsOwnerAsync(Guid projectId, Guid userId, CancellationToken cancellationToken = default)
        => _context.Set<ProjectMember>()
            .AnyAsync(m => m.ProjectId == projectId && m.UserId == userId && m.Role == ProjectRole.Owner, cancellationToken);

    public async Task<IReadOnlyList<ProjectMemberDto>> GetByProjectAsync(Guid projectId, CancellationToken cancellationToken = default)
    {
        return await (from m in _context.Set<ProjectMember>().AsNoTracking()
                      join u in _context.Set<User>() on m.UserId equals u.Id
                      where m.ProjectId == projectId
                      orderby m.Role, u.Name
                      select new ProjectMemberDto(u.Id, u.Name, u.Email, m.Role, m.JoinedAt))
            .ToListAsync(cancellationToken);
    }
}
