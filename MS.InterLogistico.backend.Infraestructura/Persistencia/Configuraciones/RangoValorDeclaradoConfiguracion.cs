using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MS.InterLogistico.backend.Dominio.Entidades;

namespace MS.InterLogistico.backend.Infraestructura.Persistencia.Configuraciones;

public sealed class RangoValorDeclaradoConfiguracion : IEntityTypeConfiguration<RangoValorDeclarado>
{
    public void Configure(EntityTypeBuilder<RangoValorDeclarado> constructor)
    {
        constructor.ToTable("RangosValorDeclarado");
        constructor.HasKey((RangoValorDeclarado rango) => rango.Identificador);
        constructor.Property((RangoValorDeclarado rango) => rango.Identificador).ValueGeneratedNever();
        constructor.Property((RangoValorDeclarado rango) => rango.DesdeExclusivo).HasPrecision(18, 2);
        constructor.Property((RangoValorDeclarado rango) => rango.HastaIncluido).HasPrecision(18, 2);
        constructor.Property((RangoValorDeclarado rango) => rango.Porcentaje).HasPrecision(7, 6);
    }
}
