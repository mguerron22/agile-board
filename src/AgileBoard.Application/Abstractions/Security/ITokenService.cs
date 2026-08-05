using AgileBoard.Domain.Entities;

namespace AgileBoard.Application.Abstractions.Security;

/// <summary>Token de acceso emitido junto con su fecha de expiración en UTC.</summary>
public sealed record AccessToken(string Token, DateTime ExpiresAtUtc);

/// <summary>
/// Puerto para la emisión de tokens JWT. La implementación concreta reside en
/// Infrastructure y firma el token con la clave configurada.
/// </summary>
public interface ITokenService
{
    AccessToken Generate(User user);
}
