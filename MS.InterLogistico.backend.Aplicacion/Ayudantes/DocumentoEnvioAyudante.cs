using MS.InterLogistico.backend.Aplicacion.Excepciones;
using MS.InterLogistico.backend.Dominio.Common;
using MS.InterLogistico.backend.Dominio.Dtos;
using MS.InterLogistico.backend.Dominio.Entidades;

namespace MS.InterLogistico.backend.Aplicacion.Ayudantes;

public static class DocumentoEnvioAyudante
{
    public static ContactoDocumentoEnvioDto CrearContacto(ContactoEnvio contacto, IReadOnlyList<Ciudad> ciudades)
    {
        Ciudad ciudad = ciudades.SingleOrDefault((Ciudad elemento) => elemento.Codigo == contacto.CodigoCiudad)
            ?? throw new DocumentoEnvioNoDisponibleExcepcion();
        return new ContactoDocumentoEnvioDto(contacto.TipoDocumento.ToString(), contacto.NumeroDocumento,
            contacto.PrimerNombre, contacto.SegundoNombre, contacto.PrimerApellido, contacto.SegundoApellido,
            contacto.CodigoCiudad, ciudad.Nombre, ciudad.Departamento, contacto.Direccion, contacto.Telefono);
    }
}
