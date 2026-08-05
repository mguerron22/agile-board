using AgileBoard.Application.Abstractions.Persistence;
using AgileBoard.Application.Abstractions.Security;
using AgileBoard.Application.Common.Exceptions;
using AgileBoard.Application.Contracts.Board;

namespace AgileBoard.Application.Features.Board;

/// <summary>
/// Implementación de la consulta del tablero. Verifica el acceso y delega en el
/// repositorio, que devuelve todo en una única proyección eficiente (sin N+1).
/// </summary>
public sealed class BoardService : IBoardService
{
    private readonly IBoardRepository _board;
    private readonly IProjectAccessService _access;

    public BoardService(IBoardRepository board, IProjectAccessService access)
    {
        _board = board;
        _access = access;
    }

    public async Task<BoardDto> GetBoardAsync(Guid projectId, CancellationToken cancellationToken = default)
    {
        await _access.EnsureMemberAsync(projectId, cancellationToken);

        return await _board.GetBoardAsync(projectId, cancellationToken)
               ?? throw new NotFoundException($"El proyecto {projectId} no existe.");
    }
}
