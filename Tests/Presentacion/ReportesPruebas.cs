using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using MS.InterLogistico.backend.Dominio.Dtos;
using Tests.Ayudantes;

namespace Tests.Presentacion;

public sealed class ReportesPruebas
{
    [Theory]
    [InlineData(null)]
    [InlineData("invalido")]
    public async Task Reporte_ExigeJwt(string? token)
    {
        using FabricaApi fabrica = new();
        using HttpClient cliente = fabrica.CreateClient(new() { BaseAddress = new Uri("https://localhost") });
        if (token is not null) { cliente.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token); }
        Assert.Equal(HttpStatusCode.Unauthorized, (await cliente.GetAsync("/api/reportes/ventas")).StatusCode);
    }

    [Fact]
    public async Task Reporte_ListaTodasLasVentasPaginadasSinModificarRegistros()
    {
        using FabricaApi fabrica = new();
        using HttpClient cliente = await CrearCliente(fabrica);
        ReporteVentasDto vacio = (await cliente.GetFromJsonAsync<ReporteVentasDto>("/api/reportes/ventas"))!;
        Assert.Empty(vacio.Ventas);
        Assert.Equal(1, vacio.Pagina);
        Assert.Equal(20, vacio.TamanoPagina);
        for (int indice = 0; indice < 3; indice++)
        {
            using HttpResponseMessage creado = await cliente.PostAsJsonAsync("/api/envios", DatosEnviosPruebas.Solicitud());
            Assert.Equal(HttpStatusCode.Created, creado.StatusCode);
        }
        fabrica.Envios.Envios[0].Liquidacion = null;
        using HttpResponseMessage respuesta = await cliente.GetAsync("/api/reportes/ventas?pagina=1&tamanoPagina=2");
        Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
        Assert.True(respuesta.Headers.CacheControl?.NoStore);
        ReporteVentasDto primera = (await respuesta.Content.ReadFromJsonAsync<ReporteVentasDto>())!;
        Assert.Equal(3, primera.TotalRegistros);
        Assert.Equal(new long[] { 1000003, 1000002 }, primera.Ventas.Select((VentaReporteDto venta) => venta.NumeroGuia));
        Assert.All(primera.Ventas, (VentaReporteDto venta) =>
        {
            Assert.Equal("Bogotá D.C.", venta.CiudadOrigen);
            Assert.Equal("Medellín", venta.CiudadDestino);
            Assert.Equal("Calle 10 # 20-30", venta.DireccionOrigen);
            Assert.Equal("Calle 10 # 20-30", venta.DireccionDestino);
            Assert.Equal(4, venta.Peso);
            Assert.Equal(80000, venta.ValorDeclarado);
            Assert.True(venta.TieneFactura);
        });
        ReporteVentasDto segunda = (await cliente.GetFromJsonAsync<ReporteVentasDto>("/api/reportes/ventas?pagina=2&tamanoPagina=2"))!;
        VentaReporteDto historico = Assert.Single(segunda.Ventas);
        Assert.Equal(1000001, historico.NumeroGuia);
        Assert.False(historico.TieneFactura);
        Assert.Equal(3, segunda.TotalRegistros);
        ReporteVentasDto fuera = (await cliente.GetFromJsonAsync<ReporteVentasDto>("/api/reportes/ventas?pagina=3&tamanoPagina=2"))!;
        Assert.Empty(fuera.Ventas);
        Assert.Equal(3, fabrica.Envios.Envios.Count);
    }

    [Theory]
    [InlineData("pagina=0")]
    [InlineData("pagina=abc")]
    [InlineData("tamanoPagina=0")]
    [InlineData("tamanoPagina=101")]
    [InlineData("pagina=2147483647&tamanoPagina=100")]
    public async Task Reporte_Devuelve400AnteConsultaInvalida(string consulta)
    {
        using FabricaApi fabrica = new();
        using HttpClient cliente = await CrearCliente(fabrica);
        Assert.Equal(HttpStatusCode.BadRequest, (await cliente.GetAsync("/api/reportes/ventas?" + consulta)).StatusCode);
        Assert.Empty(fabrica.Envios.Envios);
    }

    private static async Task<HttpClient> CrearCliente(FabricaApi fabrica)
    {
        HttpClient cliente = fabrica.CreateClient(new() { BaseAddress = new Uri("https://localhost") });
        using HttpResponseMessage respuesta = await cliente.PostAsJsonAsync("/api/autenticacion/iniciar-sesion",
            new SolicitudAutenticacionDto("operador.prueba", DatosAutenticacionPruebas.Contrasena));
        RespuestaAutenticacionDto sesion = (await respuesta.Content.ReadFromJsonAsync<RespuestaAutenticacionDto>())!;
        cliente.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", sesion.TokenAcceso);
        return cliente;
    }
}
