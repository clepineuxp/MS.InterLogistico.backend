using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Migrations.Operations;
using Microsoft.EntityFrameworkCore.Migrations.Operations.Builders;

#nullable disable

namespace MS.InterLogistico.backend.Infraestructura.Persistencia.Migraciones
{
    /// <inheritdoc />
    public partial class RegistrarEnviosYCiudades : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder constructor)
        {
            constructor.CreateTable(
                name: "ConsecutivosEnvio",
                columns: (ColumnsBuilder tabla) => new ColumnasConsecutivo
                {
                    Identificador = tabla.Column<int>(type: "int", nullable: false),
                    UltimoNumero = tabla.Column<long>(type: "bigint", nullable: false)
                },
                constraints: (CreateTableBuilder<ColumnasConsecutivo> tabla) =>
                    tabla.PrimaryKey("PK_ConsecutivosEnvio", (ColumnasConsecutivo columnas) => columnas.Identificador));
            constructor.InsertData("ConsecutivosEnvio", new[] { "Identificador", "UltimoNumero" }, new object[] { 1, 1000000L });

            constructor.CreateTable(
                name: "Ciudades",
                columns: (ColumnsBuilder tabla) => new ColumnasCiudad
                {
                    Codigo = tabla.Column<string>(type: "varchar(5)", unicode: false, maxLength: 5, nullable: false),
                    Nombre = tabla.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Departamento = tabla.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: (CreateTableBuilder<ColumnasCiudad> tabla) =>
                {
                    tabla.PrimaryKey("PK_Ciudades", (ColumnasCiudad columnas) => columnas.Codigo);
                });

            constructor.CreateTable(
                name: "Envios",
                columns: (ColumnsBuilder tabla) => new ColumnasEnvio
                {
                    Identificador = tabla.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    NumeroGuia = tabla.Column<long>(type: "bigint", nullable: false),
                    Liquidacion_CargoValorDeclarado = tabla.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),
                    Liquidacion_Iva = tabla.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),
                    Liquidacion_PesoBase = tabla.Column<decimal>(type: "decimal(18,3)", precision: 18, scale: 3, nullable: true),
                    Liquidacion_PorcentajeIva = tabla.Column<decimal>(type: "decimal(9,6)", precision: 9, scale: 6, nullable: true),
                    Liquidacion_PorcentajeRecargo = tabla.Column<decimal>(type: "decimal(9,6)", precision: 9, scale: 6, nullable: true),
                    Liquidacion_Subtotal = tabla.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),
                    Liquidacion_TarifaBase = tabla.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),
                    Liquidacion_Total = tabla.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),
                    Liquidacion_ValorBruto = tabla.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),
                    Liquidacion_ValorKilogramoAdicional = tabla.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),
                    OperadorIdentificador = tabla.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    FechaRegistroUtc = tabla.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    Remitente_TipoDocumento = tabla.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    Remitente_NumeroDocumento = tabla.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    Remitente_PrimerNombre = tabla.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    Remitente_SegundoNombre = tabla.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    Remitente_PrimerApellido = tabla.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    Remitente_SegundoApellido = tabla.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    Remitente_CodigoCiudad = tabla.Column<string>(type: "varchar(5)", unicode: false, maxLength: 5, nullable: false),
                    Remitente_Direccion = tabla.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Remitente_Telefono = tabla.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Destinatario_TipoDocumento = tabla.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    Destinatario_NumeroDocumento = tabla.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    Destinatario_PrimerNombre = tabla.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    Destinatario_SegundoNombre = tabla.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    Destinatario_PrimerApellido = tabla.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    Destinatario_SegundoApellido = tabla.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    Destinatario_CodigoCiudad = tabla.Column<string>(type: "varchar(5)", unicode: false, maxLength: 5, nullable: false),
                    Destinatario_Direccion = tabla.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Destinatario_Telefono = tabla.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Peso = tabla.Column<decimal>(type: "decimal(18,3)", precision: 18, scale: 3, nullable: false),
                    Largo = tabla.Column<decimal>(type: "decimal(18,3)", precision: 18, scale: 3, nullable: false),
                    Ancho = tabla.Column<decimal>(type: "decimal(18,3)", precision: 18, scale: 3, nullable: false),
                    Alto = tabla.Column<decimal>(type: "decimal(18,3)", precision: 18, scale: 3, nullable: false),
                    Volumen = tabla.Column<decimal>(type: "decimal(18,9)", precision: 18, scale: 9, nullable: false),
                    ValorDeclarado = tabla.Column<decimal>(type: "decimal(18,0)", precision: 18, scale: 0, nullable: false)
                },
                constraints: (CreateTableBuilder<ColumnasEnvio> tabla) =>
                {
                    tabla.PrimaryKey("PK_Envios", (ColumnasEnvio columnas) => columnas.Identificador);
                    tabla.CheckConstraint("CK_Envios_PaquetePositivo", "[Peso] > 0 AND [Largo] > 0 AND [Ancho] > 0 AND [Alto] > 0 AND [Volumen] > 0 AND [ValorDeclarado] > 0");
                    tabla.ForeignKey(
                        name: "FK_Envios_Ciudades_Destinatario_CodigoCiudad",
                        column: (ColumnasEnvio columnas) => columnas.Destinatario_CodigoCiudad,
                        principalTable: "Ciudades",
                        principalColumn: "Codigo",
                        onDelete: ReferentialAction.Restrict);
                    tabla.ForeignKey(
                        name: "FK_Envios_Ciudades_Remitente_CodigoCiudad",
                        column: (ColumnasEnvio columnas) => columnas.Remitente_CodigoCiudad,
                        principalTable: "Ciudades",
                        principalColumn: "Codigo",
                        onDelete: ReferentialAction.Restrict);
                    tabla.ForeignKey(
                        name: "FK_Envios_Usuarios_OperadorIdentificador",
                        column: (ColumnasEnvio columnas) => columnas.OperadorIdentificador,
                        principalTable: "Usuarios",
                        principalColumn: "Identificador",
                        onDelete: ReferentialAction.Restrict);
                });

            constructor.CreateIndex(name: "IX_Envios_NumeroGuia", table: "Envios", column: "NumeroGuia", unique: true);

            constructor.CreateIndex(
                name: "IX_Envios_Destinatario_CodigoCiudad",
                table: "Envios",
                column: "Destinatario_CodigoCiudad");

            constructor.CreateIndex(
                name: "IX_Envios_OperadorIdentificador",
                table: "Envios",
                column: "OperadorIdentificador");

            constructor.CreateIndex(
                name: "IX_Envios_Remitente_CodigoCiudad",
                table: "Envios",
                column: "Remitente_CodigoCiudad");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder constructor)
        {
            constructor.DropTable(
                name: "Envios");

            constructor.DropTable(
                name: "Ciudades");
            constructor.DropTable(name: "ConsecutivosEnvio");
        }

        private sealed class ColumnasConsecutivo
        {
            public OperationBuilder<AddColumnOperation> Identificador { get; set; } = null!;
            public OperationBuilder<AddColumnOperation> UltimoNumero { get; set; } = null!;
        }

        private sealed class ColumnasCiudad
        {
            public OperationBuilder<AddColumnOperation> Codigo { get; set; } = null!;
            public OperationBuilder<AddColumnOperation> Nombre { get; set; } = null!;
            public OperationBuilder<AddColumnOperation> Departamento { get; set; } = null!;
        }

        private sealed class ColumnasEnvio
        {
            public OperationBuilder<AddColumnOperation> Identificador { get; set; } = null!;
            public OperationBuilder<AddColumnOperation> NumeroGuia { get; set; } = null!;
            public OperationBuilder<AddColumnOperation> Liquidacion_CargoValorDeclarado { get; set; } = null!;
            public OperationBuilder<AddColumnOperation> Liquidacion_Iva { get; set; } = null!;
            public OperationBuilder<AddColumnOperation> Liquidacion_PesoBase { get; set; } = null!;
            public OperationBuilder<AddColumnOperation> Liquidacion_PorcentajeIva { get; set; } = null!;
            public OperationBuilder<AddColumnOperation> Liquidacion_PorcentajeRecargo { get; set; } = null!;
            public OperationBuilder<AddColumnOperation> Liquidacion_Subtotal { get; set; } = null!;
            public OperationBuilder<AddColumnOperation> Liquidacion_TarifaBase { get; set; } = null!;
            public OperationBuilder<AddColumnOperation> Liquidacion_Total { get; set; } = null!;
            public OperationBuilder<AddColumnOperation> Liquidacion_ValorBruto { get; set; } = null!;
            public OperationBuilder<AddColumnOperation> Liquidacion_ValorKilogramoAdicional { get; set; } = null!;
            public OperationBuilder<AddColumnOperation> OperadorIdentificador { get; set; } = null!;
            public OperationBuilder<AddColumnOperation> FechaRegistroUtc { get; set; } = null!;
            public OperationBuilder<AddColumnOperation> Remitente_TipoDocumento { get; set; } = null!;
            public OperationBuilder<AddColumnOperation> Remitente_NumeroDocumento { get; set; } = null!;
            public OperationBuilder<AddColumnOperation> Remitente_PrimerNombre { get; set; } = null!;
            public OperationBuilder<AddColumnOperation> Remitente_SegundoNombre { get; set; } = null!;
            public OperationBuilder<AddColumnOperation> Remitente_PrimerApellido { get; set; } = null!;
            public OperationBuilder<AddColumnOperation> Remitente_SegundoApellido { get; set; } = null!;
            public OperationBuilder<AddColumnOperation> Remitente_CodigoCiudad { get; set; } = null!;
            public OperationBuilder<AddColumnOperation> Remitente_Direccion { get; set; } = null!;
            public OperationBuilder<AddColumnOperation> Remitente_Telefono { get; set; } = null!;
            public OperationBuilder<AddColumnOperation> Destinatario_TipoDocumento { get; set; } = null!;
            public OperationBuilder<AddColumnOperation> Destinatario_NumeroDocumento { get; set; } = null!;
            public OperationBuilder<AddColumnOperation> Destinatario_PrimerNombre { get; set; } = null!;
            public OperationBuilder<AddColumnOperation> Destinatario_SegundoNombre { get; set; } = null!;
            public OperationBuilder<AddColumnOperation> Destinatario_PrimerApellido { get; set; } = null!;
            public OperationBuilder<AddColumnOperation> Destinatario_SegundoApellido { get; set; } = null!;
            public OperationBuilder<AddColumnOperation> Destinatario_CodigoCiudad { get; set; } = null!;
            public OperationBuilder<AddColumnOperation> Destinatario_Direccion { get; set; } = null!;
            public OperationBuilder<AddColumnOperation> Destinatario_Telefono { get; set; } = null!;
            public OperationBuilder<AddColumnOperation> Peso { get; set; } = null!;
            public OperationBuilder<AddColumnOperation> Largo { get; set; } = null!;
            public OperationBuilder<AddColumnOperation> Ancho { get; set; } = null!;
            public OperationBuilder<AddColumnOperation> Alto { get; set; } = null!;
            public OperationBuilder<AddColumnOperation> Volumen { get; set; } = null!;
            public OperationBuilder<AddColumnOperation> ValorDeclarado { get; set; } = null!;
        }
    }
}
