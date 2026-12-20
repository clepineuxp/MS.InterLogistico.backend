using MS.InterLogistico.backend.Aplicacion;
using MS.InterLogistico.backend.Dominio;
using MS.InterLogistico.backend.Infraestructura;
using MS.InterLogistico.backend.Presentacion;

WebApplicationBuilder constructor = WebApplication.CreateBuilder(args);

DominioModulo.Configurar(constructor.Services);
AplicacionModulo.Configurar(constructor.Services);
InfraestructuraModulo.Configurar(constructor.Services,
    constructor.Configuration.GetConnectionString("SqlServer"));
PresentacionModulo.Configurar(constructor.Services, constructor.Configuration);

WebApplication aplicacion = constructor.Build();

aplicacion.UseExceptionHandler();
aplicacion.UseHttpsRedirection();
aplicacion.UseCors("Frontend");
if (aplicacion.Environment.IsDevelopment())
{
    aplicacion.UseSwagger();
    aplicacion.UseSwaggerUI();
}
aplicacion.UseAuthentication();
aplicacion.UseAuthorization();
aplicacion.UseRateLimiter();
aplicacion.MapControllers();
aplicacion.Run();

public partial class Program;
