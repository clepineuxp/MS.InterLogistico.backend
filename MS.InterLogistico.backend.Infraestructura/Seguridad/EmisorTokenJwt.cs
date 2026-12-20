using System.Globalization;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using MS.InterLogistico.backend.Dominio.Dtos;
using MS.InterLogistico.backend.Dominio.Entidades;
using MS.InterLogistico.backend.Dominio.Interfaces.Puertos;

namespace MS.InterLogistico.backend.Infraestructura.Seguridad;

public sealed class EmisorTokenJwt(IOptions<OpcionesJwt> opciones, TimeProvider proveedorTiempo) : IEmisorTokenAcceso
{
    public RespuestaAutenticacionDto Emitir(Usuario usuario)
    {
        OpcionesJwt configuracion = opciones.Value;
        DateTimeOffset fechaEmision = DateTimeOffset.FromUnixTimeSeconds(proveedorTiempo.GetUtcNow().ToUnixTimeSeconds());
        DateTimeOffset fechaExpiracion = fechaEmision.AddMinutes(configuracion.ExpiracionMinutos);
        Claim[] afirmaciones =
        [
            new Claim(JwtRegisteredClaimNames.Sub, usuario.Identificador.ToString()),
            new Claim(JwtRegisteredClaimNames.UniqueName, usuario.NombreUsuario),
            new Claim("role", usuario.Rol.ToString()),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new Claim(JwtRegisteredClaimNames.Iat, fechaEmision.ToUnixTimeSeconds().ToString(CultureInfo.InvariantCulture), ClaimValueTypes.Integer64)
        ];
        SymmetricSecurityKey clave = new(Convert.FromBase64String(configuracion.ClaveFirma));
        SigningCredentials credencialesFirma = new(clave, SecurityAlgorithms.HmacSha256);
        JwtSecurityToken token = new(configuracion.Emisor, configuracion.Audiencia, afirmaciones,
            fechaEmision.UtcDateTime, fechaExpiracion.UtcDateTime, credencialesFirma);
        string tokenAcceso = new JwtSecurityTokenHandler().WriteToken(token);
        UsuarioAutenticadoDto usuarioAutenticado = new(usuario.Identificador, usuario.NombreUsuario, usuario.Rol.ToString());
        return new RespuestaAutenticacionDto(tokenAcceso, "Bearer", fechaExpiracion, usuarioAutenticado);
    }
}
