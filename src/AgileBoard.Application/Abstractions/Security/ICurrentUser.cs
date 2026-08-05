namespace AgileBoard.Application.Abstractions.Security;

/// <summary>
/// Abstracción del usuario autenticado en la petición actual. La implementación
/// (en la API) lee los claims del JWT desde el contexto HTTP.
/// </summary>
public interface ICurrentUser
{
    /// <summary>Identificador del usuario autenticado.</summary>
    Guid UserId { get; }

    /// <summary>Correo del usuario autenticado, si está disponible.</summary>
    string? Email { get; }

    /// <summary>Indica si existe un usuario autenticado en la petición.</summary>
    bool IsAuthenticated { get; }
}
