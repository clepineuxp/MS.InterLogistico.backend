using System.ComponentModel.DataAnnotations;

namespace MS.InterLogistico.backend.Infraestructura.Seguridad;

public sealed class OpcionesJwt
{
    [Required, StringLength(512)]
    public string ClaveFirma { get; set; } = string.Empty;

    [Required, StringLength(200)]
    public string Emisor { get; set; } = string.Empty;

    [Required, StringLength(200)]
    public string Audiencia { get; set; } = string.Empty;

    [Range(1, 60)]
    public int ExpiracionMinutos { get; set; } = 15;
}
