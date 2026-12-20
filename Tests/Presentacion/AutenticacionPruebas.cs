using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Security.Claims;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using MS.InterLogistico.backend.Dominio.Dtos;
using Tests.Ayudantes;

namespace Tests.Presentacion;

public sealed class AutenticacionPruebas
{
    [Fact]
    public async Task IniciarSesion_EmiteTokenYPermiteConsultarLaSesion()
    {
        using FabricaApi fabrica = new();
        using HttpClient cliente = CrearCliente(fabrica);
        using HttpResponseMessage respuesta = await cliente.PostAsJsonAsync("/api/autenticacion/iniciar-sesion",
            new SolicitudAutenticacionDto("OPERADOR.PRUEBA", DatosAutenticacionPruebas.Contrasena));
        Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
        Assert.True(respuesta.Headers.CacheControl?.NoStore);
        RespuestaAutenticacionDto? autenticacion = await respuesta.Content.ReadFromJsonAsync<RespuestaAutenticacionDto>();
        Assert.NotNull(autenticacion);
        Assert.Equal("Bearer", autenticacion.TipoToken);
        Assert.Equal("Operador", autenticacion.Usuario.Rol);
        Assert.Equal(DatosAutenticacionPruebas.NombreUsuario, autenticacion.Usuario.NombreUsuario);
        cliente.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", autenticacion.TokenAcceso);
        using HttpResponseMessage sesion = await cliente.GetAsync("/api/autenticacion/sesion");
        Assert.Equal(HttpStatusCode.OK, sesion.StatusCode);
        Assert.True(sesion.Headers.CacheControl?.NoStore);
        Assert.Equal(autenticacion.Usuario, await sesion.Content.ReadFromJsonAsync<UsuarioAutenticadoDto>());
        Assert.Equal(HttpStatusCode.OK, (await cliente.GetAsync("/api/pruebas/protegido")).StatusCode);
    }

    [Theory]
    [InlineData("inexistente", "incorrecta", true)]
    [InlineData("operador.prueba", "incorrecta", true)]
    [InlineData("operador.prueba", "PruebaLogistica!2026", false)]
    public async Task IniciarSesion_RechazaCredencialesConUnMensajeGenerico(string nombre, string contrasena, bool activo)
    {
        using FabricaApi fabrica = new();
        fabrica.Repositorio.Usuario!.Activo = activo;
        using HttpClient cliente = CrearCliente(fabrica);
        using HttpResponseMessage respuesta = await cliente.PostAsJsonAsync("/api/autenticacion/iniciar-sesion",
            new SolicitudAutenticacionDto(nombre, contrasena));
        Assert.Equal(HttpStatusCode.Unauthorized, respuesta.StatusCode);
        Assert.Equal("application/problem+json", respuesta.Content.Headers.ContentType?.MediaType);
        ProblemDetails? problema = await respuesta.Content.ReadFromJsonAsync<ProblemDetails>();
        Assert.NotNull(problema);
        Assert.Equal("El usuario o la contrasena no son validos.", problema.Detail);
        Assert.Equal(401, problema.Status);
    }

    [Theory]
    [InlineData("", "contrasena")]
    [InlineData("operador.prueba", "")]
    [InlineData("nombre invalido", "contrasena")]
    [InlineData(null, null)]
    public async Task IniciarSesion_ValidaEntradasAntesDelCasoDeUso(string? nombre, string? contrasena)
    {
        using FabricaApi fabrica = new();
        using HttpClient cliente = CrearCliente(fabrica);
        using HttpResponseMessage respuesta = await cliente.PostAsJsonAsync("/api/autenticacion/iniciar-sesion",
            new SolicitudAutenticacionDto(nombre!, contrasena!));
        Assert.Equal(HttpStatusCode.BadRequest, respuesta.StatusCode);
        Assert.Null(fabrica.Repositorio.NombreConsultado);
        ValidationProblemDetails? problema = await respuesta.Content.ReadFromJsonAsync<ValidationProblemDetails>();
        Assert.NotNull(problema);
        Assert.NotEmpty(problema.Errors);
    }

    [Theory]
    [InlineData("/api/autenticacion/sesion")]
    [InlineData("/api/pruebas/protegido")]
    public async Task EndpointsPrivados_ExigenTokenInclusoSinAtributoAuthorize(string ruta)
    {
        using FabricaApi fabrica = new();
        using HttpClient cliente = CrearCliente(fabrica);
        using HttpResponseMessage respuesta = await cliente.GetAsync(ruta);
        Assert.Equal(HttpStatusCode.Unauthorized, respuesta.StatusCode);
        Assert.Equal("Bearer", Assert.Single(respuesta.Headers.WwwAuthenticate).Scheme);
        Assert.Equal("application/problem+json", respuesta.Content.Headers.ContentType?.MediaType);
    }

    [Theory]
    [InlineData("expirado")]
    [InlineData("otro-emisor")]
    [InlineData("otra-audiencia")]
    [InlineData("otra-clave")]
    [InlineData("sin-identificador")]
    [InlineData("sin-nombre")]
    [InlineData("sin-rol")]
    [InlineData("texto-invalido")]
    public async Task Sesion_SoloAceptaTokensConConfiguracionYDatosValidos(string escenario)
    {
        using FabricaApi fabrica = new();
        using HttpClient cliente = CrearCliente(fabrica);
        string token = escenario == "texto-invalido" ? "token-invalido" : CrearToken(escenario);
        cliente.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        using HttpResponseMessage respuesta = await cliente.GetAsync("/api/autenticacion/sesion");
        Assert.Equal(HttpStatusCode.Unauthorized, respuesta.StatusCode);
    }

    [Fact]
    public async Task Autorizacion_DevuelveProblemDetails403SinElRolRequerido()
    {
        using FabricaApi fabrica = new();
        using HttpClient cliente = CrearCliente(fabrica);
        cliente.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", CrearToken("valido"));
        using HttpResponseMessage respuesta = await cliente.GetAsync("/api/pruebas/supervisor");
        Assert.Equal(HttpStatusCode.Forbidden, respuesta.StatusCode);
        ProblemDetails? problema = await respuesta.Content.ReadFromJsonAsync<ProblemDetails>();
        Assert.Equal("Acceso denegado", problema?.Title);
    }

    [Fact]
    public async Task IniciarSesion_LimitaDiezIntentosPorMinuto()
    {
        using FabricaApi fabrica = new();
        using HttpClient cliente = CrearCliente(fabrica);
        for (int intento = 0; intento < 10; intento++)
        {
            using HttpResponseMessage respuesta = await cliente.PostAsJsonAsync("/api/autenticacion/iniciar-sesion",
                new SolicitudAutenticacionDto("inexistente", "incorrecta"));
            Assert.Equal(HttpStatusCode.Unauthorized, respuesta.StatusCode);
        }
        using HttpResponseMessage rechazada = await cliente.PostAsJsonAsync("/api/autenticacion/iniciar-sesion",
            new SolicitudAutenticacionDto("inexistente", "incorrecta"));
        Assert.Equal(HttpStatusCode.TooManyRequests, rechazada.StatusCode);
        Assert.Equal("Demasiados intentos", (await rechazada.Content.ReadFromJsonAsync<ProblemDetails>())?.Title);
    }

    [Fact]
    public async Task ErrorInesperado_NoExponeDetallesInternos()
    {
        using FabricaApi fabrica = new();
        using HttpClient cliente = CrearCliente(fabrica);
        using HttpResponseMessage respuesta = await cliente.GetAsync("/api/pruebas/error");
        Assert.Equal(HttpStatusCode.InternalServerError, respuesta.StatusCode);
        ProblemDetails? problema = await respuesta.Content.ReadFromJsonAsync<ProblemDetails>();
        Assert.Equal("No fue posible completar la solicitud.", problema?.Detail);
        Assert.DoesNotContain("Detalle interno", await respuesta.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task Swagger_DocumentaBearerYPermiteLoginAnonimo()
    {
        using FabricaApi fabrica = new();
        using HttpClient cliente = CrearCliente(fabrica);
        using HttpResponseMessage respuesta = await cliente.GetAsync("/swagger/v1/swagger.json");
        Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
        using JsonDocument documento = JsonDocument.Parse(await respuesta.Content.ReadAsStringAsync());
        Assert.Equal("bearer", documento.RootElement.GetProperty("components").GetProperty("securitySchemes")
            .GetProperty("Bearer").GetProperty("scheme").GetString());
        Assert.Equal(0, documento.RootElement.GetProperty("paths").GetProperty("/api/autenticacion/iniciar-sesion")
            .GetProperty("post").GetProperty("security").GetArrayLength());
        using HttpResponseMessage interfaz = await cliente.GetAsync("/swagger/index.html");
        Assert.Equal(HttpStatusCode.OK, interfaz.StatusCode);
    }

    [Fact]
    public async Task Swagger_DocumentaEjemplosDeErrorEnOperaciones()
    {
        using FabricaApi fabrica = new();
        using HttpClient cliente = CrearCliente(fabrica);
        using HttpResponseMessage respuesta = await cliente.GetAsync("/swagger/v1/swagger.json");
        Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
        using JsonDocument documento = JsonDocument.Parse(await respuesta.Content.ReadAsStringAsync());
        JsonElement rutas = documento.RootElement.GetProperty("paths");
        ValidarEjemplo(rutas, "/api/autenticacion/iniciar-sesion", "post", "400", "errors", 400);
        ValidarEjemplo(rutas, "/api/autenticacion/iniciar-sesion", "post", "401", "detail", 401);
        ValidarEjemplo(rutas, "/api/autenticacion/iniciar-sesion", "post", "429", "detail", 429);
        ValidarEjemplo(rutas, "/api/autenticacion/iniciar-sesion", "post", "500", "detail", 500);
        ValidarEjemplo(rutas, "/api/autenticacion/sesion", "get", "401", "detail", 401);
        ValidarEjemplo(rutas, "/api/autenticacion/sesion", "get", "500", "detail", 500);
        ValidarEjemplo(rutas, "/api/cotizaciones/parametros", "get", "503", "detail", 503);
        ValidarEjemplo(rutas, "/api/cotizaciones/parametros", "get", "500", "detail", 500);
        ValidarEjemplo(rutas, "/api/cotizaciones", "post", "400", "errors", 400);
        ValidarEjemplo(rutas, "/api/cotizaciones", "post", "422", "detail", 422);
        ValidarEjemplo(rutas, "/api/cotizaciones", "post", "503", "detail", 503);
        ValidarEjemplo(rutas, "/api/cotizaciones", "post", "500", "detail", 500);
        ValidarEjemplo(rutas, "/api/envios", "post", "400", "errors", 400);
        ValidarEjemplo(rutas, "/api/envios", "post", "401", "detail", 401);
        ValidarEjemplo(rutas, "/api/envios", "post", "422", "detail", 422);
        ValidarEjemplo(rutas, "/api/envios", "post", "503", "detail", 503);
        ValidarEjemplo(rutas, "/api/envios", "post", "500", "detail", 500);
        ValidarEjemplo(rutas, "/api/envios/{numeroGuia}/documentos", "get", "401", "detail", 401);
        ValidarEjemplo(rutas, "/api/envios/{numeroGuia}/documentos", "get", "404", "detail", 404);
        ValidarEjemplo(rutas, "/api/envios/{numeroGuia}/documentos", "get", "409", "detail", 409);
        ValidarEjemplo(rutas, "/api/envios/{numeroGuia}/documentos", "get", "500", "detail", 500);
        ValidarEjemplo(rutas, "/api/reportes/ventas", "get", "400", "detail", 400);
        ValidarEjemplo(rutas, "/api/reportes/ventas", "get", "401", "detail", 401);
        ValidarEjemplo(rutas, "/api/reportes/ventas", "get", "500", "detail", 500);
        ValidarEjemplo(rutas, "/api/estado", "get", "500", "detail", 500);
        ValidarEjemplo(rutas, "/api/ciudades", "get", "401", "detail", 401);
        ValidarEjemplo(rutas, "/api/ciudades", "get", "500", "detail", 500);
    }

    private static void ValidarEjemplo(JsonElement rutas, string ruta, string metodo, string codigo,
        string propiedadEsperada, int estadoEsperado)
    {
        JsonElement ejemplo = rutas.GetProperty(ruta).GetProperty(metodo)
            .GetProperty("responses").GetProperty(codigo)
            .GetProperty("content").GetProperty("application/json")
            .GetProperty("example");
        Assert.Equal(estadoEsperado, ejemplo.GetProperty("status").GetInt32());
        Assert.True(ejemplo.TryGetProperty(propiedadEsperada, out JsonElement _));
        Assert.True(ejemplo.TryGetProperty("traceId", out JsonElement _));
    }

    [Fact]
    public async Task Produccion_MantieneEstadoPublicoYNoPublicaSwagger()
    {
        using FabricaApi fabrica = new() { Entorno = "Production" };
        using HttpClient cliente = CrearCliente(fabrica);
        Assert.Equal(HttpStatusCode.OK, (await cliente.GetAsync("/api/estado")).StatusCode);
        cliente.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", CrearToken("valido"));
        Assert.Equal(HttpStatusCode.NotFound, (await cliente.GetAsync("/swagger/v1/swagger.json")).StatusCode);
    }

    [Theory]
    [InlineData("/api/autenticacion/sesion", HttpStatusCode.Unauthorized)]
    [InlineData("/api/pruebas/supervisor", HttpStatusCode.Forbidden)]
    [InlineData("/api/pruebas/error", HttpStatusCode.InternalServerError)]
    public async Task Errores_ConservanElContratoInclusoConAcceptNoJson(string ruta, HttpStatusCode codigo)
    {
        using FabricaApi fabrica = new();
        using HttpClient cliente = CrearCliente(fabrica);
        cliente.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("text/plain"));
        if (codigo == HttpStatusCode.Forbidden)
        {
            cliente.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", CrearToken("valido"));
        }
        using HttpResponseMessage respuesta = await cliente.GetAsync(ruta);
        Assert.Equal(codigo, respuesta.StatusCode);
        Assert.Equal("application/problem+json", respuesta.Content.Headers.ContentType?.MediaType);
        Assert.Equal((int)codigo, (await respuesta.Content.ReadFromJsonAsync<ProblemDetails>())?.Status);
    }

    private static HttpClient CrearCliente(FabricaApi fabrica) => fabrica.CreateClient(new()
    {
        BaseAddress = new Uri("https://localhost")
    });

    private static string CrearToken(string escenario)
    {
        List<Claim> afirmaciones = [];
        if (escenario != "sin-identificador") { afirmaciones.Add(new Claim("sub", Guid.NewGuid().ToString())); }
        if (escenario != "sin-nombre") { afirmaciones.Add(new Claim("unique_name", "operador.prueba")); }
        if (escenario != "sin-rol") { afirmaciones.Add(new Claim("role", "Operador")); }
        string clave = escenario == "otra-clave" ? Convert.ToBase64String(System.Security.Cryptography.RandomNumberGenerator.GetBytes(64))
            : DatosAutenticacionPruebas.ClaveFirma;
        JwtSecurityToken token = new(
            escenario == "otro-emisor" ? "emisor-distinto" : "MS.InterLogistico.backend.Pruebas",
            escenario == "otra-audiencia" ? "audiencia-distinta" : "MS.InterLogistico.backend.ClientePruebas",
            afirmaciones, DateTime.UtcNow.AddMinutes(-10),
            escenario == "expirado" ? DateTime.UtcNow.AddMinutes(-1) : DateTime.UtcNow.AddMinutes(15),
            new SigningCredentials(new SymmetricSecurityKey(Convert.FromBase64String(clave)), SecurityAlgorithms.HmacSha256));
        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
