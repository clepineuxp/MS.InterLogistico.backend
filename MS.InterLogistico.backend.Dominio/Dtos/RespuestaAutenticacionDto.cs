namespace MS.InterLogistico.backend.Dominio.Dtos;

public sealed record RespuestaAutenticacionDto(
    string TokenAcceso, string TipoToken, DateTimeOffset FechaExpiracionUtc, UsuarioAutenticadoDto Usuario);
