using MS.InterLogistico.backend.Dominio.Dtos;

namespace MS.InterLogistico.backend.Dominio.Interfaces.CasosDeUso;

public interface IConsultarDocumentosEnvio
{
    Task<DocumentosEnvioDto> EjecutarAsync(long numeroGuia, CancellationToken cancelacion);
}
