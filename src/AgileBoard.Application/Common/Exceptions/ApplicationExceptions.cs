namespace AgileBoard.Application.Common.Exceptions;

/// <summary>
/// Error de validación de entrada. Agrupa los errores por campo para que la API
/// los traduzca a una respuesta 400 con formato <c>ProblemDetails</c>.
/// </summary>
public sealed class ValidationException : Exception
{
    public IReadOnlyDictionary<string, string[]> Errors { get; }

    public ValidationException()
        : base("Se produjeron uno o más errores de validación.")
    {
        Errors = new Dictionary<string, string[]>();
    }

    public ValidationException(string message)
        : base(message)
    {
        Errors = new Dictionary<string, string[]>();
    }

    public ValidationException(IReadOnlyDictionary<string, string[]> errors)
        : this()
    {
        Errors = errors;
    }
}

/// <summary>Recurso inexistente. Se traduce a HTTP 404.</summary>
public sealed class NotFoundException : Exception
{
    public NotFoundException(string message) : base(message)
    {
    }
}

/// <summary>Acceso denegado por reglas de autorización. Se traduce a HTTP 403.</summary>
public sealed class ForbiddenException : Exception
{
    public ForbiddenException(string message) : base(message)
    {
    }
}

/// <summary>Conflicto de estado o concurrencia recuperable. Se traduce a HTTP 409.</summary>
public sealed class ConflictException : Exception
{
    public ConflictException(string message) : base(message)
    {
    }
}

/// <summary>Fallo de autenticación. Se traduce a HTTP 401 con un mensaje genérico.</summary>
public sealed class AuthenticationException : Exception
{
    public AuthenticationException(string message) : base(message)
    {
    }
}
