using Microsoft.AspNetCore.Diagnostics;
using MS.InterLogistico.backend.Aplicacion.Excepciones;
using MS.InterLogistico.backend.Presentacion.Ayudantes;

namespace MS.InterLogistico.backend.Presentacion.Configuracion;

public sealed class ManejadorExcepciones(ILogger<ManejadorExcepciones> registrador) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext contexto, Exception excepcion, CancellationToken cancelacion)
    {
        if (excepcion is CredencialesInvalidasExcepcion)
        {
            contexto.Response.Headers.WWWAuthenticate = "Bearer";
            await ProblemaHttpAyudante.EscribirAsync(contexto, StatusCodes.Status401Unauthorized,
                "Credenciales invalidas", "El usuario o la contrasena no son validos.");
        }
        else
        {
            registrador.LogError(excepcion, "Ocurrio un error inesperado al procesar la solicitud.");
            await ProblemaHttpAyudante.EscribirAsync(contexto, StatusCodes.Status500InternalServerError,
                "Error interno", "No fue posible completar la solicitud.");
        }
        return true;
    }
}
