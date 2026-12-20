using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MS.InterLogistico.backend.Dominio.Common;
using MS.InterLogistico.backend.Dominio.Entidades;

namespace MS.InterLogistico.backend.Infraestructura.Persistencia.Configuraciones;

public sealed class EnvioConfiguracion : IEntityTypeConfiguration<Envio>
{
    public void Configure(EntityTypeBuilder<Envio> constructor)
    {
        constructor.ToTable("Envios", (TableBuilder<Envio> tabla) =>
            tabla.HasCheckConstraint("CK_Envios_PaquetePositivo",
                "[Peso] > 0 AND [Largo] > 0 AND [Ancho] > 0 AND [Alto] > 0 AND [Volumen] > 0 AND [ValorDeclarado] > 0"));
        constructor.HasKey((Envio envio) => envio.Identificador);
        constructor.Property((Envio envio) => envio.Identificador).ValueGeneratedNever();
        constructor.Property((Envio envio) => envio.NumeroGuia).ValueGeneratedNever();
        constructor.HasIndex((Envio envio) => envio.NumeroGuia).IsUnique();
        constructor.Property((Envio envio) => envio.FechaRegistroUtc).IsRequired();
        constructor.Property((Envio envio) => envio.Peso).HasPrecision(18, 3);
        constructor.Property((Envio envio) => envio.Largo).HasPrecision(18, 3);
        constructor.Property((Envio envio) => envio.Ancho).HasPrecision(18, 3);
        constructor.Property((Envio envio) => envio.Alto).HasPrecision(18, 3);
        constructor.Property((Envio envio) => envio.Volumen).HasPrecision(18, 9);
        constructor.Property((Envio envio) => envio.ValorDeclarado).HasPrecision(18, 0);
        constructor.HasOne<Usuario>().WithMany().HasForeignKey((Envio envio) => envio.OperadorIdentificador)
            .OnDelete(DeleteBehavior.Restrict);
        constructor.OwnsOne((Envio envio) => envio.Remitente, ConfigurarContacto);
        constructor.OwnsOne((Envio envio) => envio.Destinatario, ConfigurarContacto);
        constructor.Navigation((Envio envio) => envio.Remitente).IsRequired();
        constructor.Navigation((Envio envio) => envio.Destinatario).IsRequired();
        constructor.OwnsOne((Envio envio) => envio.Liquidacion, (OwnedNavigationBuilder<Envio, LiquidacionEnvio> cobro) =>
        {
            cobro.Property((LiquidacionEnvio liquidacion) => liquidacion.PesoBase).HasPrecision(18, 3);
            cobro.Property((LiquidacionEnvio liquidacion) => liquidacion.TarifaBase).HasPrecision(18, 2);
            cobro.Property((LiquidacionEnvio liquidacion) => liquidacion.ValorKilogramoAdicional).HasPrecision(18, 2);
            cobro.Property((LiquidacionEnvio liquidacion) => liquidacion.ValorBruto).HasPrecision(18, 2);
            cobro.Property((LiquidacionEnvio liquidacion) => liquidacion.PorcentajeRecargo).HasPrecision(9, 6);
            cobro.Property((LiquidacionEnvio liquidacion) => liquidacion.CargoValorDeclarado).HasPrecision(18, 2);
            cobro.Property((LiquidacionEnvio liquidacion) => liquidacion.Subtotal).HasPrecision(18, 2);
            cobro.Property((LiquidacionEnvio liquidacion) => liquidacion.PorcentajeIva).HasPrecision(9, 6);
            cobro.Property((LiquidacionEnvio liquidacion) => liquidacion.Iva).HasPrecision(18, 2);
            cobro.Property((LiquidacionEnvio liquidacion) => liquidacion.Total).HasPrecision(18, 2);
        });
    }

    private static void ConfigurarContacto(OwnedNavigationBuilder<Envio, ContactoEnvio> constructor)
    {
        constructor.Property((ContactoEnvio contacto) => contacto.TipoDocumento).HasConversion<string>().HasMaxLength(10).IsRequired();
        constructor.Property((ContactoEnvio contacto) => contacto.NumeroDocumento).HasMaxLength(30).IsRequired();
        constructor.Property((ContactoEnvio contacto) => contacto.PrimerNombre).HasMaxLength(60).IsRequired();
        constructor.Property((ContactoEnvio contacto) => contacto.SegundoNombre).HasMaxLength(60).IsRequired();
        constructor.Property((ContactoEnvio contacto) => contacto.PrimerApellido).HasMaxLength(60).IsRequired();
        constructor.Property((ContactoEnvio contacto) => contacto.SegundoApellido).HasMaxLength(60).IsRequired();
        constructor.Property((ContactoEnvio contacto) => contacto.CodigoCiudad).HasMaxLength(5).IsUnicode(false).IsRequired();
        constructor.Property((ContactoEnvio contacto) => contacto.Direccion).HasMaxLength(200).IsRequired();
        constructor.Property((ContactoEnvio contacto) => contacto.Telefono).HasMaxLength(20).IsRequired();
        constructor.HasOne<Ciudad>().WithMany().HasForeignKey((ContactoEnvio contacto) => contacto.CodigoCiudad)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
