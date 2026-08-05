namespace AgileBoard.Application.Contracts.Auth;

/// <summary>
/// Información segura del usuario autenticado. Nunca incluye el hash de contraseña.
/// </summary>
public sealed record AuthUserDto(Guid Id, string Name, string Email);
