using Finanzas.Domain.Entities;

namespace Finanzas.Application.Abstractions;

/// <summary>Puerto de salida: la capa de infraestructura decide cómo se guarda.</summary>
public interface IMovimientoRepository
{
    Task AgregarAsync(Movimiento movimiento, CancellationToken ct);
    Task<bool> EliminarAsync(string id, CancellationToken ct);

    /// <summary>Movimientos del mes más los recurrentes que ya empezaron.</summary>
    Task<IReadOnlyList<Movimiento>> ListarDelMesAsync(int anio, int mes, CancellationToken ct);
}
