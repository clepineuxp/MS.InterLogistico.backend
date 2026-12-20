using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Migrations.Operations;

#nullable disable

namespace MS.InterLogistico.backend.Infraestructura.Persistencia.Migraciones
{
    /// <inheritdoc />
    public partial class CrearUsuarios : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder constructorMigracion)
        {
            CreateTableOperation tabla = new()
            {
                Name = "Usuarios",
                PrimaryKey = new AddPrimaryKeyOperation
                {
                    Name = "PK_Usuarios",
                    Table = "Usuarios",
                    Columns = ["Identificador"]
                },
                Columns =
                {
                    new AddColumnOperation { Table = "Usuarios", Name = "Identificador", ClrType = typeof(Guid), ColumnType = "uniqueidentifier", IsNullable = false },
                    new AddColumnOperation { Table = "Usuarios", Name = "NombreUsuario", ClrType = typeof(string), ColumnType = "nvarchar(100)", MaxLength = 100, IsNullable = false },
                    new AddColumnOperation { Table = "Usuarios", Name = "NombreUsuarioNormalizado", ClrType = typeof(string), ColumnType = "nvarchar(100)", MaxLength = 100, IsNullable = false },
                    new AddColumnOperation { Table = "Usuarios", Name = "HashContrasena", ClrType = typeof(string), ColumnType = "nvarchar(512)", MaxLength = 512, IsNullable = false },
                    new AddColumnOperation { Table = "Usuarios", Name = "Rol", ClrType = typeof(string), ColumnType = "nvarchar(30)", MaxLength = 30, IsNullable = false },
                    new AddColumnOperation { Table = "Usuarios", Name = "Activo", ClrType = typeof(bool), ColumnType = "bit", IsNullable = false },
                    new AddColumnOperation { Table = "Usuarios", Name = "FechaCreacionUtc", ClrType = typeof(DateTimeOffset), ColumnType = "datetimeoffset", IsNullable = false }
                }
            };
            constructorMigracion.Operations.Add(tabla);
            constructorMigracion.CreateIndex(
                name: "IX_Usuarios_NombreUsuarioNormalizado",
                table: "Usuarios",
                column: "NombreUsuarioNormalizado",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder constructorMigracion)
        {
            constructorMigracion.DropTable(
                name: "Usuarios");
        }
    }
}
