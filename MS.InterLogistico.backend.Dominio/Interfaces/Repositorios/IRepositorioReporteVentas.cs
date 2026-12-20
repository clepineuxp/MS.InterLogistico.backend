using MS.InterLogistico.backend.Dominio.Dtos;

namespace MS.InterLogistico.backend.Dominio.Interfaces.Repositorios;

public interface IRepositorioReporteVentas
{
    Task<ReporteVentasDto> ConsultarAsync(int pagina, int tamanoPagina, CancellationToken cancelacion);
}
