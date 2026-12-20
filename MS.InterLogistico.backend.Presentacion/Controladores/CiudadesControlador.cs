using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MS.InterLogistico.backend.Dominio.Dtos;
using MS.InterLogistico.backend.Dominio.Interfaces.CasosDeUso;

namespace MS.InterLogistico.backend.Presentacion.Controladores;

[ApiController]
[Authorize]
[Route("api/ciudades")]
public sealed class CiudadesControlador(IConsultarCiudades consultar) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<IReadOnlyList<CiudadDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<IReadOnlyList<CiudadDto>>> Listar(CancellationToken cancelacion)
    {
        Response.Headers.CacheControl = "no-store";
        return Ok(await consultar.EjecutarAsync(cancelacion));
    }
}
