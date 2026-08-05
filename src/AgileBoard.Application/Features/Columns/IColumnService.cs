using AgileBoard.Application.Contracts.Columns;

namespace AgileBoard.Application.Features.Columns;

/// <summary>Casos de uso de administración de columnas del tablero.</summary>
public interface IColumnService
{
    Task<IReadOnlyList<BoardColumnDto>> GetColumnsAsync(Guid projectId, CancellationToken cancellationToken = default);

    Task<BoardColumnDto> GetColumnAsync(Guid projectId, Guid columnId, CancellationToken cancellationToken = default);

    Task<BoardColumnDto> CreateAsync(Guid projectId, CreateColumnRequest request, CancellationToken cancellationToken = default);

    Task<BoardColumnDto> UpdateAsync(Guid projectId, Guid columnId, UpdateColumnRequest request, CancellationToken cancellationToken = default);

    Task DeleteAsync(Guid projectId, Guid columnId, CancellationToken cancellationToken = default);

    Task ReorderAsync(Guid projectId, ReorderColumnsRequest request, CancellationToken cancellationToken = default);
}
