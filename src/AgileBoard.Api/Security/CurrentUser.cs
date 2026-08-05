using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using AgileBoard.Application.Abstractions.Security;

namespace AgileBoard.Api.Security;

/// <summary>
/// Implementación de <see cref="ICurrentUser"/> que obtiene la identidad desde los
/// claims del JWT de la petición HTTP actual.
/// </summary>
public sealed class CurrentUser : ICurrentUser
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public CurrentUser(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    private ClaimsPrincipal? Principal => _httpContextAccessor.HttpContext?.User;

    public bool IsAuthenticated => Principal?.Identity?.IsAuthenticated ?? false;

    public Guid UserId
    {
        get
        {
            var subject = Principal?.FindFirst(JwtRegisteredClaimNames.Sub)?.Value
                          ?? Principal?.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            return Guid.TryParse(subject, out var userId) ? userId : Guid.Empty;
        }
    }

    public string? Email
        => Principal?.FindFirst(JwtRegisteredClaimNames.Email)?.Value
           ?? Principal?.FindFirst(ClaimTypes.Email)?.Value;
}
