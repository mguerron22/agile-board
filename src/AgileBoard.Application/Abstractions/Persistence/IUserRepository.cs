using AgileBoard.Domain.Entities;

namespace AgileBoard.Application.Abstractions.Persistence;

/// <summary>Acceso a la persistencia de usuarios.</summary>
public interface IUserRepository
{
    Task<User?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<User?> GetByNormalizedEmailAsync(string normalizedEmail, CancellationToken cancellationToken = default);

    Task<bool> ExistsActiveAsync(Guid id, CancellationToken cancellationToken = default);

    void Add(User user);
}
