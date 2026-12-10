using Finanzas.Application.Abstractions;
using Finanzas.Domain.Entities;
using Finanzas.Domain.Enums;
using FluentValidation;
using MediatR;

namespace Finanzas.Application.Movimientos.Crear;

public sealed record CrearMovimientoCommand(
    TipoMovimiento Tipo,
    decimal Monto,
    string Categoria,
    string? Descripcion,
    DateOnly Fecha,
    bool EsRecurrente) : IRequest<MovimientoDto>;

public sealed class CrearMovimientoValidator : AbstractValidator<CrearMovimientoCommand>
{
    public CrearMovimientoValidator()
    {
        RuleFor(x => x.Tipo).IsInEnum().WithMessage("El tipo debe ser Ingreso o Gasto.");
        RuleFor(x => x.Monto).GreaterThan(0).WithMessage("El monto debe ser mayor que cero.");
        RuleFor(x => x.Categoria)
            .NotEmpty().WithMessage("La categoría es obligatoria.")
            .MaximumLength(50).WithMessage("La categoría admite hasta 50 caracteres.");
        RuleFor(x => x.Descripcion).MaximumLength(200).WithMessage("La descripción admite hasta 200 caracteres.");
    }
}

public sealed class CrearMovimientoHandler(IMovimientoRepository repositorio)
    : IRequestHandler<CrearMovimientoCommand, MovimientoDto>
{
    public async Task<MovimientoDto> Handle(CrearMovimientoCommand request, CancellationToken ct)
    {
        var movimiento = Movimiento.Crear(request.Tipo, request.Monto, request.Categoria,
            request.Descripcion, request.Fecha, request.EsRecurrente);

        await repositorio.AgregarAsync(movimiento, ct);
        return MovimientoDto.Desde(movimiento);
    }
}
