using MS.InterLogistico.backend.Dominio.Dtos;

namespace MS.InterLogistico.backend.Dominio.Interfaces.CasosDeUso;

public interface IConsultarReporteVentas
{
    Task<ReporteVentasDto> EjecutarAsync(int pagina, int tamanoPagina, CancellationToken cancelacion);
}
