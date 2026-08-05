namespace AgileBoard.Application.Abstractions.Security;

/// <summary>
/// Puerto para el hash y verificación de contraseñas. La implementación concreta
/// (PBKDF2) reside en Infrastructure; el dominio nunca maneja texto plano.
/// </summary>
public interface IPasswordHasher
{
    string Hash(string password);

    bool Verify(string password, string passwordHash);
}
