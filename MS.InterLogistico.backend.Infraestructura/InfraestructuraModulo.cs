using MS.InterLogistico.backend.Infraestructura.Persistencia;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using MS.InterLogistico.backend.Dominio.Interfaces.Puertos;
using MS.InterLogistico.backend.Dominio.Interfaces.Repositorios;
using MS.InterLogistico.backend.Infraestructura.Persistencia.CargaInicial;
using MS.InterLogistico.backend.Infraestructura.Repositorios;
using MS.InterLogistico.backend.Infraestructura.Seguridad;

namespace MS.InterLogistico.backend.Infraestructura;

public static class InfraestructuraModulo
{
    public static IServiceCollection Configurar(IServiceCollection servicios, string? cadenaConexion)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(cadenaConexion);
        servicios.AddSingleton<IProtectorContrasenas, ProtectorContrasenas>();
        servicios.AddSingleton<IEmisorTokenAcceso, EmisorTokenJwt>();
        servicios.AddScoped<IRepositorioUsuarios, RepositorioUsuarios>();
        servicios.AddScoped<IRepositorioCiudades, RepositorioCiudades>();
        servicios.AddScoped<IRepositorioEnvios, RepositorioEnvios>();
        servicios.AddScoped<IRepositorioReporteVentas, RepositorioReporteVentas>();
        servicios.AddScoped<CargaInicialCiudades>();
        servicios.AddScoped<IRepositorioParametrosCotizacion, RepositorioParametrosCotizacion>();
        servicios.AddScoped<IInicializadorBaseDatos, InicializadorBaseDatos>();
        servicios.AddScoped<CargaInicialUsuarios>();
        servicios.AddScoped<CargaInicialParametrosCotizacion>();
        servicios.AddScoped<CargaInicialSistema>();
        servicios.AddDbContext<ContextoBaseDatos>((IServiceProvider proveedor, DbContextOptionsBuilder opciones) =>
            opciones.UseSqlServer(cadenaConexion)
                .UseSeeding((DbContext contexto, bool esquemaModificado) =>
                    proveedor.GetRequiredService<CargaInicialSistema>().Ejecutar((ContextoBaseDatos)contexto))
                .UseAsyncSeeding((DbContext contexto, bool esquemaModificado, CancellationToken cancelacion) =>
                    proveedor.GetRequiredService<CargaInicialSistema>().EjecutarAsync((ContextoBaseDatos)contexto, cancelacion)));
        return servicios;
    }
}
