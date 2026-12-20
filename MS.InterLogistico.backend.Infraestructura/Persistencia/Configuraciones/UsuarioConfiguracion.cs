using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MS.InterLogistico.backend.Dominio.Entidades;

namespace MS.InterLogistico.backend.Infraestructura.Persistencia.Configuraciones;

public sealed class UsuarioConfiguracion : IEntityTypeConfiguration<Usuario>
{
    public void Configure(EntityTypeBuilder<Usuario> constructor)
    {
        constructor.ToTable("Usuarios");
        constructor.HasKey((Usuario usuario) => usuario.Identificador);
        constructor.Property((Usuario usuario) => usuario.Identificador).ValueGeneratedNever();
        constructor.Property((Usuario usuario) => usuario.NombreUsuario).HasMaxLength(100).IsRequired();
        constructor.Property((Usuario usuario) => usuario.NombreUsuarioNormalizado).HasMaxLength(100).IsRequired();
        constructor.Property((Usuario usuario) => usuario.HashContrasena).HasMaxLength(512).IsRequired();
        constructor.Property((Usuario usuario) => usuario.Rol).HasConversion<string>().HasMaxLength(30).IsRequired();
        constructor.Property((Usuario usuario) => usuario.Activo).IsRequired();
        constructor.Property((Usuario usuario) => usuario.FechaCreacionUtc).IsRequired();
        constructor.HasIndex((Usuario usuario) => usuario.NombreUsuarioNormalizado).IsUnique();
    }
}
