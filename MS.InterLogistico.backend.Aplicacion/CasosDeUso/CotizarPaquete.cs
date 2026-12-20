using MS.InterLogistico.backend.Aplicacion.Ayudantes;
using MS.InterLogistico.backend.Aplicacion.Excepciones;
using MS.InterLogistico.backend.Dominio.Dtos;
using MS.InterLogistico.backend.Dominio.Entidades;
using MS.InterLogistico.backend.Dominio.Interfaces.CasosDeUso;
using MS.InterLogistico.backend.Dominio.Interfaces.Repositorios;

namespace MS.InterLogistico.backend.Aplicacion.CasosDeUso;

public sealed class CotizarPaquete(IRepositorioParametrosCotizacion repositorio) : ICotizarPaquete
{
    public async Task<ResultadoCotizacionDto> EjecutarAsync(SolicitudCotizacionDto solicitud, CancellationToken cancelacion)
    {
        ParametrosCotizacion parametros = await ParametrosCotizacionAyudante.ObtenerAsync(repositorio, cancelacion);
        string? errorPaquete = PaqueteAyudante.ObtenerError(solicitud, parametros);
        if (errorPaquete is not null)
        {
            throw new CotizacionInvalidaExcepcion(errorPaquete);
        }
        return LiquidacionPaqueteAyudante.Calcular(solicitud, parametros);
    }
}
