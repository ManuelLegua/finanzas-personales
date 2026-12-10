using Finanzas.Domain.Exceptions;
using FluentValidation;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace Finanzas.Api.Middleware;

/// <summary>Convierte errores de validación y de dominio en respuestas 400 con ProblemDetails.</summary>
public sealed class ErrorHandler : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext context, Exception exception, CancellationToken ct)
    {
        ProblemDetails? problema = exception switch
        {
            ValidationException ve => new ValidationProblemDetails(
                ve.Errors.GroupBy(e => e.PropertyName)
                    .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).ToArray()))
            { Status = StatusCodes.Status400BadRequest, Title = "Datos no válidos" },
            DomainException de => new ProblemDetails
            { Status = StatusCodes.Status400BadRequest, Title = "Regla de negocio", Detail = de.Message },
            _ => null
        };

        if (problema is null) return false;

        context.Response.StatusCode = problema.Status!.Value;
        await context.Response.WriteAsJsonAsync(problema, problema.GetType(), ct);
        return true;
    }
}
