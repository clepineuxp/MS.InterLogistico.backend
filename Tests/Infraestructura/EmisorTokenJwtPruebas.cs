using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.Extensions.Options;
using MS.InterLogistico.backend.Dominio.Dtos;
using MS.InterLogistico.backend.Dominio.Entidades;
using MS.InterLogistico.backend.Infraestructura.Seguridad;
using Tests.Ayudantes;

namespace Tests.Infraestructura;

public sealed class EmisorTokenJwtPruebas
{
    [Fact]
    public void Emitir_IncluyeIdentidadEmisorAudienciaExpiracionEIdentificadorUnico()
    {
        DateTimeOffset fecha = new(2026, 12, 19, 12, 0, 0, TimeSpan.Zero);
        Usuario usuario = DatosAutenticacionPruebas.CrearUsuario();
        EmisorTokenJwt emisor = new(Options.Create(new OpcionesJwt
        {
            ClaveFirma = DatosAutenticacionPruebas.ClaveFirma,
            Emisor = "emisor-pruebas",
            Audiencia = "audiencia-pruebas",
            ExpiracionMinutos = 15
        }), new ProveedorTiempoFijo(fecha));
        RespuestaAutenticacionDto primeraRespuesta = emisor.Emitir(usuario);
        RespuestaAutenticacionDto segundaRespuesta = emisor.Emitir(usuario);
        JwtSecurityToken primerToken = new JwtSecurityTokenHandler().ReadJwtToken(primeraRespuesta.TokenAcceso);
        JwtSecurityToken segundoToken = new JwtSecurityTokenHandler().ReadJwtToken(segundaRespuesta.TokenAcceso);

        Assert.Equal("HS256", primerToken.Header.Alg);
        Assert.Equal("emisor-pruebas", primerToken.Issuer);
        Assert.Equal("audiencia-pruebas", Assert.Single(primerToken.Audiences));
        Assert.Equal(usuario.Identificador.ToString(), primerToken.Subject);
        Assert.Equal(usuario.NombreUsuario, primerToken.Claims.Single((Claim afirmacion) => afirmacion.Type == "unique_name").Value);
        Assert.Equal("Operador", primerToken.Claims.Single((Claim afirmacion) => afirmacion.Type == "role").Value);
        Assert.Equal(fecha.UtcDateTime, primerToken.ValidFrom);
        Assert.Equal(fecha.AddMinutes(15).UtcDateTime, primerToken.ValidTo);
        Assert.Equal(fecha.AddMinutes(15), primeraRespuesta.FechaExpiracionUtc);
        Assert.Equal("Bearer", primeraRespuesta.TipoToken);
        Assert.Equal(usuario.Identificador, primeraRespuesta.Usuario.Identificador);
        Assert.NotEqual(primerToken.Id, segundoToken.Id);
        Assert.DoesNotContain(usuario.HashContrasena, primeraRespuesta.TokenAcceso);
    }

    private sealed class ProveedorTiempoFijo(DateTimeOffset fecha) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => fecha;
    }
}
