using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc;
using MS.InterLogistico.backend.Dominio.Dtos;
using Tests.Ayudantes;

namespace Tests.Presentacion;

public sealed class CotizacionesPruebas
{
    [Fact]
    public async Task Cotizador_EsPublicoYCalculaDesdeParametrosDelServidor()
    {
        using FabricaApi fabrica = new();
        using HttpClient cliente = fabrica.CreateClient(new() { BaseAddress = new Uri("https://localhost") });
        using HttpResponseMessage parametros = await cliente.GetAsync("/api/cotizaciones/parametros");
        Assert.Equal(HttpStatusCode.OK, parametros.StatusCode);
        Assert.True(parametros.Headers.CacheControl?.NoStore);
        ParametrosCotizacionDto? configuracion = await parametros.Content.ReadFromJsonAsync<ParametrosCotizacionDto>();
        Assert.Equal(45000, configuracion?.TarifaBase);
        Assert.Equal(6000, configuracion?.FactorVolumetrico);
        using HttpResponseMessage respuesta = await cliente.PostAsJsonAsync("/api/cotizaciones", new SolicitudCotizacionDto(4, 0.4m, 0.3m, 0.2m, 80000));
        Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
        Assert.Equal(54085.50m, (await respuesta.Content.ReadFromJsonAsync<ResultadoCotizacionDto>())?.Total);
    }

    [Theory]
    [InlineData(0, 1, 1, 1, 100, HttpStatusCode.BadRequest)]
    [InlineData(1, 1.1, 1.1, 1, 100, HttpStatusCode.UnprocessableEntity)]
    [InlineData(1, 1, 1, 1, 1500001, HttpStatusCode.UnprocessableEntity)]
    [InlineData(1, 1, 1, 1, 1.5, HttpStatusCode.UnprocessableEntity)]
    public async Task Cotizador_ValidaEntradasYDevuelveErroresControlados(double peso, double largo,
        double ancho, double alto, double declarado, HttpStatusCode codigo)
    {
        using FabricaApi fabrica = new();
        using HttpClient cliente = fabrica.CreateClient(new() { BaseAddress = new Uri("https://localhost") });
        using HttpResponseMessage respuesta = await cliente.PostAsJsonAsync("/api/cotizaciones",
            new SolicitudCotizacionDto((decimal)peso, (decimal)largo, (decimal)ancho, (decimal)alto, (decimal)declarado));
        Assert.Equal(codigo, respuesta.StatusCode);
        Assert.Equal((int)codigo, (await respuesta.Content.ReadFromJsonAsync<ProblemDetails>())?.Status);
    }

    [Fact]
    public async Task Cotizador_SinParametrosNoExponeDetallesInternos()
    {
        using FabricaApi fabrica = new();
        fabrica.Parametros.Parametros = null;
        using HttpClient cliente = fabrica.CreateClient(new() { BaseAddress = new Uri("https://localhost") });
        using HttpResponseMessage respuesta = await cliente.GetAsync("/api/cotizaciones/parametros");
        Assert.Equal(HttpStatusCode.ServiceUnavailable, respuesta.StatusCode);
        Assert.Equal("Cotizador no disponible", (await respuesta.Content.ReadFromJsonAsync<ProblemDetails>())?.Title);
    }
}
