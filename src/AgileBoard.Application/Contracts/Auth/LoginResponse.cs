namespace AgileBoard.Application.Contracts.Auth;

/// <summary>Respuesta de un login exitoso: token, expiración y usuario seguro.</summary>
public sealed record LoginResponse(string Token, DateTime ExpiresAtUtc, AuthUserDto User);
