namespace MS.InterLogistico.backend.Dominio.Dtos;

public sealed record ContactoDocumentoEnvioDto(string TipoDocumento, string NumeroDocumento,
    string PrimerNombre, string SegundoNombre, string PrimerApellido, string SegundoApellido,
    string CodigoCiudad, string Ciudad, string Departamento, string Direccion, string Telefono);

public sealed record PaqueteDocumentoEnvioDto(decimal Peso, decimal Largo, decimal Ancho, decimal Alto,
    decimal Volumen, decimal ValorDeclarado);

public sealed record RemesaEnvioDto(Guid Identificador, long NumeroGuia, DateTimeOffset FechaRegistroUtc,
    ContactoDocumentoEnvioDto Remitente, ContactoDocumentoEnvioDto Destinatario, PaqueteDocumentoEnvioDto Paquete);

public sealed record FacturaEnvioDto(long NumeroGuia, DateTimeOffset FechaRegistroUtc,
    ContactoDocumentoEnvioDto Titular, ResultadoCotizacionDto Cobro, decimal PesoBase, decimal TarifaBase,
    decimal ValorKilogramoAdicional, decimal KilosAdicionales);

public sealed record DocumentosEnvioDto(RemesaEnvioDto Remesa, FacturaEnvioDto? Factura);
