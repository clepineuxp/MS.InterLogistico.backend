using Microsoft.EntityFrameworkCore.Migrations;

namespace MS.InterLogistico.backend.Infraestructura.Persistencia.Migraciones;

public partial class AgregarParametrosCotizacion : Migration
{
    protected override void Up(MigrationBuilder constructorMigracion)
    {
        constructorMigracion.Sql("""
            CREATE TABLE [ParametrosCotizacion] (
                [Identificador] int NOT NULL,
                [TarifaBase] decimal(18,2) NOT NULL,
                [PesoBase] decimal(18,3) NOT NULL,
                [ValorKilogramoAdicional] decimal(18,2) NOT NULL,
                [ValorDeclaradoMaximo] decimal(18,2) NOT NULL,
                [VolumenMaximo] decimal(18,6) NOT NULL,
                [TasaIva] decimal(7,6) NOT NULL,
                CONSTRAINT [PK_ParametrosCotizacion] PRIMARY KEY ([Identificador])
            );
            CREATE TABLE [RangosValorDeclarado] (
                [Identificador] int NOT NULL,
                [ParametrosCotizacionIdentificador] int NOT NULL,
                [DesdeExclusivo] decimal(18,2) NOT NULL,
                [HastaIncluido] decimal(18,2) NOT NULL,
                [Porcentaje] decimal(7,6) NOT NULL,
                CONSTRAINT [PK_RangosValorDeclarado] PRIMARY KEY ([Identificador]),
                CONSTRAINT [FK_RangosValorDeclarado_ParametrosCotizacion_ParametrosCotizacionIdentificador]
                    FOREIGN KEY ([ParametrosCotizacionIdentificador]) REFERENCES [ParametrosCotizacion] ([Identificador]) ON DELETE CASCADE
            );
            """);
        constructorMigracion.CreateIndex("IX_RangosValorDeclarado_ParametrosCotizacionIdentificador",
            "RangosValorDeclarado", "ParametrosCotizacionIdentificador");
    }

    protected override void Down(MigrationBuilder constructorMigracion)
    {
        constructorMigracion.DropTable("RangosValorDeclarado");
        constructorMigracion.DropTable("ParametrosCotizacion");
    }
}
