using Microsoft.AspNetCore.Cors.Infrastructure;
using Microsoft.OpenApi;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace MS.InterLogistico.backend.Presentacion;

public static class PresentacionModulo
{
    public static IServiceCollection Configurar(IServiceCollection servicios, IConfiguration configuracion)
    {
        string[] origenes = configuracion.GetSection("Cors:Origenes").Get<string[]>() ?? [];
        servicios.AddCors((CorsOptions opciones) => opciones.AddPolicy("Frontend",
            (CorsPolicyBuilder politica) => politica.WithOrigins(origenes).AllowAnyHeader().AllowAnyMethod()));
        servicios.AddProblemDetails();
        servicios.AddControllers();
        servicios.AddSwaggerGen((SwaggerGenOptions opciones) =>
            opciones.SwaggerDoc("v1", new OpenApiInfo { Title = "MS.InterLogistico.backend API", Version = "v1" }));
        return servicios;
    }
}
