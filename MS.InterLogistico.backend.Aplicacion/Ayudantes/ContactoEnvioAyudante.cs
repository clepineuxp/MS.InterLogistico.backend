using System.Text.RegularExpressions;
using MS.InterLogistico.backend.Aplicacion.Excepciones;
using MS.InterLogistico.backend.Dominio.Common;
using MS.InterLogistico.backend.Dominio.Dtos;
using MS.InterLogistico.backend.Dominio.Enums;

namespace MS.InterLogistico.backend.Aplicacion.Ayudantes;

public static class ContactoEnvioAyudante
{
    public static ContactoEnvio Crear(SolicitudPersonaEnvioDto? solicitud)
    {
        if (solicitud is null || !ContratoRegistroAyudante.EsValido(solicitud))
        {
            throw new EnvioInvalidoExcepcion("Revise los datos obligatorios y el formato del remitente y destinatario.");
        }
        if (solicitud.TipoDocumento != "Pasaporte" && !Regex.IsMatch(solicitud.NumeroDocumento, ReglasEntrada.Numeros))
        {
            throw new EnvioInvalidoExcepcion("El documento CC, CE o NIT debe contener solo numeros; el pasaporte admite letras y numeros.");
        }
        return new ContactoEnvio
        {
            TipoDocumento = Enum.Parse<TipoDocumento>(solicitud.TipoDocumento),
            NumeroDocumento = solicitud.NumeroDocumento,
            PrimerNombre = solicitud.PrimerNombre.Normalize(),
            SegundoNombre = solicitud.SegundoNombre?.Normalize() ?? string.Empty,
            PrimerApellido = solicitud.PrimerApellido.Normalize(),
            SegundoApellido = solicitud.SegundoApellido?.Normalize() ?? string.Empty,
            CodigoCiudad = solicitud.CodigoCiudad,
            Direccion = solicitud.Direccion.Trim(),
            Telefono = solicitud.Telefono
        };
    }
}
