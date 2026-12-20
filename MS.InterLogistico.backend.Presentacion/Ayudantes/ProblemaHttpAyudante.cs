namespace MS.InterLogistico.backend.Presentacion.Ayudantes;

public static class ProblemaHttpAyudante
{
    public static ValueTask EscribirAsync(HttpContext contexto, int codigo, string titulo, string detalle)
    {
        IResult resultado = Results.Problem(statusCode: codigo, title: titulo, detail: detalle,
            instance: contexto.Request.Path,
            extensions: new Dictionary<string, object?> { ["traceId"] = contexto.TraceIdentifier });
        return new ValueTask(resultado.ExecuteAsync(contexto));
    }
}
