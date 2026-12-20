using MS.InterLogistico.backend.Infraestructura.Persistencia;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace MS.InterLogistico.backend.Infraestructura;

public static class InfraestructuraModulo
{
    public static IServiceCollection Configurar(IServiceCollection servicios, string? cadenaConexion)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(cadenaConexion);
        servicios.AddDbContext<ContextoBaseDatos>((DbContextOptionsBuilder opciones) => opciones.UseSqlServer(cadenaConexion));
        return servicios;
    }
}
