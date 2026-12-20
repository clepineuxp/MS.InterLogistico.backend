using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using MS.InterLogistico.backend.Infraestructura.Persistencia.CargaInicial;
using MS.InterLogistico.backend.Infraestructura.Seguridad;
using MS.InterLogistico.backend.Presentacion.Ayudantes;

namespace MS.InterLogistico.backend.Presentacion.Configuracion;

public static class SeguridadConfiguracion
{
    public static void Configurar(IServiceCollection servicios, IConfiguration configuracion)
    {
        servicios.AddOptions<OpcionesJwt>().Bind(configuracion.GetSection("Jwt"))
            .ValidateDataAnnotations()
            .Validate(ConfiguracionSeguridadAyudante.EsClaveFirmaValida,
                "Jwt:ClaveFirma debe ser Base64 de al menos 32 bytes aleatorios.")
            .ValidateOnStart();
        servicios.AddOptions<OpcionesCargaInicial>().Bind(configuracion.GetSection("CargaInicial"))
            .Validate(ConfiguracionSeguridadAyudante.EsCargaInicialValida,
                "La carga inicial requiere un usuario valido y una contrasena de entre 12 y 128 caracteres.")
            .ValidateOnStart();
        servicios.AddOptions<OpcionesInicializacionBaseDatos>().Bind(configuracion.GetSection("InicializacionBaseDatos"));

        servicios.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer();
        servicios.AddOptions<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme)
            .Configure<IOptions<OpcionesJwt>>((JwtBearerOptions opciones, IOptions<OpcionesJwt> configuracionJwt) =>
            {
                OpcionesJwt jwt = configuracionJwt.Value;
                opciones.MapInboundClaims = false;
                opciones.IncludeErrorDetails = false;
                opciones.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidIssuer = jwt.Emisor,
                    ValidateAudience = true,
                    ValidAudience = jwt.Audiencia,
                    ValidateLifetime = true,
                    RequireExpirationTime = true,
                    RequireSignedTokens = true,
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(Convert.FromBase64String(jwt.ClaveFirma)),
                    ValidAlgorithms = [SecurityAlgorithms.HmacSha256],
                    ClockSkew = TimeSpan.Zero,
                    NameClaimType = JwtRegisteredClaimNames.UniqueName,
                    RoleClaimType = "role"
                };
                opciones.Events = new JwtBearerEvents
                {
                    OnTokenValidated = (TokenValidatedContext contexto) =>
                    {
                        ClaimsPrincipal? usuario = contexto.Principal;
                        if (usuario is null
                            || !Guid.TryParse(usuario.FindFirstValue(JwtRegisteredClaimNames.Sub), out Guid identificador)
                            || string.IsNullOrWhiteSpace(usuario.FindFirstValue(JwtRegisteredClaimNames.UniqueName))
                            || string.IsNullOrWhiteSpace(usuario.FindFirstValue("role")))
                        {
                            contexto.Fail("El token no contiene los datos de usuario requeridos.");
                        }
                        return Task.CompletedTask;
                    },
                    OnChallenge = (JwtBearerChallengeContext contexto) =>
                    {
                        contexto.HandleResponse();
                        contexto.Response.Headers.WWWAuthenticate = "Bearer";
                        return ProblemaHttpAyudante.EscribirAsync(contexto.HttpContext, StatusCodes.Status401Unauthorized,
                            "Autenticacion requerida", "Se requiere un token de acceso valido y vigente.").AsTask();
                    },
                    OnForbidden = (ForbiddenContext contexto) =>
                        ProblemaHttpAyudante.EscribirAsync(contexto.HttpContext, StatusCodes.Status403Forbidden,
                            "Acceso denegado", "El usuario no tiene permisos para realizar esta operacion.").AsTask()
                };
            });
        servicios.AddAuthorization((AuthorizationOptions opciones) =>
            opciones.FallbackPolicy = new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build());
        servicios.AddHostedService<InicializacionBaseDatosServicio>();
    }
}
