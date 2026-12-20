using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MS.InterLogistico.backend.Dominio.Entidades;

namespace MS.InterLogistico.backend.Infraestructura.Persistencia.Configuraciones;

public sealed class ParametrosCotizacionConfiguracion : IEntityTypeConfiguration<ParametrosCotizacion>
{
    public void Configure(EntityTypeBuilder<ParametrosCotizacion> constructor)
    {
        constructor.ToTable("ParametrosCotizacion");
        constructor.HasKey((ParametrosCotizacion parametros) => parametros.Identificador);
        constructor.Property((ParametrosCotizacion parametros) => parametros.Identificador).ValueGeneratedNever();
        constructor.Property((ParametrosCotizacion parametros) => parametros.TarifaBase).HasPrecision(18, 2);
        constructor.Property((ParametrosCotizacion parametros) => parametros.PesoBase).HasPrecision(18, 3);
        constructor.Property((ParametrosCotizacion parametros) => parametros.ValorKilogramoAdicional).HasPrecision(18, 2);
        constructor.Property((ParametrosCotizacion parametros) => parametros.ValorDeclaradoMaximo).HasPrecision(18, 2);
        constructor.Property((ParametrosCotizacion parametros) => parametros.VolumenMaximo).HasPrecision(18, 6);
        constructor.Property((ParametrosCotizacion parametros) => parametros.TasaIva).HasPrecision(7, 6);
        constructor.Property((ParametrosCotizacion parametros) => parametros.FactorVolumetrico).HasPrecision(18, 3);
        constructor.HasMany((ParametrosCotizacion parametros) => parametros.Rangos).WithOne()
            .HasForeignKey((RangoValorDeclarado rango) => rango.ParametrosCotizacionIdentificador);
    }
}
