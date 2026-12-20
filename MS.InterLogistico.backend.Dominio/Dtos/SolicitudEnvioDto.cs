using System.ComponentModel.DataAnnotations;

namespace MS.InterLogistico.backend.Dominio.Dtos;

public sealed record SolicitudEnvioDto(
    [Required] SolicitudPersonaEnvioDto Remitente,
    [Required] SolicitudPersonaEnvioDto Destinatario,
    [Required] SolicitudCotizacionDto Paquete);
