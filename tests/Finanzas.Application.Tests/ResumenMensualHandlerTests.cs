using Finanzas.Application.Resumen;
using Finanzas.Domain.Entities;
using Finanzas.Domain.Enums;
using FluentAssertions;

namespace Finanzas.Application.Tests;

public class ResumenMensualHandlerTests
{
    [Fact]
    public async Task Calcula_ingresos_gastos_y_ahorro_del_mes()
    {
        var repo = new FakeMovimientoRepository();
        var ct = CancellationToken.None;
        await repo.AgregarAsync(Movimiento.Crear(TipoMovimiento.Ingreso, 3000, "Sueldo", null, new DateOnly(2026, 1, 30), true), ct);
        await repo.AgregarAsync(Movimiento.Crear(TipoMovimiento.Gasto, 800, "Vivienda", "Alquiler", new DateOnly(2026, 1, 5), true), ct);
        await repo.AgregarAsync(Movimiento.Crear(TipoMovimiento.Gasto, 400, "Comida", null, new DateOnly(2026, 12, 10), false), ct);
        await repo.AgregarAsync(Movimiento.Crear(TipoMovimiento.Gasto, 999, "Viajes", null, new DateOnly(2026, 11, 2), false), ct); // otro mes

        var resumen = await new ResumenMensualHandler(repo).Handle(new ResumenMensualQuery(2026, 12), ct);

        resumen.TotalIngresos.Should().Be(3000);
        resumen.TotalGastos.Should().Be(1200);
        resumen.GastosRecurrentes.Should().Be(800);
        resumen.AhorroPosible.Should().Be(1800);
        resumen.PorcentajeAhorro.Should().Be(60);
        resumen.GastosPorCategoria.Should().HaveCount(2);
        resumen.GastosPorCategoria[0].Categoria.Should().Be("Vivienda");
    }

    [Fact]
    public async Task Sin_ingresos_el_porcentaje_de_ahorro_es_cero()
    {
        var repo = new FakeMovimientoRepository();
        await repo.AgregarAsync(Movimiento.Crear(TipoMovimiento.Gasto, 50, "Transporte", null, new DateOnly(2026, 12, 3), false), default);

        var resumen = await new ResumenMensualHandler(repo).Handle(new ResumenMensualQuery(2026, 12), default);

        resumen.PorcentajeAhorro.Should().Be(0);
        resumen.AhorroPosible.Should().Be(-50);
    }
}
