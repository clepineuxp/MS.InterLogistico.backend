using MS.InterLogistico.backend.Dominio.Dtos;

namespace MS.InterLogistico.backend.Dominio.Interfaces.CasosDeUso;

public interface IRegistrarEnvio
{
    Task<EnvioRegistradoDto> EjecutarAsync(SolicitudEnvioDto solicitud, Guid operador, CancellationToken cancelacion);
}
