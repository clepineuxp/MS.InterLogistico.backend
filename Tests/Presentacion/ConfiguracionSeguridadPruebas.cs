using System.Security.Cryptography;
using Microsoft.Extensions.DependencyInjection;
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

    [Fact]
    public void Arranque_RechazaConfiguracionJwtSinClave()
    {
        using FabricaApi fabrica = new();
        fabrica.Configuracion["Jwt:ClaveFirma"] = string.Empty;
        Assert.Throws<OptionsValidationException>(() => fabrica.CreateClient());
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
