using MS.InterLogistico.backend.Aplicacion.CasosDeUso;
using MS.InterLogistico.backend.Aplicacion.Excepciones;
using MS.InterLogistico.backend.Dominio.Dtos;
using Tests.Ayudantes;

namespace Tests.Aplicacion;

public sealed class ConsultarReporteVentasPruebas
{
    [Theory]
    [InlineData(0, 20)]
    [InlineData(-1, 20)]
    [InlineData(1, 0)]
    [InlineData(1, -1)]
    [InlineData(1, 101)]
    [InlineData(int.MaxValue, 100)]
    public async Task Consultar_RechazaPaginacionInvalida(int pagina, int tamanoPagina)
    {
        ConsultarReporteVentas caso = Crear();
        await Assert.ThrowsAsync<ConsultaReporteInvalidaExcepcion>(() => caso.EjecutarAsync(pagina, tamanoPagina, CancellationToken.None));
    }

    [Theory]
    [InlineData(1, 1)]
    [InlineData(2, 100)]
    [InlineData(int.MaxValue, 1)]
    public async Task Consultar_PermiteLimitesYRespetaCancelacion(int pagina, int tamanoPagina)
    {
        ConsultarReporteVentas caso = Crear();
        ReporteVentasDto reporte = await caso.EjecutarAsync(pagina, tamanoPagina, CancellationToken.None);
        Assert.Equal(pagina, reporte.Pagina);
        Assert.Equal(tamanoPagina, reporte.TamanoPagina);
        Assert.Equal(0, reporte.TotalRegistros);
        Assert.Empty(reporte.Ventas);
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => caso.EjecutarAsync(pagina, tamanoPagina, new CancellationToken(true)));
    }

    private static ConsultarReporteVentas Crear() => new(new RepositorioReporteVentasPruebas(new RepositorioEnviosPruebas(), new RepositorioCiudadesPruebas()));
}
