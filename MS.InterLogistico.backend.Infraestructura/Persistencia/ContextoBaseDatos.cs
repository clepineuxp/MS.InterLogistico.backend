using Microsoft.EntityFrameworkCore;
using MS.InterLogistico.backend.Dominio.Entidades;
using MS.InterLogistico.backend.Infraestructura.Persistencia.Configuraciones;

namespace MS.InterLogistico.backend.Infraestructura.Persistencia;

public sealed class ContextoBaseDatos(DbContextOptions<ContextoBaseDatos> opciones) : DbContext(opciones)
{
    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<Ciudad> Ciudades => Set<Ciudad>();
    public DbSet<Envio> Envios => Set<Envio>();
    public DbSet<CostoEnvio> CostosEnvios => Set<CostoEnvio>();
    public DbSet<ConsecutivoEnvio> ConsecutivosEnvio => Set<ConsecutivoEnvio>();
    public DbSet<ParametrosCotizacion> ParametrosCotizacion => Set<ParametrosCotizacion>();
    public DbSet<RangoValorDeclarado> RangosValorDeclarado => Set<RangoValorDeclarado>();

    protected override void OnModelCreating(ModelBuilder constructor)
    {
        constructor.ApplyConfiguration(new UsuarioConfiguracion());
        constructor.ApplyConfiguration(new CiudadConfiguracion());
        constructor.ApplyConfiguration(new EnvioConfiguracion());
        constructor.ApplyConfiguration(new CostoEnvioConfiguracion());
        constructor.ApplyConfiguration(new ConsecutivoEnvioConfiguracion());
        constructor.ApplyConfiguration(new ParametrosCotizacionConfiguracion());
        constructor.ApplyConfiguration(new RangoValorDeclaradoConfiguracion());
    }
}
