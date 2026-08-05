using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using AgileBoard.Application.Abstractions.Persistence;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace AgileBoard.Api.Realtime;

/// <summary>
/// Hub de SignalR del tablero. Requiere autenticación (el mismo JWT de la API).
/// Cada proyecto es un grupo <c>board:{projectId}</c>. Antes de unir una conexión
/// a un grupo se verifica que el usuario sea miembro del proyecto, de modo que una
/// sesión nunca reciba eventos de tableros a los que no pertenece.
/// </summary>
[Authorize]
public sealed class BoardHub : Hub
{
    private readonly IProjectMemberRepository _members;

    public BoardHub(IProjectMemberRepository members)
    {
        _members = members;
    }

    public static string GroupName(Guid projectId) => $"board:{projectId}";

    public async Task JoinBoard(Guid projectId)
    {
        var userId = GetUserId();

        if (userId == Guid.Empty || !await _members.IsMemberAsync(projectId, userId, Context.ConnectionAborted))
        {
            throw new HubException("No tiene acceso a este tablero.");
        }

        await Groups.AddToGroupAsync(Context.ConnectionId, GroupName(projectId), Context.ConnectionAborted);
        await Clients.Group(GroupName(projectId)).SendAsync("UserJoinedBoard", new { projectId, userId }, Context.ConnectionAborted);
    }

    public async Task LeaveBoard(Guid projectId)
    {
        var userId = GetUserId();

        await Groups.RemoveFromGroupAsync(Context.ConnectionId, GroupName(projectId), Context.ConnectionAborted);
        await Clients.Group(GroupName(projectId)).SendAsync("UserLeftBoard", new { projectId, userId }, Context.ConnectionAborted);
    }

    private Guid GetUserId()
    {
        var subject = Context.User?.FindFirst(JwtRegisteredClaimNames.Sub)?.Value
                      ?? Context.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        return Guid.TryParse(subject, out var userId) ? userId : Guid.Empty;
    }
}
