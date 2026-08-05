using AgileBoard.Application.Contracts.Tasks;
using AgileBoard.Application.Features.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AgileBoard.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/projects/{projectId:guid}/tasks")]
public sealed class TasksController : ControllerBase
{
    private readonly ITaskService _taskService;

    public TasksController(ITaskService taskService)
    {
        _taskService = taskService;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<BoardTaskDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<BoardTaskDto>>> GetTasks(
        Guid projectId,
        [FromQuery] TaskListQuery query,
        CancellationToken cancellationToken)
    {
        var tasks = await _taskService.GetTasksAsync(projectId, query, cancellationToken);
        return Ok(tasks);
    }

    [HttpGet("{taskId:guid}")]
    [ProducesResponseType(typeof(BoardTaskDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<BoardTaskDto>> GetTask(Guid projectId, Guid taskId, CancellationToken cancellationToken)
    {
        var task = await _taskService.GetTaskAsync(projectId, taskId, cancellationToken);
        return Ok(task);
    }

    [HttpPost]
    [ProducesResponseType(typeof(BoardTaskDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<BoardTaskDto>> CreateTask(
        Guid projectId,
        CreateTaskRequest request,
        CancellationToken cancellationToken)
    {
        var task = await _taskService.CreateAsync(projectId, request, cancellationToken);
        return CreatedAtAction(nameof(GetTask), new { projectId, taskId = task.Id }, task);
    }

    [HttpPut("{taskId:guid}")]
    [ProducesResponseType(typeof(BoardTaskDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<BoardTaskDto>> UpdateTask(
        Guid projectId,
        Guid taskId,
        UpdateTaskRequest request,
        CancellationToken cancellationToken)
    {
        var task = await _taskService.UpdateAsync(projectId, taskId, request, cancellationToken);
        return Ok(task);
    }

    [HttpDelete("{taskId:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteTask(Guid projectId, Guid taskId, CancellationToken cancellationToken)
    {
        await _taskService.DeleteAsync(projectId, taskId, cancellationToken);
        return NoContent();
    }

    [HttpPut("{taskId:guid}/move")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> MoveTask(
        Guid projectId,
        Guid taskId,
        MoveTaskRequest request,
        CancellationToken cancellationToken)
    {
        await _taskService.MoveAsync(projectId, taskId, request, cancellationToken);
        return NoContent();
    }
}
