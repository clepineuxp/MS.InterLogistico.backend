using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using MS.InterLogistico.backend.Dominio.Dtos;
using MS.InterLogistico.backend.Dominio.Interfaces.CasosDeUso;

namespace MS.InterLogistico.backend.Presentacion.Controladores;

[ApiController]
[Route("api/autenticacion")]
public sealed class AutenticacionControlador(IAutenticarUsuario autenticarUsuario) : ControllerBase
{
    [AllowAnonymous]
    [HttpPost("iniciar-sesion")]
    [EnableRateLimiting("Autenticacion")]
    [ProducesResponseType<RespuestaAutenticacionDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status429TooManyRequests)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<RespuestaAutenticacionDto>> IniciarSesion(
        SolicitudAutenticacionDto solicitud, CancellationToken cancelacion)
    {
        RespuestaAutenticacionDto respuesta = await autenticarUsuario.EjecutarAsync(solicitud, cancelacion);
        Response.Headers.CacheControl = "no-store";
        Response.Headers.Pragma = "no-cache";
        return Ok(respuesta);
    }

    [Authorize]
    [HttpGet("sesion")]
    [ProducesResponseType<UsuarioAutenticadoDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status500InternalServerError)]
    public ActionResult<UsuarioAutenticadoDto> ConsultarSesion()
    {
        UsuarioAutenticadoDto usuario = new(
            Guid.Parse(User.FindFirstValue(JwtRegisteredClaimNames.Sub)!),
            User.Identity!.Name!,
            User.FindFirstValue("role")!);
        Response.Headers.CacheControl = "no-store";
        return Ok(usuario);
    }
}
