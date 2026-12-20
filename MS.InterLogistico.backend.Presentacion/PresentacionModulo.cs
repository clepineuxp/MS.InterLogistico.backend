using Microsoft.AspNetCore.Cors.Infrastructure;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.RateLimiting;
using MS.InterLogistico.backend.Presentacion.Ayudantes;
using MS.InterLogistico.backend.Presentacion.Configuracion;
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
        servicios.AddExceptionHandler<ManejadorExcepciones>();
        servicios.AddControllers();
        SeguridadConfiguracion.Configurar(servicios, configuracion);
        servicios.AddSwaggerGen((SwaggerGenOptions opciones) =>
        {
            opciones.SwaggerDoc("v1", new OpenApiInfo { Title = "MS.InterLogistico.backend API", Version = "v1" });
            opciones.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
            {
                Type = SecuritySchemeType.Http,
                Scheme = "bearer",
                BearerFormat = "JWT",
                Description = "Token devuelto por POST /api/autenticacion/iniciar-sesion."
            });
            opciones.AddSecurityRequirement((OpenApiDocument documento) => new OpenApiSecurityRequirement
            {
                [new OpenApiSecuritySchemeReference("Bearer", documento)] = []
            });
            opciones.OperationFilter<SeguridadSwaggerFiltro>();
            opciones.OperationFilter<EjemplosErrorSwaggerFiltro>();
        });
        servicios.AddRateLimiter((RateLimiterOptions opciones) =>
        {
            opciones.AddPolicy("Autenticacion", (HttpContext contexto) =>
                RateLimitPartition.GetFixedWindowLimiter(contexto.Connection.RemoteIpAddress?.ToString() ?? "sin-direccion",
                    (string direccion) => new FixedWindowRateLimiterOptions
                    {
                        PermitLimit = 10,
                        Window = TimeSpan.FromMinutes(1),
                        QueueLimit = 0,
                        AutoReplenishment = true
                    }));
            opciones.OnRejected = (OnRejectedContext contexto, CancellationToken cancelacion) =>
                ProblemaHttpAyudante.EscribirAsync(contexto.HttpContext, StatusCodes.Status429TooManyRequests,
                    "Demasiados intentos", "Espere un minuto antes de intentar iniciar sesion nuevamente.");
        });
        return servicios;
    }
}
