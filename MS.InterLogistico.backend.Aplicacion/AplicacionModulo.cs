using MS.InterLogistico.backend.Aplicacion.CasosDeUso;
using MS.InterLogistico.backend.Dominio.Interfaces.CasosDeUso;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace MS.InterLogistico.backend.Aplicacion;

public static class AplicacionModulo
{
    public static IServiceCollection Configurar(IServiceCollection servicios)
    {
        servicios.TryAddSingleton(TimeProvider.System);
        servicios.AddScoped<IConsultarEstadoSistema, ConsultarEstadoSistema>();
        return servicios;
    }
}
