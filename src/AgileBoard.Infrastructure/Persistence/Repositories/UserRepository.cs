using AgileBoard.Application.Abstractions.Persistence;
using AgileBoard.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace AgileBoard.Infrastructure.Persistence.Repositories;

public sealed class UserRepository : IUserRepository
{
    private readonly AgileBoardDbContext _context;

    public UserRepository(AgileBoardDbContext context)
    {
        _context = context;
    }

    public Task<User?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        => _context.Set<User>().FirstOrDefaultAsync(u => u.Id == id, cancellationToken);

    public Task<User?> GetByNormalizedEmailAsync(string normalizedEmail, CancellationToken cancellationToken = default)
        => _context.Set<User>().FirstOrDefaultAsync(u => u.NormalizedEmail == normalizedEmail, cancellationToken);

    public Task<bool> ExistsActiveAsync(Guid id, CancellationToken cancellationToken = default)
        => _context.Set<User>().AnyAsync(u => u.Id == id && u.IsActive, cancellationToken);

    public void Add(User user)
        => _context.Set<User>().Add(user);
}
