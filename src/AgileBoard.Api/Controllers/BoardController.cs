using AgileBoard.Application.Contracts.Board;
using AgileBoard.Application.Features.Board;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AgileBoard.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/projects/{projectId:guid}/board")]
public sealed class BoardController : ControllerBase
{
    private readonly IBoardService _boardService;

    public BoardController(IBoardService boardService)
    {
        _boardService = boardService;
    }

    /// <summary>Devuelve el tablero completo: proyecto, miembros y columnas con tareas ordenadas.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(BoardDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<BoardDto>> GetBoard(Guid projectId, CancellationToken cancellationToken)
    {
        var board = await _boardService.GetBoardAsync(projectId, cancellationToken);
        return Ok(board);
    }
}
