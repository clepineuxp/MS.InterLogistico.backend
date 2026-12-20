using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Migrations.Operations;
using MS.InterLogistico.backend.Infraestructura.Persistencia;
using MS.InterLogistico.backend.Infraestructura.Persistencia.Migraciones;

namespace Tests.Infraestructura;

public sealed class MigracionesPruebas
{
    [Fact]
    public void Migracion_CreaUsuariosConRestriccionUnicaYPermiteRevertirElEsquema()
    {
        CrearUsuarios migracion = new();
        CreateTableOperation tabla = Assert.IsType<CreateTableOperation>(migracion.UpOperations[0]);
        Assert.Equal("Usuarios", tabla.Name);
        Assert.Equal(7, tabla.Columns.Count);
        Assert.Equal("Identificador", Assert.Single(tabla.PrimaryKey!.Columns));
        CreateIndexOperation indice = Assert.IsType<CreateIndexOperation>(migracion.UpOperations[1]);
        Assert.True(indice.IsUnique);
        Assert.Equal("NombreUsuarioNormalizado", Assert.Single(indice.Columns));
        Assert.Equal("Usuarios", Assert.IsType<DropTableOperation>(Assert.Single(migracion.DownOperations)).Name);
        Assert.Single(migracion.TargetModel.GetEntityTypes());

        using ContextoBaseDatos contexto = new(new DbContextOptionsBuilder<ContextoBaseDatos>()
            .UseSqlServer("Server=localhost;Database=PruebaTecnica;Integrated Security=true").Options);
        IMigrationsAssembly ensamblado = contexto.GetService<IMigrationsAssembly>();
        Assert.Equal(6, ensamblado.Migrations.Count);
        Assert.Equal(9, ensamblado.ModelSnapshot!.Model.GetEntityTypes().Count());
        AgregarParametrosCotizacion cotizacion = new();
        Assert.IsType<SqlOperation>(cotizacion.UpOperations[0]);
        Assert.Equal(2, cotizacion.DownOperations.Count);
        Assert.Equal(3, cotizacion.TargetModel.GetEntityTypes().Count());
    }
}
