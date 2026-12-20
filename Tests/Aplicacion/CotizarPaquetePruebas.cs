using MS.InterLogistico.backend.Aplicacion.CasosDeUso;
using MS.InterLogistico.backend.Aplicacion.Excepciones;
using MS.InterLogistico.backend.Dominio.Dtos;
using MS.InterLogistico.backend.Dominio.Entidades;
using Tests.Ayudantes;

namespace Tests.Aplicacion;

public sealed class CotizarPaquetePruebas
{
    [Theory]
    [InlineData(4, 0.4, 0.3, 0.2, 80000, 45000, 450, 8635.50, 54085.50)]
    [InlineData(8, 0.5, 0.5, 0.4, 600000, 51000, 1275, 9932.25, 62207.25)]
    [InlineData(15, 1, 1, 1, 1200000, 65000, 2600, 12844, 80444)]
    public async Task Cotizar_CoincideConLosTresEjemplosDeLaPrueba(double peso, double largo, double ancho,
        double alto, double declarado, double bruto, double cargo, double iva, double total)
    {
        CotizarPaquete caso = new(new RepositorioParametrosPruebas());
        ResultadoCotizacionDto resultado = await caso.EjecutarAsync(new SolicitudCotizacionDto(
            (decimal)peso, (decimal)largo, (decimal)ancho, (decimal)alto, (decimal)declarado), CancellationToken.None);
        Assert.Equal((decimal)bruto, resultado.ValorBruto);
        Assert.Equal((decimal)cargo, resultado.CargoValorDeclarado);
        Assert.Equal((decimal)iva, resultado.Iva);
        Assert.Equal((decimal)total, resultado.Total);
    }

    [Theory]
    [InlineData(100000, 0.01)]
    [InlineData(100001, 0.015)]
    [InlineData(500000, 0.015)]
    [InlineData(500001, 0.025)]
    [InlineData(750000, 0.025)]
    [InlineData(750001, 0.03)]
    [InlineData(1000000, 0.03)]
    [InlineData(1000001, 0.04)]
    [InlineData(1500000, 0.04)]
    public async Task Cotizar_RespetaTodosLosLimitesDeLosRangos(int declarado, double porcentaje)
    {
        ResultadoCotizacionDto resultado = await new CotizarPaquete(new RepositorioParametrosPruebas()).EjecutarAsync(
            new SolicitudCotizacionDto(5, 1.2m, 1, 1, declarado), CancellationToken.None);
        Assert.Equal(1.2m, resultado.Volumen);
        Assert.Equal((decimal)porcentaje, resultado.PorcentajeRecargo);
    }

    [Theory]
    [InlineData(0, 1, 1, 1, 100)]
    [InlineData(1, 0, 1, 1, 100)]
    [InlineData(1, 1, 0, 1, 100)]
    [InlineData(1, 1, 1, 0, 100)]
    [InlineData(1, 1, 1, 1, 0)]
    [InlineData(1, 1, 1, 1, 1.5)]
    [InlineData(1, 1.1, 1.1, 1, 100)]
    [InlineData(1, 1, 1, 1, 1500001)]
    public async Task Cotizar_RechazaDatosInvalidosOLimitesExcedidos(double peso, double largo, double ancho,
        double alto, double declarado)
    {
        await Assert.ThrowsAsync<CotizacionInvalidaExcepcion>(() => new CotizarPaquete(new RepositorioParametrosPruebas())
            .EjecutarAsync(new SolicitudCotizacionDto((decimal)peso, (decimal)largo, (decimal)ancho,
                (decimal)alto, (decimal)declarado), CancellationToken.None));
    }

    [Fact]
    public async Task Cotizar_LeeLosParametrosActualizadosSinCacheNiRecompilacion()
    {
        RepositorioParametrosPruebas repositorio = new();
        CotizarPaquete caso = new(repositorio);
        SolicitudCotizacionDto solicitud = new(4, 0.4m, 0.3m, 0.2m, 80000);
        Assert.Equal(54085.50m, (await caso.EjecutarAsync(solicitud, CancellationToken.None)).Total);
        repositorio.Parametros!.TarifaBase = 50000;
        repositorio.Parametros.Rangos.First().Porcentaje = 0.02m;
        Assert.Equal(60690m, (await caso.EjecutarAsync(solicitud, CancellationToken.None)).Total);
        ParametrosCotizacionDto parametros = await new ConsultarParametrosCotizacion(repositorio).EjecutarAsync(CancellationToken.None);
        Assert.Equal(50000, parametros.TarifaBase);
        Assert.Equal(6000, parametros.FactorVolumetrico);
        Assert.Equal(0.02m, parametros.Rangos[0].Porcentaje);
        Assert.Equal(5, parametros.Rangos.Count);
    }

    [Theory]
    [InlineData("ausentes")]
    [InlineData("tarifa")]
    [InlineData("peso")]
    [InlineData("kilogramo")]
    [InlineData("declarado")]
    [InlineData("volumen")]
    [InlineData("iva-negativo")]
    [InlineData("iva-excesivo")]
    [InlineData("sin-rangos")]
    [InlineData("desde")]
    [InlineData("hasta")]
    [InlineData("porcentaje-negativo")]
    [InlineData("porcentaje-excesivo")]
    [InlineData("sin-cobertura")]
    [InlineData("factor-volumetrico")]
    public async Task Parametros_RechazaConfiguracionIncompletaOInconsistente(string escenario)
    {
        RepositorioParametrosPruebas repositorio = new();
        ParametrosCotizacion parametros = repositorio.Parametros!;
        switch (escenario)
        {
            case "ausentes": repositorio.Parametros = null; break;
            case "tarifa": parametros.TarifaBase = 0; break;
            case "peso": parametros.PesoBase = 0; break;
            case "factor-volumetrico": parametros.FactorVolumetrico = 0; break;
            case "kilogramo": parametros.ValorKilogramoAdicional = -1; break;
            case "declarado": parametros.ValorDeclaradoMaximo = 0; break;
            case "volumen": parametros.VolumenMaximo = 0; break;
            case "iva-negativo": parametros.TasaIva = -1; break;
            case "iva-excesivo": parametros.TasaIva = 2; break;
            case "sin-rangos": parametros.Rangos.Clear(); break;
            case "desde": parametros.Rangos.First().DesdeExclusivo = 1; break;
            case "hasta": parametros.Rangos.First().HastaIncluido = 0; break;
            case "porcentaje-negativo": parametros.Rangos.First().Porcentaje = -1; break;
            case "porcentaje-excesivo": parametros.Rangos.First().Porcentaje = 2; break;
            case "sin-cobertura": parametros.ValorDeclaradoMaximo = 1600000; break;
        }
        await Assert.ThrowsAsync<ParametrosCotizacionNoDisponiblesExcepcion>(() =>
            new ConsultarParametrosCotizacion(repositorio).EjecutarAsync(CancellationToken.None));
    }
    [Theory]
    [InlineData(5, 2000, 0.015, 0.19, 1001, 15.02, 193.04, 1209.06)]
    [InlineData(5.005, 2000, 0.015, 0.19, 1011, 15.17, 194.97, 1221.14)]
    [InlineData(5, 2000, 0, 0.015, 1001, 0, 15.02, 1016.02)]
    [InlineData(5.5, 2.01, 0, 0, 1002.01, 0, 0, 1002.01)]
    public async Task Cotizar_RedondeaMediosCentavosEnPesoRecargoEIva(decimal peso, decimal tarifaAdicional,
        decimal porcentajeRecargo, decimal porcentajeIva, decimal bruto, decimal cargo, decimal iva, decimal total)
    {
        RepositorioParametrosPruebas repositorio = new();
        repositorio.Parametros!.TarifaBase = 1001;
        repositorio.Parametros.ValorKilogramoAdicional = tarifaAdicional;
        repositorio.Parametros.TasaIva = porcentajeIva;
        repositorio.Parametros.Rangos.First().Porcentaje = porcentajeRecargo;
        ResultadoCotizacionDto resultado = await new CotizarPaquete(repositorio).EjecutarAsync(
            new SolicitudCotizacionDto(peso, 0.4m, 0.3m, 0.2m, 80000), CancellationToken.None);
        Assert.Equal(bruto, resultado.ValorBruto);
        Assert.Equal(cargo, resultado.CargoValorDeclarado);
        Assert.Equal(iva, resultado.Iva);
        Assert.Equal(total, resultado.Total);
    }

}
