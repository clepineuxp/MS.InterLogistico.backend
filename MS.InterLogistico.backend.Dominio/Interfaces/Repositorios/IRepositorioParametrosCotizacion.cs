using MS.InterLogistico.backend.Dominio.Entidades;

namespace MS.InterLogistico.backend.Dominio.Interfaces.Repositorios;

public interface IRepositorioParametrosCotizacion
{
    Task<ParametrosCotizacion?> ObtenerAsync(CancellationToken cancelacion);
}
