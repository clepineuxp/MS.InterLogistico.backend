using MS.InterLogistico.backend.Dominio.Dtos;

namespace MS.InterLogistico.backend.Dominio.Interfaces.CasosDeUso;

public interface IAutenticarUsuario
{
    Task<RespuestaAutenticacionDto> EjecutarAsync(SolicitudAutenticacionDto solicitud, CancellationToken cancelacion);
}
