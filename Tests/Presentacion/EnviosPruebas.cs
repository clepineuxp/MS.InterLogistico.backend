using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Nodes;
using Microsoft.AspNetCore.Mvc;
using MS.InterLogistico.backend.Dominio.Dtos;
using Tests.Ayudantes;

namespace Tests.Presentacion;

public sealed class EnviosPruebas
{
    [Fact]
    public async Task Registrar_Devuelve201YAsociaOperadorDelToken()
    {
        using FabricaApi fabrica = new();
        using HttpClient cliente = await CrearCliente(fabrica);
        IReadOnlyList<CiudadDto>? ciudades = await cliente.GetFromJsonAsync<IReadOnlyList<CiudadDto>>("/api/ciudades");
        Assert.Equal(2, ciudades!.Count);
        using HttpResponseMessage respuesta = await cliente.PostAsJsonAsync("/api/envios", DatosEnviosPruebas.Solicitud());
        Assert.Equal(HttpStatusCode.Created, respuesta.StatusCode);
        Assert.True(respuesta.Headers.CacheControl?.NoStore);
        EnvioRegistradoDto? registro = await respuesta.Content.ReadFromJsonAsync<EnvioRegistradoDto>();
        Assert.Equal(Assert.Single(fabrica.Envios.Envios).Identificador, registro!.Identificador);
        Assert.Equal(fabrica.Repositorio.Usuario!.Identificador, fabrica.Envios.Envios[0].OperadorIdentificador);
        Assert.Equal(1000001, registro.NumeroGuia);
        Assert.Equal(54085.50m, registro.Cobro.Total);
    }

    [Fact]
    public async Task Registrar_IgnoraGuiasEImportesEnviadosPorElCliente()
    {
        using FabricaApi fabrica = new();
        using HttpClient cliente = await CrearCliente(fabrica);
        JsonNode cuerpo = JsonSerializer.SerializeToNode(DatosEnviosPruebas.Solicitud(), new JsonSerializerOptions(JsonSerializerDefaults.Web))!;
        cuerpo["numeroGuia"] = 999;
        cuerpo["cobro"] = JsonNode.Parse("{\"total\":1}");
        using HttpResponseMessage respuesta = await cliente.PostAsJsonAsync("/api/envios", cuerpo);
        Assert.Equal(HttpStatusCode.Created, respuesta.StatusCode);
        EnvioRegistradoDto registro = (await respuesta.Content.ReadFromJsonAsync<EnvioRegistradoDto>())!;
        Assert.Equal(1000001, registro.NumeroGuia);
        Assert.Equal(54085.50m, registro.Cobro.Total);
        Assert.Equal(registro.Cobro.Total, Assert.Single(fabrica.Envios.Envios).Liquidacion!.Total);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("invalido")]
    public async Task Operaciones_ExigenToken(string? token)
    {
        using FabricaApi fabrica = new();
        using HttpClient cliente = fabrica.CreateClient(new() { BaseAddress = new Uri("https://localhost") });
        if (token is not null) { cliente.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token); }
        Assert.Equal(HttpStatusCode.Unauthorized, (await cliente.GetAsync("/api/ciudades")).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await cliente.PostAsJsonAsync("/api/envios", DatosEnviosPruebas.Solicitud())).StatusCode);
        Assert.Empty(fabrica.Envios.Envios);
    }

    [Theory]
    [InlineData("nombre")]
    [InlineData("apellido")]
    [InlineData("telefono")]
    [InlineData("documento")]
    [InlineData("direccion")]
    [InlineData("remitente")]
    [InlineData("destinatario")]
    [InlineData("paquete")]
    public async Task Contrato_RechazaCamposMalformadosCon400(string campo)
    {
        SolicitudEnvioDto solicitud = DatosEnviosPruebas.Solicitud();
        solicitud = campo switch
        {
            "nombre" => solicitud with { Remitente = solicitud.Remitente with { PrimerNombre = "Ana2" } },
            "apellido" => solicitud with { Destinatario = solicitud.Destinatario with { PrimerApellido = "" } },
            "telefono" => solicitud with { Remitente = solicitud.Remitente with { Telefono = "+57 300" } },
            "documento" => solicitud with { Remitente = solicitud.Remitente with { NumeroDocumento = "12-3" } },
            "direccion" => solicitud with { Destinatario = solicitud.Destinatario with { Direccion = "<script>" } },
            "remitente" => solicitud with { Remitente = null! },
            "destinatario" => solicitud with { Destinatario = null! },
            _ => solicitud with { Paquete = null! }
        };
        using FabricaApi fabrica = new();
        using HttpClient cliente = await CrearCliente(fabrica);
        using HttpResponseMessage respuesta = await cliente.PostAsJsonAsync("/api/envios", solicitud);
        Assert.Equal(HttpStatusCode.BadRequest, respuesta.StatusCode);
        Assert.NotEmpty((await respuesta.Content.ReadFromJsonAsync<ValidationProblemDetails>())!.Errors);
        Assert.Empty(fabrica.Envios.Envios);
    }

    [Theory]
    [InlineData("volumen")]
    [InlineData("declarado")]
    [InlineData("ciudad")]
    [InlineData("tipo-documento")]
    public async Task Negocio_RechazaCon422SinRegistrar(string escenario)
    {
        SolicitudEnvioDto solicitud = DatosEnviosPruebas.Solicitud();
        solicitud = escenario switch
        {
            "volumen" => solicitud with { Paquete = solicitud.Paquete with { Largo = 1.5m, Ancho = 1, Alto = 0.9m } },
            "declarado" => solicitud with { Paquete = solicitud.Paquete with { ValorDeclarado = 1500001 } },
            "ciudad" => solicitud with { Destinatario = solicitud.Destinatario with { CodigoCiudad = "99999" } },
            _ => solicitud with { Destinatario = solicitud.Destinatario with { NumeroDocumento = "AB123" } }
        };
        using FabricaApi fabrica = new();
        using HttpClient cliente = await CrearCliente(fabrica);
        using HttpResponseMessage respuesta = await cliente.PostAsJsonAsync("/api/envios", solicitud);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, respuesta.StatusCode);
        Assert.Equal("No es posible registrar el envio", (await respuesta.Content.ReadFromJsonAsync<ProblemDetails>())!.Title);
        Assert.Empty(fabrica.Envios.Envios);
    }

    [Fact]
    public async Task Documentos_DevuelveRemesaCompletaYFacturaHistoricaAlRemitente()
    {
        using FabricaApi fabrica = new();
        using HttpClient cliente = await CrearCliente(fabrica);
        SolicitudEnvioDto solicitud = DatosEnviosPruebas.Solicitud() with
        { Destinatario = DatosEnviosPruebas.Persona("05001") with { PrimerNombre = "Andrea" } };
        using HttpResponseMessage creado = await cliente.PostAsJsonAsync("/api/envios", solicitud);
        Assert.Equal(HttpStatusCode.Created, creado.StatusCode);
        fabrica.Parametros.Parametros = null;
        using HttpResponseMessage respuesta = await cliente.GetAsync("/api/envios/1000001/documentos");
        Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
        Assert.True(respuesta.Headers.CacheControl?.NoStore);
        DocumentosEnvioDto documentos = (await respuesta.Content.ReadFromJsonAsync<DocumentosEnvioDto>())!;
        Assert.Equal("Andrea", documentos.Remesa.Destinatario.PrimerNombre);
        Assert.Equal("María", documentos.Factura!.Titular.PrimerNombre);
        Assert.Equal("Bogotá D.C.", documentos.Factura.Titular.Ciudad);
        Assert.Equal("Calle 10 # 20-30", documentos.Factura.Titular.Direccion);
        Assert.Equal(54085.50m, documentos.Factura.Cobro.Total);
        Assert.Equal(1000001, documentos.Remesa.NumeroGuia);
        fabrica.Envios.Envios[0].Liquidacion = null;
        DocumentosEnvioDto historico = (await cliente.GetFromJsonAsync<DocumentosEnvioDto>("/api/envios/1000001/documentos"))!;
        Assert.Null(historico.Factura);
        Assert.Equal(documentos.Remesa, historico.Remesa);
        Assert.Single(fabrica.Envios.Envios);
    }

    [Fact]
    public async Task Documentos_ExigeJwtYDevuelve404Y409Controlados()
    {
        using FabricaApi fabrica = new();
        using HttpClient anonimo = fabrica.CreateClient(new() { BaseAddress = new Uri("https://localhost") });
        Assert.Equal(HttpStatusCode.Unauthorized, (await anonimo.GetAsync("/api/envios/1000001/documentos")).StatusCode);
        using HttpClient cliente = await CrearCliente(fabrica);
        using HttpResponseMessage ausente = await cliente.GetAsync("/api/envios/1000001/documentos");
        Assert.Equal(HttpStatusCode.NotFound, ausente.StatusCode);
        Assert.Equal("Envio no encontrado", (await ausente.Content.ReadFromJsonAsync<ProblemDetails>())!.Title);
        using HttpResponseMessage creado = await cliente.PostAsJsonAsync("/api/envios", DatosEnviosPruebas.Solicitud());
        Assert.Equal(HttpStatusCode.Created, creado.StatusCode);
        fabrica.Ciudades.Ciudades.Clear();
        using HttpResponseMessage conflicto = await cliente.GetAsync("/api/envios/1000001/documentos");
        Assert.Equal(HttpStatusCode.Conflict, conflicto.StatusCode);
        Assert.Equal("Documentos no disponibles", (await conflicto.Content.ReadFromJsonAsync<ProblemDetails>())!.Title);
    }

    private static async Task<HttpClient> CrearCliente(FabricaApi fabrica)
    {
        HttpClient cliente = fabrica.CreateClient(new() { BaseAddress = new Uri("https://localhost") });
        using HttpResponseMessage respuesta = await cliente.PostAsJsonAsync("/api/autenticacion/iniciar-sesion",
            new SolicitudAutenticacionDto(DatosAutenticacionPruebas.NombreUsuario, DatosAutenticacionPruebas.Contrasena));
        RespuestaAutenticacionDto autenticacion = (await respuesta.Content.ReadFromJsonAsync<RespuestaAutenticacionDto>())!;
        cliente.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", autenticacion.TokenAcceso);
        return cliente;
    }
}
