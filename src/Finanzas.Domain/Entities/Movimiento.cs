using Finanzas.Domain.Enums;
using Finanzas.Domain.Exceptions;

namespace Finanzas.Domain.Entities;

/// <summary>
/// Un ingreso o un gasto en soles. Si es recurrente, se repite cada mes
/// desde su fecha de inicio (por ejemplo: alquiler, internet, sueldo).
/// </summary>
public sealed class Movimiento
{
    public string Id { get; private set; }
    public TipoMovimiento Tipo { get; private set; }
    public decimal Monto { get; private set; }
    public string Categoria { get; private set; }
    public string? Descripcion { get; private set; }
    public DateOnly Fecha { get; private set; }
    public bool EsRecurrente { get; private set; }

    private Movimiento(string id, TipoMovimiento tipo, decimal monto, string categoria,
        string? descripcion, DateOnly fecha, bool esRecurrente)
    {
        Id = id;
        Tipo = tipo;
        Monto = monto;
        Categoria = categoria;
        Descripcion = descripcion;
        Fecha = fecha;
        EsRecurrente = esRecurrente;
    }

    public static Movimiento Crear(TipoMovimiento tipo, decimal monto, string categoria,
        string? descripcion, DateOnly fecha, bool esRecurrente)
    {
        if (monto <= 0)
            throw new DomainException("El monto debe ser mayor que cero.");
        if (string.IsNullOrWhiteSpace(categoria))
            throw new DomainException("La categoría es obligatoria.");

        return new Movimiento(Guid.NewGuid().ToString("N"), tipo, decimal.Round(monto, 2),
            categoria.Trim(), descripcion?.Trim(), fecha, esRecurrente);
    }

    /// <summary>Reconstruye la entidad desde la base de datos.</summary>
    public static Movimiento Restaurar(string id, TipoMovimiento tipo, decimal monto, string categoria,
        string? descripcion, DateOnly fecha, bool esRecurrente)
        => new(id, tipo, monto, categoria, descripcion, fecha, esRecurrente);

    /// <summary>¿Cuenta este movimiento en el mes indicado?</summary>
    public bool AplicaEnMes(int anio, int mes)
    {
        var inicioMes = new DateOnly(anio, mes, 1);
        var finMes = inicioMes.AddMonths(1).AddDays(-1);

        return EsRecurrente
            ? Fecha <= finMes
            : Fecha >= inicioMes && Fecha <= finMes;
    }
}
