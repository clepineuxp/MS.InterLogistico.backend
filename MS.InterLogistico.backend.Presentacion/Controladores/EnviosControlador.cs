using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MS.InterLogistico.backend.Dominio.Dtos;
using MS.InterLogistico.backend.Dominio.Interfaces.CasosDeUso;

namespace MS.InterLogistico.backend.Presentacion.Controladores;

[ApiController]
[Authorize]
[Route("api/envios")]
public sealed class EnviosControlador(IRegistrarEnvio registrar, IConsultarDocumentosEnvio consultarDocumentos) : ControllerBase
{
    [HttpGet("{numeroGuia:long}/documentos")]
    [ProducesResponseType<DocumentosEnvioDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<DocumentosEnvioDto>> ConsultarDocumentos(long numeroGuia, CancellationToken cancelacion)
    {
        Response.Headers.CacheControl = "no-store";
        return Ok(await consultarDocumentos.EjecutarAsync(numeroGuia, cancelacion));
    }

    [HttpPost]
    [ProducesResponseType<EnvioRegistradoDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status422UnprocessableEntity)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status503ServiceUnavailable)]
    public async Task<ActionResult<EnvioRegistradoDto>> Registrar(SolicitudEnvioDto solicitud, CancellationToken cancelacion)
    {
        Guid operador = Guid.Parse(User.FindFirstValue(JwtRegisteredClaimNames.Sub)!);
        EnvioRegistradoDto resultado = await registrar.EjecutarAsync(solicitud, operador, cancelacion);
        Response.Headers.CacheControl = "no-store";
        return StatusCode(StatusCodes.Status201Created, resultado);
    }
}
