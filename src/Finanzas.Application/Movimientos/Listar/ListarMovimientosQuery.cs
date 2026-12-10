using Finanzas.Application.Abstractions;
using MediatR;

namespace Finanzas.Application.Movimientos.Listar;

public sealed record ListarMovimientosQuery(int Anio, int Mes) : IRequest<IReadOnlyList<MovimientoDto>>;

public sealed class ListarMovimientosHandler(IMovimientoRepository repositorio)
    : IRequestHandler<ListarMovimientosQuery, IReadOnlyList<MovimientoDto>>
{
    public async Task<IReadOnlyList<MovimientoDto>> Handle(ListarMovimientosQuery request, CancellationToken ct)
    {
        var movimientos = await repositorio.ListarDelMesAsync(request.Anio, request.Mes, ct);
        return movimientos
            .Where(m => m.AplicaEnMes(request.Anio, request.Mes))
            .OrderByDescending(m => m.Fecha)
            .Select(MovimientoDto.Desde)
            .ToList();
    }
}
