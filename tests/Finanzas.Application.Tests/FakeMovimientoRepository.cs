using Finanzas.Application.Abstractions;
using Finanzas.Domain.Entities;

namespace Finanzas.Application.Tests;

/// <summary>Repositorio en memoria para probar la lógica sin MongoDB.</summary>
internal sealed class FakeMovimientoRepository : IMovimientoRepository
{
    private readonly List<Movimiento> _datos = [];

    public Task AgregarAsync(Movimiento movimiento, CancellationToken ct)
    {
        _datos.Add(movimiento);
        return Task.CompletedTask;
    }

    public Task<bool> EliminarAsync(string id, CancellationToken ct)
        => Task.FromResult(_datos.RemoveAll(m => m.Id == id) > 0);

    public Task<IReadOnlyList<Movimiento>> ListarDelMesAsync(int anio, int mes, CancellationToken ct)
        => Task.FromResult<IReadOnlyList<Movimiento>>(_datos.ToList());
}
