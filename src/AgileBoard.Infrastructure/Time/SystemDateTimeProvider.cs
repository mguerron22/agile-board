using AgileBoard.Application.Abstractions.Time;

namespace AgileBoard.Infrastructure.Time;

/// <summary>Implementación real del reloj basada en la hora UTC del sistema.</summary>
public sealed class SystemDateTimeProvider : IDateTimeProvider
{
    public DateTime UtcNow => DateTime.UtcNow;
}
