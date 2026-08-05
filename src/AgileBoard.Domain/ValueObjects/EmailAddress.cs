using System.Net.Mail;
using AgileBoard.Domain.Exceptions;

namespace AgileBoard.Domain.ValueObjects;

/// <summary>
/// Value Object que representa una dirección de correo válida y normalizada.
/// La normalización (mayúsculas invariantes) permite comparaciones e índices
/// únicos consistentes independientes de mayúsculas/minúsculas.
/// </summary>
public sealed class EmailAddress : IEquatable<EmailAddress>
{
    public const int MaxLength = 256;

    /// <summary>Correo tal como fue proporcionado (recortado de espacios).</summary>
    public string Value { get; }

    /// <summary>Forma normalizada (mayúsculas invariantes) usada para búsquedas e índices.</summary>
    public string Normalized { get; }

    private EmailAddress(string value, string normalized)
    {
        Value = value;
        Normalized = normalized;
    }

    /// <summary>
    /// Crea un <see cref="EmailAddress"/> validando obligatoriedad, longitud y formato.
    /// </summary>
    public static EmailAddress Create(string? email)
    {
        if (string.IsNullOrWhiteSpace(email))
        {
            throw new DomainException("El correo es obligatorio.");
        }

        var trimmed = email.Trim();

        if (trimmed.Length > MaxLength)
        {
            throw new DomainException($"El correo excede la longitud máxima permitida ({MaxLength}).");
        }

        if (!IsValidFormat(trimmed))
        {
            throw new DomainException($"El correo '{trimmed}' no tiene un formato válido.");
        }

        return new EmailAddress(trimmed, trimmed.ToUpperInvariant());
    }

    private static bool IsValidFormat(string email)
    {
        // MailAddress aplica una validación conforme a RFC. Se exige además que
        // no contenga espacios internos ni display name (address == entrada).
        return MailAddress.TryCreate(email, out var address)
               && address is not null
               && string.Equals(address.Address, email, StringComparison.Ordinal);
    }

    public bool Equals(EmailAddress? other)
        => other is not null && string.Equals(Normalized, other.Normalized, StringComparison.Ordinal);

    public override bool Equals(object? obj) => obj is EmailAddress other && Equals(other);

    public override int GetHashCode() => Normalized.GetHashCode(StringComparison.Ordinal);

    public override string ToString() => Value;
}
