using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MS.InterLogistico.backend.Infraestructura.Persistencia.Migraciones
{
    /// <inheritdoc />
    public partial class AgregarFactorVolumetrico : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder constructor)
        {
            constructor.AddColumn<decimal>(
                name: "FactorVolumetrico",
                table: "ParametrosCotizacion",
                type: "decimal(18,3)",
                precision: 18,
                scale: 3,
                nullable: false,
                defaultValue: 6000m);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder constructor)
        {
            constructor.DropColumn(
                name: "FactorVolumetrico",
                table: "ParametrosCotizacion");
        }
    }
}
