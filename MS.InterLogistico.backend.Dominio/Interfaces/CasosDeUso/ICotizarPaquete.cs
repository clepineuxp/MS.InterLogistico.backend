using MS.InterLogistico.backend.Dominio.Dtos;

namespace MS.InterLogistico.backend.Dominio.Interfaces.CasosDeUso;

public interface ICotizarPaquete
{
    Task<ResultadoCotizacionDto> EjecutarAsync(SolicitudCotizacionDto solicitud, CancellationToken cancelacion);
}
