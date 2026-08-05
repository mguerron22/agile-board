using System.Text.Json;
using AgileBoard.Application.Common.Exceptions;
using AgileBoard.Domain.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace AgileBoard.Api.Middleware;

/// <summary>
/// Middleware global que traduce las excepciones de dominio y aplicación en
/// respuestas <c>ProblemDetails</c> con el código HTTP correspondiente. Evita
/// bloques try-catch repetidos en los controladores y nunca expone la traza en
/// producción.
/// </summary>
public sealed class ExceptionHandlingMiddleware
{
    private static readonly JsonSerializerOptions SerializerOptions = new(JsonSerializerDefaults.Web);

    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;
    private readonly IHostEnvironment _environment;

    public ExceptionHandlingMiddleware(
        RequestDelegate next,
        ILogger<ExceptionHandlingMiddleware> logger,
        IHostEnvironment environment)
    {
        _next = next;
        _logger = logger;
        _environment = environment;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception exception)
        {
            await HandleAsync(context, exception);
        }
    }

    private async Task HandleAsync(HttpContext context, Exception exception)
    {
        var (status, title) = Map(exception);

        if (status == StatusCodes.Status500InternalServerError)
        {
            _logger.LogError(exception, "Error no controlado al procesar {Method} {Path}", context.Request.Method, context.Request.Path);
        }
        else
        {
            _logger.LogWarning("{Title} en {Method} {Path}: {Message}", title, context.Request.Method, context.Request.Path, exception.Message);
        }

        var problem = new ProblemDetails
        {
            Status = status,
            Title = title,
            Type = $"https://httpstatuses.io/{status}",
            Detail = status == StatusCodes.Status500InternalServerError && !_environment.IsDevelopment()
                ? "Ocurrió un error interno. Intente nuevamente más tarde."
                : exception.Message
        };

        if (exception is ValidationException validationException && validationException.Errors.Count > 0)
        {
            problem.Extensions["errors"] = validationException.Errors;
        }

        context.Response.StatusCode = status;
        context.Response.ContentType = "application/problem+json";
        await context.Response.WriteAsync(JsonSerializer.Serialize(problem, SerializerOptions));
    }

    private static (int Status, string Title) Map(Exception exception) => exception switch
    {
        ValidationException => (StatusCodes.Status400BadRequest, "Error de validación"),
        AuthenticationException => (StatusCodes.Status401Unauthorized, "No autenticado"),
        ForbiddenException => (StatusCodes.Status403Forbidden, "Acceso denegado"),
        NotFoundException => (StatusCodes.Status404NotFound, "Recurso no encontrado"),
        ConflictException => (StatusCodes.Status409Conflict, "Conflicto"),
        DomainException => (StatusCodes.Status409Conflict, "Regla de negocio no satisfecha"),
        _ => (StatusCodes.Status500InternalServerError, "Error interno del servidor")
    };
}
