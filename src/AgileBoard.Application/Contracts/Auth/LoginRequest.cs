namespace AgileBoard.Application.Contracts.Auth;

/// <summary>Credenciales de acceso enviadas al endpoint de login.</summary>
public sealed record LoginRequest
{
    public string Email { get; init; } = string.Empty;
    public string Password { get; init; } = string.Empty;
}
