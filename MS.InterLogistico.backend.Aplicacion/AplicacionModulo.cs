using MS.InterLogistico.backend.Aplicacion.CasosDeUso;
using MS.InterLogistico.backend.Dominio.Interfaces.CasosDeUso;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using MS.InterLogistico.backend.Aplicacion.Servicios;
using MS.InterLogistico.backend.Dominio.Interfaces.Servicios;

namespace MS.InterLogistico.backend.Aplicacion;

public static class AplicacionModulo
{
    public static IServiceCollection Configurar(IServiceCollection servicios)
    {
        servicios.TryAddSingleton(TimeProvider.System);
        servicios.AddScoped<IConsultarEstadoSistema, ConsultarEstadoSistema>();
        servicios.AddScoped<IAutenticarUsuario, AutenticarUsuario>();
        servicios.AddScoped<IRegistrarEnvio, RegistrarEnvio>();
        servicios.AddScoped<IConsultarDocumentosEnvio, ConsultarDocumentosEnvio>();
        servicios.AddScoped<IConsultarReporteVentas, ConsultarReporteVentas>();
        servicios.AddScoped<IConsultarCiudades, ConsultarCiudades>();
        servicios.AddScoped<ICotizarPaquete, CotizarPaquete>();
        servicios.AddScoped<IConsultarParametrosCotizacion, ConsultarParametrosCotizacion>();
        servicios.AddSingleton<INormalizadorNombreUsuario, NormalizadorNombreUsuario>();
        return servicios;
    }
}
