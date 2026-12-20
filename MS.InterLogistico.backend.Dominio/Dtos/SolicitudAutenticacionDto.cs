using System.ComponentModel.DataAnnotations;

namespace MS.InterLogistico.backend.Dominio.Dtos;

public sealed class SolicitudAutenticacionDto(string nombreUsuario, string contrasena)
{
    [Required, StringLength(100), RegularExpression(@"^[a-zA-Z0-9._-]+$")]
    public string NombreUsuario { get; init; } = nombreUsuario;

    [Required, StringLength(128)]
    public string Contrasena { get; init; } = contrasena;
}
