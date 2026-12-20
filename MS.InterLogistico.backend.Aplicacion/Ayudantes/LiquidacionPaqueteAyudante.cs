using MS.InterLogistico.backend.Dominio.Dtos;
using MS.InterLogistico.backend.Dominio.Entidades;

namespace MS.InterLogistico.backend.Aplicacion.Ayudantes;

public static class LiquidacionPaqueteAyudante
{
    public static ResultadoCotizacionDto Calcular(SolicitudCotizacionDto solicitud, ParametrosCotizacion parametros)
    {
        decimal volumen = solicitud.Largo * solicitud.Ancho * solicitud.Alto;
        RangoValorDeclarado rango = parametros.Rangos.Single((RangoValorDeclarado rango) =>
            solicitud.ValorDeclarado > rango.DesdeExclusivo && solicitud.ValorDeclarado <= rango.HastaIncluido);
        decimal valorBruto = Redondear(parametros.TarifaBase
            + Math.Max(0, solicitud.Peso - parametros.PesoBase) * parametros.ValorKilogramoAdicional);
        decimal recargo = Redondear(valorBruto * rango.Porcentaje);
        decimal subtotal = valorBruto + recargo;
        decimal iva = Redondear(subtotal * parametros.TasaIva);
        return new ResultadoCotizacionDto(volumen, valorBruto, rango.Porcentaje, recargo,
            subtotal, parametros.TasaIva, iva, subtotal + iva);
    }

    private static decimal Redondear(decimal valor) => decimal.Round(valor, 2, MidpointRounding.AwayFromZero);
}
