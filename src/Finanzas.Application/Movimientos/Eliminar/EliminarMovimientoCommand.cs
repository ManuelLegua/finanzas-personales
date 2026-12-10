using Finanzas.Application.Abstractions;
using MediatR;

namespace Finanzas.Application.Movimientos.Eliminar;

public sealed record EliminarMovimientoCommand(string Id) : IRequest<bool>;

public sealed class EliminarMovimientoHandler(IMovimientoRepository repositorio)
    : IRequestHandler<EliminarMovimientoCommand, bool>
{
    public Task<bool> Handle(EliminarMovimientoCommand request, CancellationToken ct)
        => repositorio.EliminarAsync(request.Id, ct);
}
