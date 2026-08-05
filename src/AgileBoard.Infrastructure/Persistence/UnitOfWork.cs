using System.Data;
using AgileBoard.Application.Abstractions.Persistence;
using AgileBoard.Application.Common.Exceptions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace AgileBoard.Infrastructure.Persistence;

/// <summary>
/// Unidad de trabajo sobre el DbContext. Traduce los conflictos de concurrencia
/// optimista (detectados por el token xmin de PostgreSQL) en
/// <see cref="ConflictException"/>, que la API responde como HTTP 409.
/// </summary>
public sealed class UnitOfWork : IUnitOfWork
{
    private readonly AgileBoardDbContext _context;

    public UnitOfWork(AgileBoardDbContext context)
    {
        _context = context;
    }

    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            return await _context.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException)
        {
            throw new ConflictException(
                "El recurso fue modificado por otra operación simultánea. Vuelva a intentarlo.");
        }
    }

    public async Task<ITransaction> BeginTransactionAsync(
        IsolationLevel isolationLevel = IsolationLevel.ReadCommitted,
        CancellationToken cancellationToken = default)
    {
        var transaction = await _context.Database.BeginTransactionAsync(isolationLevel, cancellationToken);
        return new EfTransaction(transaction);
    }

    private sealed class EfTransaction : ITransaction
    {
        private readonly IDbContextTransaction _transaction;

        public EfTransaction(IDbContextTransaction transaction)
        {
            _transaction = transaction;
        }

        public Task CommitAsync(CancellationToken cancellationToken = default)
            => _transaction.CommitAsync(cancellationToken);

        public Task RollbackAsync(CancellationToken cancellationToken = default)
            => _transaction.RollbackAsync(cancellationToken);

        public ValueTask DisposeAsync()
            => _transaction.DisposeAsync();
    }
}
