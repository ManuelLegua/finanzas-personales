using Finanzas.Application.Abstractions;
using Finanzas.Domain.Entities;
using Microsoft.Extensions.Options;
using MongoDB.Driver;

namespace Finanzas.Infrastructure.Persistence;

internal sealed class MongoMovimientoRepository : IMovimientoRepository
{
    private readonly IMongoCollection<MovimientoDocument> _coleccion;

    public MongoMovimientoRepository(IMongoClient client, IOptions<MongoSettings> settings)
    {
        _coleccion = client.GetDatabase(settings.Value.Database)
            .GetCollection<MovimientoDocument>("movimientos");
    }

    public Task AgregarAsync(Movimiento movimiento, CancellationToken ct)
        => _coleccion.InsertOneAsync(MovimientoDocument.Desde(movimiento), cancellationToken: ct);

    public async Task<bool> EliminarAsync(string id, CancellationToken ct)
    {
        var resultado = await _coleccion.DeleteOneAsync(d => d.Id == id, ct);
        return resultado.DeletedCount > 0;
    }

    public async Task<IReadOnlyList<Movimiento>> ListarDelMesAsync(int anio, int mes, CancellationToken ct)
    {
        var inicio = new DateTime(anio, mes, 1, 0, 0, 0, DateTimeKind.Utc);
        var siguiente = inicio.AddMonths(1);

        var f = Builders<MovimientoDocument>.Filter;
        var filtro = f.Or(
            f.And(f.Gte(d => d.Fecha, inicio), f.Lt(d => d.Fecha, siguiente)),
            f.And(f.Eq(d => d.EsRecurrente, true), f.Lt(d => d.Fecha, siguiente)));

        var documentos = await _coleccion.Find(filtro).ToListAsync(ct);
        return documentos.Select(d => d.ADominio()).ToList();
    }
}
