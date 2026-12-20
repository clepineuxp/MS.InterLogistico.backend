using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MS.InterLogistico.backend.Dominio.Entidades;

namespace MS.InterLogistico.backend.Infraestructura.Persistencia.Configuraciones;

public sealed class CostoEnvioConfiguracion : IEntityTypeConfiguration<CostoEnvio>
{
    public void Configure(EntityTypeBuilder<CostoEnvio> constructor)
    {
        constructor.ToTable("CostosEnvios");
        constructor.HasKey((CostoEnvio costo) => costo.Identificador);
        constructor.Property((CostoEnvio costo) => costo.Identificador).ValueGeneratedNever();
        constructor.Property((CostoEnvio costo) => costo.NumeroGuia).ValueGeneratedNever();
        constructor.HasIndex((CostoEnvio costo) => costo.NumeroGuia).IsUnique();
        constructor.Property((CostoEnvio costo) => costo.PesoBase).HasPrecision(18, 3);
        constructor.Property((CostoEnvio costo) => costo.TarifaBase).HasPrecision(18, 2);
        constructor.Property((CostoEnvio costo) => costo.ValorKilogramoAdicional).HasPrecision(18, 2);
        constructor.Property((CostoEnvio costo) => costo.ValorBruto).HasPrecision(18, 2);
        constructor.Property((CostoEnvio costo) => costo.PorcentajeRecargo).HasPrecision(9, 6);
        constructor.Property((CostoEnvio costo) => costo.CargoValorDeclarado).HasPrecision(18, 2);
        constructor.Property((CostoEnvio costo) => costo.Subtotal).HasPrecision(18, 2);
        constructor.Property((CostoEnvio costo) => costo.PorcentajeIva).HasPrecision(9, 6);
        constructor.Property((CostoEnvio costo) => costo.Iva).HasPrecision(18, 2);
        constructor.Property((CostoEnvio costo) => costo.Total).HasPrecision(18, 2);
    }
}
