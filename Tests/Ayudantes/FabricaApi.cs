using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using MS.InterLogistico.backend.Dominio.Interfaces.Repositorios;
using Tests.Presentacion;

namespace Tests.Ayudantes;

public sealed class FabricaApi : WebApplicationFactory<Program>
{
    public string Entorno { get; set; } = "Development";
    public RepositorioUsuariosPruebas Repositorio { get; } = new() { Usuario = DatosAutenticacionPruebas.CrearUsuario() };
    public RepositorioParametrosPruebas Parametros { get; } = new();
    public RepositorioCiudadesPruebas Ciudades { get; } = new();
    public RepositorioEnviosPruebas Envios { get; } = new();
    public Dictionary<string, string?> Configuracion { get; } = new()
    {
        ["Jwt:ClaveFirma"] = DatosAutenticacionPruebas.ClaveFirma,
        ["Jwt:Emisor"] = "MS.InterLogistico.backend.Pruebas",
        ["Jwt:Audiencia"] = "MS.InterLogistico.backend.ClientePruebas",
        ["CargaInicial:Habilitada"] = "false",
        ["InicializacionBaseDatos:AplicarMigracionesAlIniciar"] = "false"
    };

    protected override void ConfigureWebHost(IWebHostBuilder constructor)
    {
        constructor.UseEnvironment(Entorno);
        constructor.ConfigureAppConfiguration((IConfigurationBuilder configuracion) =>
            configuracion.AddInMemoryCollection(Configuracion));
        constructor.ConfigureServices((IServiceCollection servicios) =>
        {
            servicios.RemoveAll<IRepositorioUsuarios>();
            servicios.AddSingleton<IRepositorioUsuarios>(Repositorio);
            servicios.RemoveAll<IRepositorioParametrosCotizacion>();
            servicios.AddSingleton<IRepositorioParametrosCotizacion>(Parametros);
            servicios.RemoveAll<IRepositorioCiudades>();
            servicios.AddSingleton<IRepositorioCiudades>(Ciudades);
            servicios.RemoveAll<IRepositorioEnvios>();
            servicios.AddSingleton<IRepositorioEnvios>(Envios);
            servicios.RemoveAll<IRepositorioReporteVentas>();
            servicios.AddSingleton<IRepositorioReporteVentas>(new RepositorioReporteVentasPruebas(Envios, Ciudades));
            servicios.AddControllers().AddApplicationPart(typeof(SeguridadPruebasControlador).Assembly);
        });
    }
}
