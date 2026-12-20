using Microsoft.EntityFrameworkCore;
using MS.InterLogistico.backend.Dominio.Entidades;
using MS.InterLogistico.backend.Infraestructura.Persistencia.Configuraciones;

namespace MS.InterLogistico.backend.Infraestructura.Persistencia;

public sealed class ContextoBaseDatos(DbContextOptions<ContextoBaseDatos> opciones) : DbContext(opciones)
{
    public DbSet<Usuario> Usuarios => Set<Usuario>();

    protected override void OnModelCreating(ModelBuilder constructor)
    {
        constructor.ApplyConfiguration(new UsuarioConfiguracion());
    }
}
