using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MS.InterLogistico.backend.Dominio.Dtos;
using MS.InterLogistico.backend.Dominio.Interfaces.CasosDeUso;

namespace MS.InterLogistico.backend.Presentacion.Controladores;

[ApiController]
[AllowAnonymous]
[Route("api/cotizaciones")]
public sealed class CotizacionesControlador(ICotizarPaquete cotizarPaquete, IConsultarParametrosCotizacion consultarParametros) : ControllerBase
{
    [HttpGet("parametros")]
    [ProducesResponseType<ParametrosCotizacionDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status503ServiceUnavailable)]
    public async Task<ActionResult<ParametrosCotizacionDto>> ConsultarParametros(CancellationToken cancelacion)
    {
        Response.Headers.CacheControl = "no-store";
        return Ok(await consultarParametros.EjecutarAsync(cancelacion));
    }

    [HttpPost]
    [ProducesResponseType<ResultadoCotizacionDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status422UnprocessableEntity)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status503ServiceUnavailable)]
    public async Task<ActionResult<ResultadoCotizacionDto>> Cotizar(SolicitudCotizacionDto solicitud, CancellationToken cancelacion)
    {
        Response.Headers.CacheControl = "no-store";
        return Ok(await cotizarPaquete.EjecutarAsync(solicitud, cancelacion));
    }
}
