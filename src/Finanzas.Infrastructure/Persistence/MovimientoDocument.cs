using Finanzas.Domain.Entities;
using Finanzas.Domain.Enums;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Finanzas.Infrastructure.Persistence;

/// <summary>Forma en que un movimiento se guarda en MongoDB (separada de la entidad de dominio).</summary>
internal sealed class MovimientoDocument
{
    [BsonId]
    public string Id { get; set; } = default!;

    [BsonRepresentation(BsonType.String)]
    public TipoMovimiento Tipo { get; set; }

    [BsonRepresentation(BsonType.Decimal128)]
    public decimal Monto { get; set; }

    public string Categoria { get; set; } = default!;
    public string? Descripcion { get; set; }

    [BsonDateTimeOptions(Kind = DateTimeKind.Utc)]
    public DateTime Fecha { get; set; }

    public bool EsRecurrente { get; set; }

    public static MovimientoDocument Desde(Movimiento m) => new()
    {
        Id = m.Id,
        Tipo = m.Tipo,
        Monto = m.Monto,
        Categoria = m.Categoria,
        Descripcion = m.Descripcion,
        Fecha = m.Fecha.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc),
        EsRecurrente = m.EsRecurrente
    };

    public Movimiento ADominio() =>
        Movimiento.Restaurar(Id, Tipo, Monto, Categoria, Descripcion, DateOnly.FromDateTime(Fecha), EsRecurrente);
}
