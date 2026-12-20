using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MS.InterLogistico.backend.Dominio.Entidades;

namespace MS.InterLogistico.backend.Infraestructura.Persistencia.Configuraciones;

public sealed class ConsecutivoEnvioConfiguracion : IEntityTypeConfiguration<ConsecutivoEnvio>
{
    public void Configure(EntityTypeBuilder<ConsecutivoEnvio> constructor)
    {
        constructor.ToTable("ConsecutivosEnvio");
        constructor.HasKey((ConsecutivoEnvio consecutivo) => consecutivo.Identificador);
        constructor.Property((ConsecutivoEnvio consecutivo) => consecutivo.Identificador).ValueGeneratedNever();
        constructor.Property((ConsecutivoEnvio consecutivo) => consecutivo.UltimoNumero).IsRequired();
    }
}
