using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Migrations.Operations;
using Microsoft.EntityFrameworkCore.Migrations.Operations.Builders;

#nullable disable

namespace MS.InterLogistico.backend.Infraestructura.Persistencia.Migraciones
{
    /// <inheritdoc />
    public partial class SepararCostosEnvios : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder constructor)
        {
            // Detener la migracion antes de cambiar datos si existe un cobro historico incompleto.
            constructor.Sql("""
                EXEC(N'IF EXISTS (SELECT 1 FROM [Envios] WHERE
                    ([Liquidacion_PesoBase] IS NOT NULL OR [Liquidacion_TarifaBase] IS NOT NULL OR [Liquidacion_ValorKilogramoAdicional] IS NOT NULL OR [Liquidacion_ValorBruto] IS NOT NULL OR [Liquidacion_PorcentajeRecargo] IS NOT NULL OR [Liquidacion_CargoValorDeclarado] IS NOT NULL OR [Liquidacion_Subtotal] IS NOT NULL OR [Liquidacion_PorcentajeIva] IS NOT NULL OR [Liquidacion_Iva] IS NOT NULL OR [Liquidacion_Total] IS NOT NULL) AND
                    ([Liquidacion_PesoBase] IS NULL OR [Liquidacion_TarifaBase] IS NULL OR [Liquidacion_ValorKilogramoAdicional] IS NULL OR [Liquidacion_ValorBruto] IS NULL OR [Liquidacion_PorcentajeRecargo] IS NULL OR [Liquidacion_CargoValorDeclarado] IS NULL OR [Liquidacion_Subtotal] IS NULL OR [Liquidacion_PorcentajeIva] IS NULL OR [Liquidacion_Iva] IS NULL OR [Liquidacion_Total] IS NULL))
                    THROW 51001, N''Hay liquidaciones incompletas en Envios. Revise los datos antes de migrar.'', 1;');
                """);

            constructor.AddUniqueConstraint(
                name: "AK_Envios_Identificador_NumeroGuia",
                table: "Envios",
                columns: new[] { "Identificador", "NumeroGuia" });

            constructor.CreateTable(
                name: "CostosEnvios",
                columns: (ColumnsBuilder tabla) => new ColumnasCosto
                {
                    Identificador = tabla.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    NumeroGuia = tabla.Column<long>(type: "bigint", nullable: false),
                    PesoBase = tabla.Column<decimal>(type: "decimal(18,3)", precision: 18, scale: 3, nullable: false),
                    TarifaBase = tabla.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    ValorKilogramoAdicional = tabla.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    ValorBruto = tabla.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    PorcentajeRecargo = tabla.Column<decimal>(type: "decimal(9,6)", precision: 9, scale: 6, nullable: false),
                    CargoValorDeclarado = tabla.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    Subtotal = tabla.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    PorcentajeIva = tabla.Column<decimal>(type: "decimal(9,6)", precision: 9, scale: 6, nullable: false),
                    Iva = tabla.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    Total = tabla.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false)
                },
                constraints: (CreateTableBuilder<ColumnasCosto> tabla) =>
                {
                    tabla.PrimaryKey("PK_CostosEnvios", (ColumnasCosto columnas) => columnas.Identificador);
                    tabla.ForeignKey(
                        name: "FK_CostosEnvios_Envios_Identificador_NumeroGuia",
                        columns: (ColumnasCosto columnas) => new { columnas.Identificador, columnas.NumeroGuia },
                        principalTable: "Envios",
                        principalColumns: new[] { "Identificador", "NumeroGuia" },
                        onDelete: ReferentialAction.Restrict);
                });

            constructor.CreateIndex(
                name: "IX_CostosEnvios_Identificador_NumeroGuia",
                table: "CostosEnvios",
                columns: new[] { "Identificador", "NumeroGuia" },
                unique: true);

            constructor.CreateIndex(
                name: "IX_CostosEnvios_NumeroGuia",
                table: "CostosEnvios",
                column: "NumeroGuia",
                unique: true);

            // Copiar el cobro confirmado sin recalcular tarifas ni inventar valores para filas sin liquidacion.
            constructor.Sql("""
                EXEC(N'INSERT INTO [CostosEnvios] ([Identificador], [NumeroGuia], [PesoBase], [TarifaBase], [ValorKilogramoAdicional], [ValorBruto], [PorcentajeRecargo], [CargoValorDeclarado], [Subtotal], [PorcentajeIva], [Iva], [Total])
                    SELECT [Identificador], [NumeroGuia], [Liquidacion_PesoBase], [Liquidacion_TarifaBase], [Liquidacion_ValorKilogramoAdicional], [Liquidacion_ValorBruto], [Liquidacion_PorcentajeRecargo], [Liquidacion_CargoValorDeclarado], [Liquidacion_Subtotal], [Liquidacion_PorcentajeIva], [Liquidacion_Iva], [Liquidacion_Total]
                    FROM [Envios] WHERE [Liquidacion_Total] IS NOT NULL;');
                """);

            constructor.DropColumn(
                name: "Liquidacion_CargoValorDeclarado",
                table: "Envios");

            constructor.DropColumn(
                name: "Liquidacion_Iva",
                table: "Envios");

            constructor.DropColumn(
                name: "Liquidacion_PesoBase",
                table: "Envios");

            constructor.DropColumn(
                name: "Liquidacion_PorcentajeIva",
                table: "Envios");

            constructor.DropColumn(
                name: "Liquidacion_PorcentajeRecargo",
                table: "Envios");

            constructor.DropColumn(
                name: "Liquidacion_Subtotal",
                table: "Envios");

            constructor.DropColumn(
                name: "Liquidacion_TarifaBase",
                table: "Envios");

            constructor.DropColumn(
                name: "Liquidacion_Total",
                table: "Envios");

            constructor.DropColumn(
                name: "Liquidacion_ValorBruto",
                table: "Envios");

            constructor.DropColumn(
                name: "Liquidacion_ValorKilogramoAdicional",
                table: "Envios");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder constructor)
        {
            constructor.AddColumn<decimal>(
                name: "Liquidacion_CargoValorDeclarado",
                table: "Envios",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: true);

            constructor.AddColumn<decimal>(
                name: "Liquidacion_Iva",
                table: "Envios",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: true);

            constructor.AddColumn<decimal>(
                name: "Liquidacion_PesoBase",
                table: "Envios",
                type: "decimal(18,3)",
                precision: 18,
                scale: 3,
                nullable: true);

            constructor.AddColumn<decimal>(
                name: "Liquidacion_PorcentajeIva",
                table: "Envios",
                type: "decimal(9,6)",
                precision: 9,
                scale: 6,
                nullable: true);

            constructor.AddColumn<decimal>(
                name: "Liquidacion_PorcentajeRecargo",
                table: "Envios",
                type: "decimal(9,6)",
                precision: 9,
                scale: 6,
                nullable: true);

            constructor.AddColumn<decimal>(
                name: "Liquidacion_Subtotal",
                table: "Envios",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: true);

            constructor.AddColumn<decimal>(
                name: "Liquidacion_TarifaBase",
                table: "Envios",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: true);

            constructor.AddColumn<decimal>(
                name: "Liquidacion_Total",
                table: "Envios",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: true);

            constructor.AddColumn<decimal>(
                name: "Liquidacion_ValorBruto",
                table: "Envios",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: true);

            constructor.AddColumn<decimal>(
                name: "Liquidacion_ValorKilogramoAdicional",
                table: "Envios",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: true);

            constructor.Sql("""
                EXEC(N'UPDATE [e] SET [Liquidacion_PesoBase] = [c].[PesoBase],
                        [Liquidacion_TarifaBase] = [c].[TarifaBase],
                        [Liquidacion_ValorKilogramoAdicional] = [c].[ValorKilogramoAdicional],
                        [Liquidacion_ValorBruto] = [c].[ValorBruto],
                        [Liquidacion_PorcentajeRecargo] = [c].[PorcentajeRecargo],
                        [Liquidacion_CargoValorDeclarado] = [c].[CargoValorDeclarado],
                        [Liquidacion_Subtotal] = [c].[Subtotal],
                        [Liquidacion_PorcentajeIva] = [c].[PorcentajeIva],
                        [Liquidacion_Iva] = [c].[Iva],
                        [Liquidacion_Total] = [c].[Total]
                    FROM [Envios] AS [e] INNER JOIN [CostosEnvios] AS [c]
                        ON [e].[Identificador] = [c].[Identificador] AND [e].[NumeroGuia] = [c].[NumeroGuia];');
                """);

            constructor.DropTable(
                name: "CostosEnvios");

            constructor.DropUniqueConstraint(
                name: "AK_Envios_Identificador_NumeroGuia",
                table: "Envios");
        }

        private sealed class ColumnasCosto
        {
            public OperationBuilder<AddColumnOperation> Identificador { get; set; } = null!;
            public OperationBuilder<AddColumnOperation> NumeroGuia { get; set; } = null!;
            public OperationBuilder<AddColumnOperation> PesoBase { get; set; } = null!;
            public OperationBuilder<AddColumnOperation> TarifaBase { get; set; } = null!;
            public OperationBuilder<AddColumnOperation> ValorKilogramoAdicional { get; set; } = null!;
            public OperationBuilder<AddColumnOperation> ValorBruto { get; set; } = null!;
            public OperationBuilder<AddColumnOperation> PorcentajeRecargo { get; set; } = null!;
            public OperationBuilder<AddColumnOperation> CargoValorDeclarado { get; set; } = null!;
            public OperationBuilder<AddColumnOperation> Subtotal { get; set; } = null!;
            public OperationBuilder<AddColumnOperation> PorcentajeIva { get; set; } = null!;
            public OperationBuilder<AddColumnOperation> Iva { get; set; } = null!;
            public OperationBuilder<AddColumnOperation> Total { get; set; } = null!;
        }
    }
}
