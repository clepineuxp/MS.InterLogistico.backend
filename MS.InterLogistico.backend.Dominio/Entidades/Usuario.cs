using MS.InterLogistico.backend.Dominio.Enums;

namespace MS.InterLogistico.backend.Dominio.Entidades;

public sealed class Usuario
{
    public Guid Identificador { get; set; }
    public string NombreUsuario { get; set; } = string.Empty;
    public string NombreUsuarioNormalizado { get; set; } = string.Empty;
    public string HashContrasena { get; set; } = string.Empty;
    public RolUsuario Rol { get; set; }
    public bool Activo { get; set; }
    public DateTimeOffset FechaCreacionUtc { get; set; }
}
