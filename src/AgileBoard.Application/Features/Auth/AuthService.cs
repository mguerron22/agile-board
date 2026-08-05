using AgileBoard.Application.Abstractions.Persistence;
using AgileBoard.Application.Abstractions.Security;
using AgileBoard.Application.Common.Exceptions;
using AgileBoard.Application.Contracts.Auth;

namespace AgileBoard.Application.Features.Auth;

/// <summary>
/// Servicio de autenticación. El login no revela si falló el correo o la
/// contraseña: ante cualquier fallo devuelve el mismo mensaje genérico.
/// </summary>
public sealed class AuthService : IAuthService
{
    private readonly IUserRepository _users;
    private readonly IPasswordHasher _passwordHasher;
    private readonly ITokenService _tokenService;
    private readonly ICurrentUser _currentUser;

    public AuthService(
        IUserRepository users,
        IPasswordHasher passwordHasher,
        ITokenService tokenService,
        ICurrentUser currentUser)
    {
        _users = users;
        _passwordHasher = passwordHasher;
        _tokenService = tokenService;
        _currentUser = currentUser;
    }

    public async Task<LoginResponse> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default)
    {
        // Se normaliza el correo directamente (sin lanzar por formato) para no
        // revelar información: cualquier fallo produce el mismo error genérico.
        var normalizedEmail = (request.Email ?? string.Empty).Trim().ToUpperInvariant();

        var user = await _users.GetByNormalizedEmailAsync(normalizedEmail, cancellationToken);

        if (user is null || !user.CanLogin || !_passwordHasher.Verify(request.Password, user.PasswordHash))
        {
            throw new AuthenticationException("Correo o contraseña incorrectos.");
        }

        var token = _tokenService.Generate(user);

        return new LoginResponse(
            token.Token,
            token.ExpiresAtUtc,
            new AuthUserDto(user.Id, user.Name, user.Email));
    }

    public async Task<AuthUserDto> GetCurrentUserAsync(CancellationToken cancellationToken = default)
    {
        var user = await _users.GetByIdAsync(_currentUser.UserId, cancellationToken)
                   ?? throw new NotFoundException("El usuario autenticado no existe.");

        return new AuthUserDto(user.Id, user.Name, user.Email);
    }
}
