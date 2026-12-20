using Microsoft.EntityFrameworkCore;
using MS.InterLogistico.backend.Dominio.Entidades;
using MS.InterLogistico.backend.Dominio.Interfaces.Repositorios;
using MS.InterLogistico.backend.Infraestructura.Persistencia;

namespace MS.InterLogistico.backend.Infraestructura.Repositorios;

public sealed class RepositorioParametrosCotizacion(ContextoBaseDatos contexto) : IRepositorioParametrosCotizacion
{
    public Task<ParametrosCotizacion?> ObtenerAsync(CancellationToken cancelacion)
    {
        return contexto.ParametrosCotizacion.AsNoTracking().Include((ParametrosCotizacion parametros) => parametros.Rangos)
            .SingleOrDefaultAsync((ParametrosCotizacion parametros) => parametros.Identificador == 1, cancelacion);
    }
}
