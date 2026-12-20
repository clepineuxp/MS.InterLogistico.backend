using System.Text.Json.Nodes;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ApiExplorer;
using Microsoft.OpenApi;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace MS.InterLogistico.backend.Presentacion.Configuracion;

public sealed class EjemplosErrorSwaggerFiltro : IOperationFilter
{
    public void Apply(OpenApiOperation operacion, OperationFilterContext contexto)
    {
        if (operacion.Responses is null)
        {
            return;
        }
        string ruta = "/" + contexto.ApiDescription.RelativePath;
        bool usaValidacion400 = contexto.ApiDescription.SupportedResponseTypes.Any((ApiResponseType tipo) =>
            tipo.StatusCode == StatusCodes.Status400BadRequest && tipo.Type == typeof(ValidationProblemDetails));
        foreach (KeyValuePair<string, IOpenApiResponse> entrada in operacion.Responses)
        {
            JsonObject? ejemplo = CrearEjemplo(entrada.Key, ruta, usaValidacion400);
            if (ejemplo is null || entrada.Value.Content is null)
            {
                continue;
            }
            foreach (IOpenApiMediaType medio in entrada.Value.Content.Values)
            {
                if (medio is OpenApiMediaType tipoMedio)
                {
                    tipoMedio.Example = ejemplo.DeepClone();
                }
            }
        }
    }

    private static JsonObject? CrearEjemplo(string codigo, string ruta, bool usaValidacion400) => codigo switch
    {
        "400" when usaValidacion400 => new JsonObject
        {
            ["type"] = "https://tools.ietf.org/html/rfc9110#section-15.5.1",
            ["title"] = "One or more validation errors occurred.",
            ["status"] = 400,
            ["errors"] = new JsonObject
            {
                ["campo"] = new JsonArray("El campo es obligatorio o tiene un formato invalido.")
            },
            ["traceId"] = "00-ejemplo-traza-00"
        },
        "400" => CrearProblema(400, "Consulta de reporte invalida",
            "La pagina debe ser mayor o igual a 1 y el tamano entre 1 y 100.", ruta),
        "401" => CrearProblema(401, "No autorizado",
            "Se requiere un token Bearer JWT valido.", ruta),
        "404" => CrearProblema(404, "Envio no encontrado",
            "No existe un envio registrado con el numero de guia indicado.", ruta),
        "409" => CrearProblema(409, "Documentos no disponibles",
            "No fue posible construir los documentos con el catalogo actual.", ruta),
        "422" => CrearProblema(422, "Regla de negocio incumplida",
            "El volumen o el valor declarado supera el limite permitido.", ruta),
        "429" => CrearProblema(429, "Demasiados intentos",
            "Espere un minuto antes de intentar iniciar sesion nuevamente.", ruta),
        "500" => CrearProblema(500, "Error interno",
            "No fue posible completar la solicitud.", ruta),
        "503" => CrearProblema(503, "Cotizador no disponible",
            "No fue posible consultar las tarifas. Intente nuevamente mas tarde.", ruta),
        _ => null
    };

    private static JsonObject CrearProblema(int codigo, string titulo, string detalle, string ruta) => new()
    {
        ["title"] = titulo,
        ["status"] = codigo,
        ["detail"] = detalle,
        ["instance"] = ruta,
        ["traceId"] = "00-ejemplo-traza-00"
    };
}
