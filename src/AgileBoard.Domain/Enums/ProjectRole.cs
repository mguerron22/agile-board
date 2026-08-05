namespace AgileBoard.Domain.Enums;

/// <summary>
/// Rol de un usuario dentro de un proyecto. El propietario tiene privilegios
/// exclusivos (eliminar el proyecto, administrar miembros).
/// </summary>
public enum ProjectRole
{
    Owner = 0,
    Member = 1
}
