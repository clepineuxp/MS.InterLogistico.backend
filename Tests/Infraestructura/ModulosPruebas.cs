using MS.InterLogistico.backend.Aplicacion;
using MS.InterLogistico.backend.Dominio;
using MS.InterLogistico.backend.Dominio.Interfaces.CasosDeUso;
using MS.InterLogistico.backend.Infraestructura;
using MS.InterLogistico.backend.Infraestructura.Persistencia;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MS.InterLogistico.backend.Presentacion;

namespace Tests.Infraestructura;

public sealed class ModulosPruebas
{
    [Fact]
    public void Configurar_RespetaLosCiclosDeVidaYElProveedorSqlServer()
    {
        ServiceCollection servicios = new();
        Assert.Same(servicios, DominioModulo.Configurar(servicios));
        Assert.Same(servicios, AplicacionModulo.Configurar(servicios));
        Assert.Same(servicios, InfraestructuraModulo.Configurar(servicios,
            "Server=localhost;Database=PruebaTecnica;Integrated Security=true;Encrypt=true"));
        using ServiceProvider proveedor = servicios.BuildServiceProvider(validateScopes: true);
        using IServiceScope primerAlcance = proveedor.CreateScope();
        using IServiceScope segundoAlcance = proveedor.CreateScope();

        IConsultarEstadoSistema primerCaso = primerAlcance.ServiceProvider.GetRequiredService<IConsultarEstadoSistema>();
        Assert.Same(primerCaso, primerAlcance.ServiceProvider.GetRequiredService<IConsultarEstadoSistema>());
        Assert.NotSame(primerCaso, segundoAlcance.ServiceProvider.GetRequiredService<IConsultarEstadoSistema>());
        Assert.Same(proveedor.GetRequiredService<TimeProvider>(), TimeProvider.System);

        ContextoBaseDatos contexto = primerAlcance.ServiceProvider.GetRequiredService<ContextoBaseDatos>();
        Assert.Equal("Microsoft.EntityFrameworkCore.SqlServer", contexto.Database.ProviderName);
        Assert.Equal(9, contexto.Model.GetEntityTypes().Count());
        Assert.Same(contexto, primerAlcance.ServiceProvider.GetRequiredService<ContextoBaseDatos>());
        Assert.NotSame(contexto, segundoAlcance.ServiceProvider.GetRequiredService<ContextoBaseDatos>());
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData(null)]
    public void Configurar_RechazaCadenaConexionAusente(string? cadenaConexion)
    {
        Assert.ThrowsAny<ArgumentException>(() =>
            InfraestructuraModulo.Configurar(new ServiceCollection(), cadenaConexion));
    }

    [Fact]
    public void ConfigurarPresentacion_AdmiteConfiguracionSinOrigenes()
    {
        ServiceCollection servicios = new();
        IConfiguration configuracion = new ConfigurationBuilder().Build();

        Assert.Same(servicios, PresentacionModulo.Configurar(servicios, configuracion));
        Assert.NotEmpty(servicios);
    }
}
