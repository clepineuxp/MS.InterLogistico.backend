using System.ComponentModel.DataAnnotations;
using MS.InterLogistico.backend.Dominio.Dtos;
using MS.InterLogistico.backend.Infraestructura.Persistencia.CargaInicial;
using MS.InterLogistico.backend.Infraestructura.Seguridad;

namespace MS.InterLogistico.backend.Presentacion.Ayudantes;

public static class ConfiguracionSeguridadAyudante
{
    public static bool EsClaveFirmaValida(OpcionesJwt opciones)
    {
        if (string.IsNullOrWhiteSpace(opciones.ClaveFirma) || opciones.ClaveFirma.Length > 512)
        {
            return false;
        }
        byte[] contenido = new byte[opciones.ClaveFirma.Length];
        return Convert.TryFromBase64String(opciones.ClaveFirma, contenido, out int longitud) && longitud >= 32;
    }

    public static bool EsCargaInicialValida(OpcionesCargaInicial opciones)
    {
        if (!opciones.Habilitada)
        {
            return true;
        }
        SolicitudAutenticacionDto solicitud = new(opciones.NombreUsuario, opciones.Contrasena);
        List<ValidationResult> errores = [];
        return opciones.Contrasena is { Length: >= 12 and <= 128 }
            && Validator.TryValidateObject(solicitud, new ValidationContext(solicitud), errores, validateAllProperties: true);
    }
}
