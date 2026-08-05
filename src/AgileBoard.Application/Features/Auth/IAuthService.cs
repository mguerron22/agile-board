using AgileBoard.Application.Contracts.Auth;

namespace AgileBoard.Application.Features.Auth;

/// <summary>Casos de uso de autenticación.</summary>
public interface IAuthService
{
    Task<LoginResponse> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default);

    Task<AuthUserDto> GetCurrentUserAsync(CancellationToken cancellationToken = default);
}
