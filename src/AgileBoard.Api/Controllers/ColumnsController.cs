using AgileBoard.Application.Contracts.Columns;
using AgileBoard.Application.Features.Columns;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AgileBoard.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/projects/{projectId:guid}/columns")]
public sealed class ColumnsController : ControllerBase
{
    private readonly IColumnService _columnService;

    public ColumnsController(IColumnService columnService)
    {
        _columnService = columnService;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<BoardColumnDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<BoardColumnDto>>> GetColumns(Guid projectId, CancellationToken cancellationToken)
    {
        var columns = await _columnService.GetColumnsAsync(projectId, cancellationToken);
        return Ok(columns);
    }

    [HttpGet("{columnId:guid}")]
    [ProducesResponseType(typeof(BoardColumnDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<BoardColumnDto>> GetColumn(Guid projectId, Guid columnId, CancellationToken cancellationToken)
    {
        var column = await _columnService.GetColumnAsync(projectId, columnId, cancellationToken);
        return Ok(column);
    }

    [HttpPost]
    [ProducesResponseType(typeof(BoardColumnDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<BoardColumnDto>> CreateColumn(
        Guid projectId,
        CreateColumnRequest request,
        CancellationToken cancellationToken)
    {
        var column = await _columnService.CreateAsync(projectId, request, cancellationToken);
        return CreatedAtAction(nameof(GetColumn), new { projectId, columnId = column.Id }, column);
    }

    [HttpPut("{columnId:guid}")]
    [ProducesResponseType(typeof(BoardColumnDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<BoardColumnDto>> UpdateColumn(
        Guid projectId,
        Guid columnId,
        UpdateColumnRequest request,
        CancellationToken cancellationToken)
    {
        var column = await _columnService.UpdateAsync(projectId, columnId, request, cancellationToken);
        return Ok(column);
    }

    [HttpDelete("{columnId:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> DeleteColumn(Guid projectId, Guid columnId, CancellationToken cancellationToken)
    {
        await _columnService.DeleteAsync(projectId, columnId, cancellationToken);
        return NoContent();
    }

    [HttpPut("reorder")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> ReorderColumns(
        Guid projectId,
        ReorderColumnsRequest request,
        CancellationToken cancellationToken)
    {
        await _columnService.ReorderAsync(projectId, request, cancellationToken);
        return NoContent();
    }
}
