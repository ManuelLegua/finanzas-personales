using FluentValidation;
using MediatR;

namespace Finanzas.Application.Common;

/// <summary>Valida cada comando antes de que llegue a su handler.</summary>
public sealed class ValidationBehavior<TRequest, TResponse>(IEnumerable<IValidator<TRequest>> validators)
    : IPipelineBehavior<TRequest, TResponse> where TRequest : notnull
{
    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken ct)
    {
        if (!validators.Any())
            return await next();

        var contexto = new ValidationContext<TRequest>(request);
        var errores = (await Task.WhenAll(validators.Select(v => v.ValidateAsync(contexto, ct))))
            .SelectMany(r => r.Errors)
            .Where(e => e is not null)
            .ToList();

        if (errores.Count > 0)
            throw new ValidationException(errores);

        return await next();
    }
}
