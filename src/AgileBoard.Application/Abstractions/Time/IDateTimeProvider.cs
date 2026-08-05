namespace AgileBoard.Application.Abstractions.Time;

/// <summary>
/// Abstracción de la fecha y hora actual. Permite obtener tiempos deterministas
/// en las pruebas y evita depender directamente de <see cref="DateTime.UtcNow"/>.
/// </summary>
public interface IDateTimeProvider
{
    DateTime UtcNow { get; }
}
