using Finanzas.Application.Resumen;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Finanzas.Api.Controllers;

[ApiController]
[Route("api/resumen")]
public sealed class ResumenController(ISender sender) : ControllerBase
{
    /// <summary>Ingresos, gastos por categoría y ahorro posible del mes.</summary>
    [HttpGet("{anio:int}/{mes:int}")]
    public async Task<ActionResult<ResumenMensualDto>> Obtener(int anio, int mes, CancellationToken ct)
        => Ok(await sender.Send(new ResumenMensualQuery(anio, mes), ct));
}
