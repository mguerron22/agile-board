using AgileBoard.Application.Contracts.Board;

namespace AgileBoard.Application.Abstractions.Persistence;

/// <summary>
/// Consulta especializada del tablero. Devuelve el proyecto, sus miembros y sus
/// columnas con tareas en una única proyección eficiente, sin problemas N+1.
/// </summary>
public interface IBoardRepository
{
    Task<BoardDto?> GetBoardAsync(Guid projectId, CancellationToken cancellationToken = default);
}
