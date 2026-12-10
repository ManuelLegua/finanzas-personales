using Finanzas.Application.Abstractions;
using Finanzas.Domain.Enums;
using MediatR;

namespace Finanzas.Application.Resumen;

public sealed record GastoPorCategoriaDto(string Categoria, decimal Total, decimal Porcentaje);

public sealed record ResumenMensualDto(
    int Anio,
    int Mes,
    decimal TotalIngresos,
    decimal TotalGastos,
    decimal GastosRecurrentes,
    decimal AhorroPosible,
    decimal PorcentajeAhorro,
    IReadOnlyList<GastoPorCategoriaDto> GastosPorCategoria);

/// <summary>Cuánto entra, cuánto sale y cuánto puedes ahorrar en un mes.</summary>
public sealed record ResumenMensualQuery(int Anio, int Mes) : IRequest<ResumenMensualDto>;

public sealed class ResumenMensualHandler(IMovimientoRepository repositorio)
    : IRequestHandler<ResumenMensualQuery, ResumenMensualDto>
{
    public async Task<ResumenMensualDto> Handle(ResumenMensualQuery request, CancellationToken ct)
    {
        var movimientos = (await repositorio.ListarDelMesAsync(request.Anio, request.Mes, ct))
            .Where(m => m.AplicaEnMes(request.Anio, request.Mes))
            .ToList();

        var ingresos = movimientos.Where(m => m.Tipo == TipoMovimiento.Ingreso).Sum(m => m.Monto);
        var gastos = movimientos.Where(m => m.Tipo == TipoMovimiento.Gasto).ToList();
        var totalGastos = gastos.Sum(m => m.Monto);
        var recurrentes = gastos.Where(m => m.EsRecurrente).Sum(m => m.Monto);
        var ahorro = ingresos - totalGastos;

        var porCategoria = gastos
            .GroupBy(m => m.Categoria, StringComparer.OrdinalIgnoreCase)
            .Select(g =>
            {
                var total = g.Sum(m => m.Monto);
                return new GastoPorCategoriaDto(g.Key, total, Porcentaje(total, totalGastos));
            })
            .OrderByDescending(c => c.Total)
            .ToList();

        return new ResumenMensualDto(request.Anio, request.Mes, ingresos, totalGastos, recurrentes,
            ahorro, Porcentaje(ahorro, ingresos), porCategoria);
    }

    private static decimal Porcentaje(decimal parte, decimal total)
        => total == 0 ? 0 : decimal.Round(parte / total * 100, 1);
}
