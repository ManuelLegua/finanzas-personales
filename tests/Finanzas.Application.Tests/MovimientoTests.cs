using Finanzas.Domain.Entities;
using Finanzas.Domain.Enums;
using Finanzas.Domain.Exceptions;
using FluentAssertions;

namespace Finanzas.Application.Tests;

public class MovimientoTests
{
    [Fact]
    public void No_permite_montos_en_cero()
    {
        var crear = () => Movimiento.Crear(TipoMovimiento.Gasto, 0, "Comida", null, new DateOnly(2026, 12, 1), false);
        crear.Should().Throw<DomainException>();
    }

    [Theory]
    [InlineData(2026, 11, false)] // antes de empezar
    [InlineData(2026, 12, true)]  // el mes en que empieza
    [InlineData(2027, 3, true)]   // meses siguientes
    public void Un_gasto_recurrente_aplica_desde_su_fecha_de_inicio(int anio, int mes, bool esperado)
    {
        var alquiler = Movimiento.Crear(TipoMovimiento.Gasto, 800, "Vivienda", "Alquiler", new DateOnly(2026, 12, 5), true);
        alquiler.AplicaEnMes(anio, mes).Should().Be(esperado);
    }

    [Fact]
    public void Un_gasto_unico_solo_aplica_en_su_mes()
    {
        var cine = Movimiento.Crear(TipoMovimiento.Gasto, 40, "Ocio", null, new DateOnly(2026, 12, 20), false);
        cine.AplicaEnMes(2026, 12).Should().BeTrue();
        cine.AplicaEnMes(2027, 1).Should().BeFalse();
    }
}
