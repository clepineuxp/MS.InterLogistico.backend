namespace MS.InterLogistico.backend.Dominio.Dtos;

public sealed record UsuarioAutenticadoDto(Guid Identificador, string NombreUsuario, string Rol);
