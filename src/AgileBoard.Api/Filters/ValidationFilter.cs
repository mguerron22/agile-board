using AgileBoard.Application.Common.Exceptions;
using FluentValidation;
using Microsoft.AspNetCore.Mvc.Filters;
using ApplicationValidationException = AgileBoard.Application.Common.Exceptions.ValidationException;

namespace AgileBoard.Api.Filters;

/// <summary>
/// Filtro que ejecuta los validadores de FluentValidation sobre los argumentos de
/// las acciones (validación en el límite de entrada). Si hay errores, lanza una
/// <see cref="ApplicationValidationException"/> que el middleware traduce a HTTP 400.
/// </summary>
public sealed class ValidationFilter : IAsyncActionFilter
{
    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        var services = context.HttpContext.RequestServices;

        foreach (var argument in context.ActionArguments.Values)
        {
            if (argument is null)
            {
                continue;
            }

            var validatorType = typeof(IValidator<>).MakeGenericType(argument.GetType());
            if (services.GetService(validatorType) is not IValidator validator)
            {
                continue;
            }

            var validationContext = new ValidationContext<object>(argument);
            var result = await validator.ValidateAsync(validationContext, context.HttpContext.RequestAborted);

            if (!result.IsValid)
            {
                var errors = result.Errors
                    .GroupBy(error => error.PropertyName)
                    .ToDictionary(
                        group => group.Key,
                        group => group.Select(error => error.ErrorMessage).ToArray());

                throw new ApplicationValidationException(errors);
            }
        }

        await next();
    }
}
