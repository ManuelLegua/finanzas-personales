using Finanzas.Domain.Entities;
using Finanzas.Domain.Enums;

namespace Finanzas.Application.Movimientos;

public sealed record MovimientoDto(
    string Id,
    TipoMovimiento Tipo,
    decimal Monto,
    string Categoria,
    string? Descripcion,
    DateOnly Fecha,
    bool EsRecurrente)
{
    public static MovimientoDto Desde(Movimiento m) =>
        new(m.Id, m.Tipo, m.Monto, m.Categoria, m.Descripcion, m.Fecha, m.EsRecurrente);
}
