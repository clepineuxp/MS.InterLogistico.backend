using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MS.InterLogistico.backend.Dominio.Dtos;
using MS.InterLogistico.backend.Dominio.Interfaces.CasosDeUso;

namespace MS.InterLogistico.backend.Presentacion.Controladores;

[ApiController]
[Authorize]
[Route("api/reportes")]
public sealed class ReportesControlador(IConsultarReporteVentas consultar) : ControllerBase
{
    [HttpGet("ventas")]
    [ProducesResponseType<ReporteVentasDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<ReporteVentasDto>> Ventas(CancellationToken cancelacion,
        [FromQuery] int pagina = 1, [FromQuery] int tamanoPagina = 20)
    {
        Response.Headers.CacheControl = "no-store";
        return Ok(await consultar.EjecutarAsync(pagina, tamanoPagina, cancelacion));
    }
}
