using System.Security.Cryptography;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using MS.InterLogistico.backend.Dominio.Interfaces.Puertos;
using MS.InterLogistico.backend.Infraestructura.Persistencia.CargaInicial;
using MS.InterLogistico.backend.Infraestructura.Seguridad;
using MS.InterLogistico.backend.Presentacion.Ayudantes;
using MS.InterLogistico.backend.Presentacion.Configuracion;
using Tests.Ayudantes;

namespace Tests.Presentacion;

public sealed class ConfiguracionSeguridadPruebas
{
    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("no-base64")]
    [InlineData("Y29ydGE=")]
    public void Configuracion_RechazaClavesAusentesOInvalidas(string clave)
    {
        Assert.False(ConfiguracionSeguridadAyudante.EsClaveFirmaValida(new OpcionesJwt { ClaveFirma = clave }));
    }

    [Fact]
    public void Configuracion_RechazaClaveExcesivaYAceptaLaGenerada()
    {
        Assert.False(ConfiguracionSeguridadAyudante.EsClaveFirmaValida(new OpcionesJwt { ClaveFirma = new string('a', 513) }));
        Assert.True(ConfiguracionSeguridadAyudante.EsClaveFirmaValida(new OpcionesJwt { ClaveFirma = DatosAutenticacionPruebas.ClaveFirma }));
        Assert.True(ConfiguracionSeguridadAyudante.EsClaveFirmaValida(new OpcionesJwt
        {
            ClaveFirma = Convert.ToBase64String(RandomNumberGenerator.GetBytes(32))
        }));
    }

    [Theory]
    [InlineData(false, "", "", true)]
    [InlineData(true, "operador.prueba", "PruebaLogistica!2026", true)]
    [InlineData(true, "", "PruebaLogistica!2026", false)]
    [InlineData(true, "nombre con espacios", "PruebaLogistica!2026", false)]
    [InlineData(true, "operador.prueba", "corta", false)]
    [InlineData(true, "operador.prueba", null, false)]
    public void Configuracion_ValidaLaCargaInicialSoloCuandoEstaHabilitada(
        bool habilitada, string nombreUsuario, string? contrasena, bool esperada)
    {
        Assert.Equal(esperada, ConfiguracionSeguridadAyudante.EsCargaInicialValida(new OpcionesCargaInicial
        {
            Habilitada = habilitada,
            NombreUsuario = nombreUsuario,
            Contrasena = contrasena!
        }));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("no-base64")]
    [InlineData("Y29ydGE=")]
    public async Task Arranque_RechazaConfiguracionJwtAusenteOInvalida(string? clave)
    {
        InicializadorPruebas inicializador = new();
        using IHost hospedador = CrearHospedador(clave, inicializador);
        IHostApplicationLifetime cicloVida = hospedador.Services.GetRequiredService<IHostApplicationLifetime>();

        OptionsValidationException error = await Assert.ThrowsAsync<OptionsValidationException>(() => hospedador.StartAsync());

        Assert.Equal(typeof(OpcionesJwt), error.OptionsType);
        Assert.Contains(error.Failures, (string mensaje) => mensaje.Contains("ClaveFirma", StringComparison.Ordinal));
        Assert.False(cicloVida.ApplicationStarted.IsCancellationRequested);
        Assert.Equal(0, inicializador.Invocaciones);
    }

    [Fact]
    public async Task Arranque_ConClaveJwtValidaIniciaElHostYLaBaseDatos()
    {
        InicializadorPruebas inicializador = new();
        using IHost hospedador = CrearHospedador(DatosAutenticacionPruebas.ClaveFirma, inicializador);
        IHostApplicationLifetime cicloVida = hospedador.Services.GetRequiredService<IHostApplicationLifetime>();

        await hospedador.StartAsync();

        Assert.True(cicloVida.ApplicationStarted.IsCancellationRequested);
        Assert.Equal(1, inicializador.Invocaciones);

        await hospedador.StopAsync();

        Assert.True(cicloVida.ApplicationStopped.IsCancellationRequested);
    }

    [Fact]
    public async Task Inicializacion_InvocaElPuertoSoloCuandoCorrespondeYRespetaLaCancelacion()
    {
        ServiceCollection servicios = new();
        InicializadorPruebas inicializador = new();
        servicios.AddSingleton<IInicializadorBaseDatos>(inicializador);
        await using ServiceProvider proveedor = servicios.BuildServiceProvider();
        InicializacionBaseDatosServicio servicio = new(proveedor.GetRequiredService<IServiceScopeFactory>(),
            Options.Create(new OpcionesInicializacionBaseDatos { AplicarMigracionesAlIniciar = true }));
        await servicio.StartAsync(CancellationToken.None);
        await servicio.StopAsync(CancellationToken.None);
        Assert.Equal(1, inicializador.Invocaciones);
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => servicio.StartAsync(new CancellationToken(true)));
    }

    [Fact]
    public async Task ValidacionToken_RechazaUnPrincipalAusente()
    {
        using FabricaApi fabrica = new();
        JwtBearerOptions opciones = fabrica.Services.GetRequiredService<IOptionsMonitor<JwtBearerOptions>>()
            .Get(JwtBearerDefaults.AuthenticationScheme);
        AuthenticationScheme esquema = new("Bearer", null, typeof(JwtBearerHandler));
        TokenValidatedContext contexto = new(new DefaultHttpContext(), esquema, opciones);
        await opciones.Events.TokenValidated(contexto);
        Assert.NotNull(contexto.Result?.Failure);
    }

    [Fact]
    public void Configuracion_RechazaContrasenasYLargosDeUsuarioExcesivos()
    {
        Assert.False(ConfiguracionSeguridadAyudante.EsCargaInicialValida(new OpcionesCargaInicial
        {
            Habilitada = true,
            NombreUsuario = "operador.prueba",
            Contrasena = new string('x', 129)
        }));
        Assert.False(ConfiguracionSeguridadAyudante.EsCargaInicialValida(new OpcionesCargaInicial
        {
            Habilitada = true,
            NombreUsuario = new string('x', 101),
            Contrasena = DatosAutenticacionPruebas.Contrasena
        }));
    }

    private static IHost CrearHospedador(string? clave, InicializadorPruebas inicializador)
    {
        // Controlar StartAsync y Dispose evita la carrera del host diferido de WebApplicationFactory
        // cuando Program.Run libera el contenedor despues de un error de ValidateOnStart.
        HostApplicationBuilder constructor = Host.CreateApplicationBuilder(new HostApplicationBuilderSettings
        {
            DisableDefaults = true
        });
        constructor.Configuration.AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["Jwt:ClaveFirma"] = clave,
            ["Jwt:Emisor"] = "MS.InterLogistico.backend.Pruebas",
            ["Jwt:Audiencia"] = "MS.InterLogistico.backend.ClientePruebas",
            ["CargaInicial:Habilitada"] = "false",
            ["InicializacionBaseDatos:AplicarMigracionesAlIniciar"] = "true"
        });
        constructor.Services.AddSingleton<IInicializadorBaseDatos>(inicializador);
        SeguridadConfiguracion.Configurar(constructor.Services, constructor.Configuration);
        return constructor.Build();
    }

    private sealed class InicializadorPruebas : IInicializadorBaseDatos
    {
        public int Invocaciones { get; private set; }
        public Task InicializarAsync(CancellationToken cancelacion)
        {
            cancelacion.ThrowIfCancellationRequested();
            Invocaciones++;
            return Task.CompletedTask;
        }
    }
}
