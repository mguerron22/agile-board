namespace AgileBoard.Application.Abstractions.Security;

/// <summary>
/// Autorización por proyecto. Verifica en la capa de aplicación (no solo en el
/// controlador) que el usuario autenticado tenga acceso antes de operar.
/// </summary>
public interface IProjectAccessService
{
    /// <summary>
    /// Garantiza que el usuario autenticado sea miembro del proyecto.
    /// Lanza <c>NotFoundException</c> si el proyecto no existe y
    /// <c>ForbiddenException</c> si el usuario no es miembro.
    /// </summary>
    Task EnsureMemberAsync(Guid projectId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Garantiza que el usuario autenticado sea el propietario del proyecto.
    /// Requerido para operaciones sensibles (eliminar proyecto, administrar miembros).
    /// </summary>
    Task EnsureOwnerAsync(Guid projectId, CancellationToken cancellationToken = default);
}
