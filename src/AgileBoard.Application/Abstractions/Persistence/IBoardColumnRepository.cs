using AgileBoard.Application.Contracts.Columns;
using AgileBoard.Domain.Entities;

namespace AgileBoard.Application.Abstractions.Persistence;

/// <summary>Acceso a la persistencia de columnas del tablero.</summary>
public interface IBoardColumnRepository
{
    /// <summary>Obtiene una columna rastreada verificando que pertenezca al proyecto.</summary>
    Task<BoardColumn?> GetAsync(Guid projectId, Guid columnId, CancellationToken cancellationToken = default);

    /// <summary>Columnas del proyecto rastreadas y ordenadas por posición (para reordenar).</summary>
    Task<IReadOnlyList<BoardColumn>> GetByProjectOrderedAsync(Guid projectId, CancellationToken cancellationToken = default);

    /// <summary>Proyección de solo lectura de las columnas del proyecto, ordenadas.</summary>
    Task<IReadOnlyList<BoardColumnDto>> GetDtosByProjectAsync(Guid projectId, CancellationToken cancellationToken = default);

    /// <summary>Cantidad de columnas del proyecto (usada para calcular la posición inicial).</summary>
    Task<int> CountAsync(Guid projectId, CancellationToken cancellationToken = default);

    /// <summary>Indica si la columna contiene al menos una tarea.</summary>
    Task<bool> HasTasksAsync(Guid columnId, CancellationToken cancellationToken = default);

    /// <summary>Verifica que la columna exista y pertenezca al proyecto.</summary>
    Task<bool> ExistsInProjectAsync(Guid projectId, Guid columnId, CancellationToken cancellationToken = default);

    void Add(BoardColumn column);

    void Remove(BoardColumn column);
}
