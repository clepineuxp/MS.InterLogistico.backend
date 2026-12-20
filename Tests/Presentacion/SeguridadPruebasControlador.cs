using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Tests.Presentacion;

[ApiController]
[Route("api/pruebas")]
public sealed class SeguridadPruebasControlador : ControllerBase
{
    [HttpGet("protegido")]
    public IActionResult Protegido() => Ok();

    [Authorize(Roles = "Supervisor")]
    [HttpGet("supervisor")]
    public IActionResult Supervisor() => Ok();

    [AllowAnonymous]
    [HttpGet("error")]
    public IActionResult Error() => throw new InvalidOperationException("Detalle interno que no debe exponerse.");
}
