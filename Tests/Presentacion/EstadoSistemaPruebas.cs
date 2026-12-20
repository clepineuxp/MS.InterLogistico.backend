using System.Net;
using System.Net.Http.Json;
using MS.InterLogistico.backend.Dominio.Dtos;
using Microsoft.AspNetCore.Mvc.Testing;
using Tests.Ayudantes;

namespace Tests.Presentacion;

public sealed class EstadoSistemaPruebas(FabricaApi fabrica)
    : IClassFixture<FabricaApi>
{
    [Fact]
    public async Task Consultar_DevuelveContratoJsonSinNecesitarBaseDatos()
    {
        using HttpClient cliente = fabrica.CreateClient(new WebApplicationFactoryClientOptions
        {
            BaseAddress = new Uri("https://localhost")
        });

        using HttpResponseMessage respuesta = await cliente.GetAsync("/api/estado");
        EstadoSistemaDto? estado = await respuesta.Content.ReadFromJsonAsync<EstadoSistemaDto>();

        Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
        Assert.Equal("application/json", respuesta.Content.Headers.ContentType?.MediaType);
        Assert.NotNull(estado);
        Assert.Equal("Disponible", estado.Estado);
        Assert.Equal("MS.InterLogistico.backend", estado.Nombre);
        Assert.InRange(estado.FechaUtc, DateTimeOffset.UtcNow.AddMinutes(-1), DateTimeOffset.UtcNow.AddMinutes(1));
    }

    [Theory]
    [InlineData("http://localhost:4200", true)]
    [InlineData("https://externo.example", false)]
    public async Task Cors_PermiteUnicamenteElOrigenConfigurado(string origen, bool permitido)
    {
        using HttpClient cliente = fabrica.CreateClient(new WebApplicationFactoryClientOptions
        {
            BaseAddress = new Uri("https://localhost")
        });
        using HttpRequestMessage solicitud = new(HttpMethod.Options, "/api/estado");
        solicitud.Headers.Add("Origin", origen);
        solicitud.Headers.Add("Access-Control-Request-Method", "GET");

        using HttpResponseMessage respuesta = await cliente.SendAsync(solicitud);

        Assert.Equal(permitido, respuesta.Headers.Contains("Access-Control-Allow-Origin"));
    }
    [Theory]
    [InlineData("Development", HttpStatusCode.OK)]
    [InlineData("Production", HttpStatusCode.NotFound)]
    public async Task Swagger_SePublicaSoloEnDesarrollo(string entorno, HttpStatusCode codigo)
    {
        using FabricaApi instancia = new() { Entorno = entorno };
        using HttpClient cliente = instancia.CreateClient(new WebApplicationFactoryClientOptions
        {
            BaseAddress = new Uri("https://localhost")
        });
        using HttpResponseMessage respuesta = await cliente.GetAsync("/swagger/v1/swagger.json");
        Assert.Equal(codigo, respuesta.StatusCode);
    }
}
