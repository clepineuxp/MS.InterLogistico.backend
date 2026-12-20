using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MS.InterLogistico.backend.Dominio.Entidades;

namespace MS.InterLogistico.backend.Infraestructura.Persistencia.Configuraciones;

public sealed class CiudadConfiguracion : IEntityTypeConfiguration<Ciudad>
{
    public void Configure(EntityTypeBuilder<Ciudad> constructor)
    {
        constructor.ToTable("Ciudades");
        constructor.HasKey((Ciudad ciudad) => ciudad.Codigo);
        constructor.Property((Ciudad ciudad) => ciudad.Codigo).HasMaxLength(5).IsUnicode(false).ValueGeneratedNever();
        constructor.Property((Ciudad ciudad) => ciudad.Nombre).HasMaxLength(100).IsRequired();
        constructor.Property((Ciudad ciudad) => ciudad.Departamento).HasMaxLength(100).IsRequired();
    }
}
