using System.ComponentModel.DataAnnotations;
using MS.InterLogistico.backend.Dominio.Common;

namespace MS.InterLogistico.backend.Dominio.Dtos;

public sealed record SolicitudPersonaEnvioDto(
    [Required, RegularExpression("^(CC|CE|NIT|Pasaporte)$")] string TipoDocumento,
    [Required, StringLength(30), RegularExpression(ReglasEntrada.Documento)] string NumeroDocumento,
    [Required, StringLength(60), RegularExpression(ReglasEntrada.Nombre)] string PrimerNombre,
    [StringLength(60), RegularExpression(ReglasEntrada.Nombre)] string? SegundoNombre,
    [Required, StringLength(60), RegularExpression(ReglasEntrada.Nombre)] string PrimerApellido,
    [StringLength(60), RegularExpression(ReglasEntrada.Nombre)] string? SegundoApellido,
    [Required, RegularExpression("^[0-9]{5}$")] string CodigoCiudad,
    [Required, StringLength(200), RegularExpression(ReglasEntrada.Direccion)] string Direccion,
    [Required, StringLength(20), RegularExpression(ReglasEntrada.Numeros)] string Telefono);
