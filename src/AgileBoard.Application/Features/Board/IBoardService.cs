using AgileBoard.Application.Contracts.Board;

namespace AgileBoard.Application.Features.Board;

/// <summary>Caso de uso de consulta del tablero completo.</summary>
public interface IBoardService
{
    Task<BoardDto> GetBoardAsync(Guid projectId, CancellationToken cancellationToken = default);
}
