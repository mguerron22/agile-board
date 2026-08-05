using AgileBoard.Application.Contracts.Members;
using AgileBoard.Application.Features.Members;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AgileBoard.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/projects/{projectId:guid}/members")]
public sealed class ProjectMembersController : ControllerBase
{
    private readonly IMemberService _memberService;

    public ProjectMembersController(IMemberService memberService)
    {
        _memberService = memberService;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<ProjectMemberDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<IReadOnlyList<ProjectMemberDto>>> GetMembers(Guid projectId, CancellationToken cancellationToken)
    {
        var members = await _memberService.GetMembersAsync(projectId, cancellationToken);
        return Ok(members);
    }

    [HttpPost]
    [ProducesResponseType(typeof(ProjectMemberDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ProjectMemberDto>> AddMember(
        Guid projectId,
        AddMemberRequest request,
        CancellationToken cancellationToken)
    {
        var member = await _memberService.AddMemberAsync(projectId, request, cancellationToken);
        return CreatedAtAction(nameof(GetMembers), new { projectId }, member);
    }

    [HttpDelete("{userId:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> RemoveMember(Guid projectId, Guid userId, CancellationToken cancellationToken)
    {
        await _memberService.RemoveMemberAsync(projectId, userId, cancellationToken);
        return NoContent();
    }
}
