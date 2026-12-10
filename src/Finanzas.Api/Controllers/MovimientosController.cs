using Finanzas.Application.Movimientos;
using Finanzas.Application.Movimientos.Crear;
using Finanzas.Application.Movimientos.Eliminar;
using Finanzas.Application.Movimientos.Listar;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Finanzas.Api.Controllers;

[ApiController]
[Route("api/movimientos")]
public sealed class MovimientosController(ISender sender) : ControllerBase
{
    /// <summary>Lista los movimientos de un mes (incluye los recurrentes).</summary>
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<MovimientoDto>>> Listar(
        [FromQuery] int anio, [FromQuery] int mes, CancellationToken ct)
        => Ok(await sender.Send(new ListarMovimientosQuery(anio, mes), ct));

    /// <summary>Registra un ingreso o un gasto.</summary>
    [HttpPost]
    public async Task<ActionResult<MovimientoDto>> Crear(CrearMovimientoCommand command, CancellationToken ct)
    {
        var creado = await sender.Send(command, ct);
        return Created($"/api/movimientos/{creado.Id}", creado);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Eliminar(string id, CancellationToken ct)
        => await sender.Send(new EliminarMovimientoCommand(id), ct) ? NoContent() : NotFound();
}
