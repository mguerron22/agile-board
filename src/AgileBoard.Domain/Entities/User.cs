using AgileBoard.Domain.Exceptions;
using AgileBoard.Domain.ValueObjects;

namespace AgileBoard.Domain.Entities;

/// <summary>
/// Usuario del sistema. El correo se persiste normalizado y con índice único.
/// La contraseña se guarda siempre como hash; nunca en texto plano.
/// </summary>
public sealed class User
{
    public const int MaxNameLength = 150;

    public Guid Id { get; private set; }
    public string Name { get; private set; } = null!;
    public string Email { get; private set; } = null!;
    public string NormalizedEmail { get; private set; } = null!;
    public string PasswordHash { get; private set; } = null!;
    public DateTime CreatedAt { get; private set; }
    public DateTime UpdatedAt { get; private set; }
    public bool IsActive { get; private set; }

    // Constructor requerido por EF Core para materializar la entidad.
    private User()
    {
    }

    private User(Guid id, string name, EmailAddress email, string passwordHash, bool isActive, DateTime now)
    {
        Id = id;
        Name = name;
        Email = email.Value;
        NormalizedEmail = email.Normalized;
        PasswordHash = passwordHash;
        IsActive = isActive;
        CreatedAt = now;
        UpdatedAt = now;
    }

    /// <summary>
    /// Crea un usuario activo. El <paramref name="passwordHash"/> debe venir ya
    /// hasheado por la capa de infraestructura; el dominio nunca maneja texto plano.
    /// </summary>
    public static User Create(string name, string email, string passwordHash, DateTime now)
    {
        ValidateName(name);
        ValidatePasswordHash(passwordHash);

        return new User(Guid.NewGuid(), name.Trim(), EmailAddress.Create(email), passwordHash, isActive: true, now);
    }

    /// <summary>
    /// Reconstruye un usuario con identificador conocido. Se utiliza en la semilla
    /// de migraciones para obtener valores deterministas.
    /// </summary>
    public static User Seed(Guid id, string name, string email, string passwordHash, DateTime now)
    {
        ValidateName(name);
        ValidatePasswordHash(passwordHash);

        if (id == Guid.Empty)
        {
            throw new DomainException("El identificador de la semilla no puede estar vacío.");
        }

        return new User(id, name.Trim(), EmailAddress.Create(email), passwordHash, isActive: true, now);
    }

    public void Rename(string name, DateTime now)
    {
        ValidateName(name);
        Name = name.Trim();
        UpdatedAt = now;
    }

    public void ChangeEmail(string email, DateTime now)
    {
        var normalized = EmailAddress.Create(email);
        Email = normalized.Value;
        NormalizedEmail = normalized.Normalized;
        UpdatedAt = now;
    }

    public void ChangePassword(string passwordHash, DateTime now)
    {
        ValidatePasswordHash(passwordHash);
        PasswordHash = passwordHash;
        UpdatedAt = now;
    }

    public void Activate(DateTime now)
    {
        IsActive = true;
        UpdatedAt = now;
    }

    public void Deactivate(DateTime now)
    {
        IsActive = false;
        UpdatedAt = now;
    }

    /// <summary>Un usuario inactivo no puede autenticarse.</summary>
    public bool CanLogin => IsActive;

    private static void ValidateName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new DomainException("El nombre del usuario es obligatorio.");
        }

        if (name.Trim().Length > MaxNameLength)
        {
            throw new DomainException($"El nombre del usuario no puede superar los {MaxNameLength} caracteres.");
        }
    }

    private static void ValidatePasswordHash(string passwordHash)
    {
        if (string.IsNullOrWhiteSpace(passwordHash))
        {
            throw new DomainException("El hash de contraseña es obligatorio.");
        }
    }
}
