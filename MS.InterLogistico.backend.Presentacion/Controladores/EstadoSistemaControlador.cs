using MS.InterLogistico.backend.Dominio.Dtos;
using MS.InterLogistico.backend.Dominio.Interfaces.CasosDeUso;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace MS.InterLogistico.backend.Presentacion.Controladores;

[ApiController]
[AllowAnonymous]
[Route("api/estado")]
public sealed class EstadoSistemaControlador(IConsultarEstadoSistema consultarEstadoSistema) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<EstadoSistemaDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status500InternalServerError)]
    public ActionResult<EstadoSistemaDto> Consultar()
    {
        return Ok(consultarEstadoSistema.Ejecutar());
    }
}
