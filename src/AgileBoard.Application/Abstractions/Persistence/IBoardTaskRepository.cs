using AgileBoard.Application.Common.Filtering;
using AgileBoard.Application.Contracts.Tasks;
using AgileBoard.Domain.Entities;

namespace AgileBoard.Application.Abstractions.Persistence;

/// <summary>Acceso a la persistencia de tareas del tablero.</summary>
public interface IBoardTaskRepository
{
    /// <summary>Obtiene una tarea rastreada verificando que pertenezca al proyecto.</summary>
    Task<BoardTask?> GetForProjectAsync(Guid projectId, Guid taskId, CancellationToken cancellationToken = default);

    /// <summary>Proyección de solo lectura de una tarea del proyecto, con el responsable.</summary>
    Task<BoardTaskDto?> GetDtoAsync(Guid projectId, Guid taskId, CancellationToken cancellationToken = default);

    /// <summary>Tareas de una columna rastreadas y ordenadas por posición (para reordenar).</summary>
    Task<IReadOnlyList<BoardTask>> GetByColumnOrderedAsync(Guid columnId, CancellationToken cancellationToken = default);

    /// <summary>Proyección de solo lectura de las tareas del proyecto según el filtro.</summary>
    Task<IReadOnlyList<BoardTaskDto>> GetDtosAsync(
        Guid projectId,
        TaskFilter filter,
        CancellationToken cancellationToken = default);

    /// <summary>Cantidad de tareas de una columna (usada para calcular la posición final).</summary>
    Task<int> CountInColumnAsync(Guid columnId, CancellationToken cancellationToken = default);

    void Add(BoardTask task);

    void Remove(BoardTask task);
}
