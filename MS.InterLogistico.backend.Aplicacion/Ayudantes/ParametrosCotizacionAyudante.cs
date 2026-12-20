using MS.InterLogistico.backend.Aplicacion.Excepciones;
using MS.InterLogistico.backend.Dominio.Entidades;
using MS.InterLogistico.backend.Dominio.Interfaces.Repositorios;

namespace MS.InterLogistico.backend.Aplicacion.Ayudantes;

public static class ParametrosCotizacionAyudante
{
    public static async Task<ParametrosCotizacion> ObtenerAsync(IRepositorioParametrosCotizacion repositorio,
        CancellationToken cancelacion)
    {
        ParametrosCotizacion? parametros = await repositorio.ObtenerAsync(cancelacion);
        if (parametros is null || parametros.TarifaBase <= 0 || parametros.PesoBase <= 0
            || parametros.ValorKilogramoAdicional < 0 || parametros.ValorDeclaradoMaximo <= 0
            || parametros.VolumenMaximo <= 0 || parametros.FactorVolumetrico <= 0 || parametros.TasaIva < 0 || parametros.TasaIva > 1
            || parametros.Rangos.Count == 0)
        {
            throw new ParametrosCotizacionNoDisponiblesExcepcion();
        }
        decimal limiteAnterior = 0;
        foreach (RangoValorDeclarado rango in parametros.Rangos.OrderBy((RangoValorDeclarado rango) => rango.DesdeExclusivo))
        {
            if (rango.DesdeExclusivo != limiteAnterior || rango.HastaIncluido <= rango.DesdeExclusivo
                || rango.Porcentaje < 0 || rango.Porcentaje > 1)
            {
                throw new ParametrosCotizacionNoDisponiblesExcepcion();
            }
            limiteAnterior = rango.HastaIncluido;
        }
        if (limiteAnterior < parametros.ValorDeclaradoMaximo)
        {
            throw new ParametrosCotizacionNoDisponiblesExcepcion();
        }
        return parametros;
    }
}
