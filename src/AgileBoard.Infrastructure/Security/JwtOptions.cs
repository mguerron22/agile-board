namespace AgileBoard.Infrastructure.Security;

/// <summary>
/// Opciones de configuración del JWT, enlazadas desde la sección "Jwt".
/// La clave de firma se obtiene de configuración externa / variables de entorno.
/// </summary>
public sealed class JwtOptions
{
    public const string SectionName = "Jwt";

    public string Issuer { get; set; } = string.Empty;
    public string Audience { get; set; } = string.Empty;
    public string SigningKey { get; set; } = string.Empty;
    public int ExpirationMinutes { get; set; } = 60;

    /// <summary>Tolerancia de reloj (en segundos) para la validación de expiración.</summary>
    public int ClockSkewSeconds { get; set; } = 30;
}
