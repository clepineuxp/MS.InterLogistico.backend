using MS.InterLogistico.backend.Dominio.Dtos;

namespace MS.InterLogistico.backend.Dominio.Interfaces.CasosDeUso;

public interface IConsultarParametrosCotizacion
{
    Task<ParametrosCotizacionDto> EjecutarAsync(CancellationToken cancelacion);
}
