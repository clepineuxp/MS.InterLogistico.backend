using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MS.InterLogistico.backend.Infraestructura.Persistencia.Migraciones;

public partial class CompatibilizarGuiasYCobros : Migration
{
    protected override void Up(MigrationBuilder constructor)
    {
        // Compatibilidad para bases que aplicaron la version previa de la migracion de Envios.
        constructor.Sql("""
            IF COL_LENGTH(N'Envios', N'NumeroGuia') IS NULL
            BEGIN
                ALTER TABLE [Envios] ADD [NumeroGuia] bigint NULL;
                EXEC(N';WITH [Ordenados] AS (
                    SELECT [Identificador], 1000000 + ROW_NUMBER() OVER (ORDER BY [FechaRegistroUtc], [Identificador]) AS [Numero]
                    FROM [Envios]
                ) UPDATE [e] SET [NumeroGuia] = [o].[Numero]
                  FROM [Envios] AS [e] INNER JOIN [Ordenados] AS [o] ON [e].[Identificador] = [o].[Identificador];');
                EXEC(N'ALTER TABLE [Envios] ALTER COLUMN [NumeroGuia] bigint NOT NULL;');
            END;
            IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [name] = N'IX_Envios_NumeroGuia' AND [object_id] = OBJECT_ID(N'Envios'))
                EXEC(N'CREATE UNIQUE INDEX [IX_Envios_NumeroGuia] ON [Envios] ([NumeroGuia]);');
            IF OBJECT_ID(N'ConsecutivosEnvio', N'U') IS NULL
                CREATE TABLE [ConsecutivosEnvio] ([Identificador] int NOT NULL PRIMARY KEY, [UltimoNumero] bigint NOT NULL);
            EXEC(N'IF NOT EXISTS (SELECT 1 FROM [ConsecutivosEnvio] WHERE [Identificador] = 1)
                INSERT INTO [ConsecutivosEnvio] ([Identificador], [UltimoNumero]) SELECT 1, COALESCE(MAX([NumeroGuia]), 1000000) FROM [Envios];
                UPDATE [ConsecutivosEnvio] SET [UltimoNumero] = (SELECT MAX([NumeroGuia]) FROM [Envios])
                WHERE [Identificador] = 1 AND [UltimoNumero] < (SELECT MAX([NumeroGuia]) FROM [Envios]);');
            IF COL_LENGTH(N'Envios', N'Liquidacion_CargoValorDeclarado') IS NULL
                ALTER TABLE [Envios] ADD [Liquidacion_CargoValorDeclarado] decimal(18,2) NULL;
            IF COL_LENGTH(N'Envios', N'Liquidacion_Iva') IS NULL
                ALTER TABLE [Envios] ADD [Liquidacion_Iva] decimal(18,2) NULL;
            IF COL_LENGTH(N'Envios', N'Liquidacion_PesoBase') IS NULL
                ALTER TABLE [Envios] ADD [Liquidacion_PesoBase] decimal(18,3) NULL;
            IF COL_LENGTH(N'Envios', N'Liquidacion_PorcentajeIva') IS NULL
                ALTER TABLE [Envios] ADD [Liquidacion_PorcentajeIva] decimal(9,6) NULL;
            IF COL_LENGTH(N'Envios', N'Liquidacion_PorcentajeRecargo') IS NULL
                ALTER TABLE [Envios] ADD [Liquidacion_PorcentajeRecargo] decimal(9,6) NULL;
            IF COL_LENGTH(N'Envios', N'Liquidacion_Subtotal') IS NULL
                ALTER TABLE [Envios] ADD [Liquidacion_Subtotal] decimal(18,2) NULL;
            IF COL_LENGTH(N'Envios', N'Liquidacion_TarifaBase') IS NULL
                ALTER TABLE [Envios] ADD [Liquidacion_TarifaBase] decimal(18,2) NULL;
            IF COL_LENGTH(N'Envios', N'Liquidacion_Total') IS NULL
                ALTER TABLE [Envios] ADD [Liquidacion_Total] decimal(18,2) NULL;
            IF COL_LENGTH(N'Envios', N'Liquidacion_ValorBruto') IS NULL
                ALTER TABLE [Envios] ADD [Liquidacion_ValorBruto] decimal(18,2) NULL;
            IF COL_LENGTH(N'Envios', N'Liquidacion_ValorKilogramoAdicional') IS NULL
                ALTER TABLE [Envios] ADD [Liquidacion_ValorKilogramoAdicional] decimal(18,2) NULL;
            """);
    }

    protected override void Down(MigrationBuilder constructor)
    {
        // El esquema pertenece a RegistrarEnviosYCiudades; su Down elimina estas tablas.
    }
}
