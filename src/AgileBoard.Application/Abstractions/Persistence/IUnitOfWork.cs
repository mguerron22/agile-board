using System.Data;

namespace AgileBoard.Application.Abstractions.Persistence;

/// <summary>Transacción de base de datos abstracta, confirmable o reversible.</summary>
public interface ITransaction : IAsyncDisposable
{
    Task CommitAsync(CancellationToken cancellationToken = default);

    Task RollbackAsync(CancellationToken cancellationToken = default);
}

/// <summary>
/// Unidad de trabajo. Coordina el guardado y las transacciones sin exponer
/// Entity Framework a la capa de aplicación. La implementación traduce los
/// conflictos de concurrencia a <c>ConflictException</c> (HTTP 409).
/// </summary>
public interface IUnitOfWork
{
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Inicia una transacción con el nivel de aislamiento indicado
    /// (por defecto <see cref="IsolationLevel.ReadCommitted"/>). Las operaciones
    /// de ordenamiento usan <see cref="IsolationLevel.RepeatableRead"/>.
    /// </summary>
    Task<ITransaction> BeginTransactionAsync(
        IsolationLevel isolationLevel = IsolationLevel.ReadCommitted,
        CancellationToken cancellationToken = default);
}
