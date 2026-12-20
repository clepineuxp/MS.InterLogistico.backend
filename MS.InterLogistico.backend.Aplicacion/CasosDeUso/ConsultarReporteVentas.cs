using MS.InterLogistico.backend.Aplicacion.Excepciones;
using MS.InterLogistico.backend.Dominio.Dtos;
using MS.InterLogistico.backend.Dominio.Interfaces.CasosDeUso;
using MS.InterLogistico.backend.Dominio.Interfaces.Repositorios;

namespace MS.InterLogistico.backend.Aplicacion.CasosDeUso;

public sealed class ConsultarReporteVentas(IRepositorioReporteVentas repositorio) : IConsultarReporteVentas
{
    public Task<ReporteVentasDto> EjecutarAsync(int pagina, int tamanoPagina, CancellationToken cancelacion)
    {
        if (pagina < 1 || tamanoPagina is < 1 or > 100 || pagina - 1 > int.MaxValue / tamanoPagina)
        {
            throw new ConsultaReporteInvalidaExcepcion();
        }
        return repositorio.ConsultarAsync(pagina, tamanoPagina, cancelacion);
    }
}
