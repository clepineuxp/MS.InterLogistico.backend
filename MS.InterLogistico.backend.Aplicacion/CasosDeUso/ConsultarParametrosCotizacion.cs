using MS.InterLogistico.backend.Aplicacion.Ayudantes;
using MS.InterLogistico.backend.Dominio.Dtos;
using MS.InterLogistico.backend.Dominio.Entidades;
using MS.InterLogistico.backend.Dominio.Interfaces.CasosDeUso;
using MS.InterLogistico.backend.Dominio.Interfaces.Repositorios;

namespace MS.InterLogistico.backend.Aplicacion.CasosDeUso;

public sealed class ConsultarParametrosCotizacion(IRepositorioParametrosCotizacion repositorio) : IConsultarParametrosCotizacion
{
    public async Task<ParametrosCotizacionDto> EjecutarAsync(CancellationToken cancelacion)
    {
        ParametrosCotizacion parametros = await ParametrosCotizacionAyudante.ObtenerAsync(repositorio, cancelacion);
        return new ParametrosCotizacionDto(parametros.TarifaBase, parametros.PesoBase,
            parametros.ValorKilogramoAdicional, parametros.ValorDeclaradoMaximo, parametros.VolumenMaximo,
            parametros.TasaIva, parametros.Rangos.OrderBy((RangoValorDeclarado rango) => rango.DesdeExclusivo)
                .Select((RangoValorDeclarado rango) => new RangoValorDeclaradoDto(rango.DesdeExclusivo, rango.HastaIncluido, rango.Porcentaje)).ToArray(), parametros.FactorVolumetrico);
    }
}
