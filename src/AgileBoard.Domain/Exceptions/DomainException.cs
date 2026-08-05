namespace AgileBoard.Domain.Exceptions;

/// <summary>
/// Se lanza cuando se viola una invariante o regla de negocio del dominio.
/// La capa de API la traduce a una respuesta HTTP 409/400 mediante el
/// middleware global de excepciones.
/// </summary>
public class DomainException : Exception
{
    public DomainException(string message) : base(message)
    {
    }

    public DomainException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
