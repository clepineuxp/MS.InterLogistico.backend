using MS.InterLogistico.backend.Dominio.Dtos;
using MS.InterLogistico.backend.Dominio.Entidades;

namespace MS.InterLogistico.backend.Aplicacion.Ayudantes;

public static class PaqueteAyudante
{
    public static string? ObtenerError(SolicitudCotizacionDto solicitud, ParametrosCotizacion parametros)
    {
        if (solicitud.Peso <= 0 || solicitud.Largo <= 0 || solicitud.Ancho <= 0 || solicitud.Alto <= 0
            || solicitud.ValorDeclarado <= 0 || decimal.Truncate(solicitud.ValorDeclarado) != solicitud.ValorDeclarado)
        {
            return "Ingrese medidas y peso positivos y un valor declarado entero mayor a cero.";
        }
        if (solicitud.Largo * solicitud.Ancho * solicitud.Alto > parametros.VolumenMaximo)
        {
            return "El volumen del paquete supera el limite permitido.";
        }
        return solicitud.ValorDeclarado > parametros.ValorDeclaradoMaximo
            ? "El valor declarado supera el limite permitido."
            : null;
    }
}
