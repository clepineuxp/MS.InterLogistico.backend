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
        else if (excepcion is ConsultaReporteInvalidaExcepcion)
        {
            await ProblemaHttpAyudante.EscribirAsync(contexto, StatusCodes.Status400BadRequest,
                "Consulta de reporte invalida", excepcion.Message);
        }
        else if (excepcion is EnvioNoEncontradoExcepcion)
        {
            await ProblemaHttpAyudante.EscribirAsync(contexto, StatusCodes.Status404NotFound,
                "Envio no encontrado", excepcion.Message);
        }
        else if (excepcion is DocumentoEnvioNoDisponibleExcepcion)
        {
            await ProblemaHttpAyudante.EscribirAsync(contexto, StatusCodes.Status409Conflict,
                "Documentos no disponibles", excepcion.Message);
        }
        else if (excepcion is EnvioInvalidoExcepcion)
        {
            await ProblemaHttpAyudante.EscribirAsync(contexto, StatusCodes.Status422UnprocessableEntity,
                "No es posible registrar el envio", excepcion.Message);
        }
        else if (excepcion is CotizacionInvalidaExcepcion)
        {
            await ProblemaHttpAyudante.EscribirAsync(contexto, StatusCodes.Status422UnprocessableEntity,
                "No es posible cotizar este paquete", excepcion.Message);
        }
        else if (excepcion is ParametrosCotizacionNoDisponiblesExcepcion)
        {
            await ProblemaHttpAyudante.EscribirAsync(contexto, StatusCodes.Status503ServiceUnavailable,
                "Cotizador no disponible", "No fue posible consultar las tarifas. Intente nuevamente mas tarde.");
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
