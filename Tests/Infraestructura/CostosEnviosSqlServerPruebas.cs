using System.Text.Json;
using System.Text.RegularExpressions;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using MS.InterLogistico.backend.Aplicacion.CasosDeUso;
using MS.InterLogistico.backend.Dominio.Dtos;
using MS.InterLogistico.backend.Dominio.Entidades;
using MS.InterLogistico.backend.Infraestructura.Persistencia;
using MS.InterLogistico.backend.Infraestructura.Persistencia.CargaInicial;
using MS.InterLogistico.backend.Infraestructura.Repositorios;
using Tests.Ayudantes;

namespace Tests.Infraestructura;

public sealed class CostosEnviosSqlServerPruebas
{
    private const string MigracionAnterior = "20261220170107_AgregarFactorVolumetrico";

    [SqlServerFact]
    public async Task Migrar_TransfiereTodosLosImportesSinRecalcularYPermiteReversionEIdempotencia()
    {
        await using ContextoBaseDatos contexto = CrearContexto();
        try
        {
            Guid operador = await Preparar(contexto);
            await contexto.Database.ExecuteSqlRawAsync("""
                UPDATE [ParametrosCotizacion] SET [TasaIva] = 0.1955;
                UPDATE [RangosValorDeclarado] SET [Porcentaje] = 0.012345 WHERE [Identificador] = 1;
                """);
            EnvioRegistradoDto primero = await CrearCaso(contexto).EjecutarAsync(DatosEnviosPruebas.Solicitud(), operador, CancellationToken.None);
            EnvioRegistradoDto segundo = await CrearCaso(contexto).EjecutarAsync(DatosEnviosPruebas.Solicitud(), operador, CancellationToken.None);
            contexto.ChangeTracker.Clear();
            string esperado = JsonSerializer.Serialize(await contexto.CostosEnvios.AsNoTracking()
                .OrderBy((CostoEnvio costo) => costo.NumeroGuia).ToArrayAsync());
            IMigrator migrador = contexto.GetService<IMigrator>();
            await migrador.MigrateAsync(MigracionAnterior);
            decimal totalAnterior = await contexto.Database.SqlQuery<decimal>($"SELECT [Liquidacion_Total] AS [Value] FROM [Envios] WHERE [NumeroGuia] = {primero.NumeroGuia}").SingleAsync();
            Assert.Equal(primero.Cobro.Total, totalAnterior);
            Assert.Equal(0, await contexto.Database.SqlQuery<int>($"SELECT COUNT(*) AS [Value] FROM sys.tables WHERE [name] = N'CostosEnvios'").SingleAsync());
            await migrador.MigrateAsync();
            contexto.ChangeTracker.Clear();
            Assert.Equal(esperado, JsonSerializer.Serialize(await contexto.CostosEnvios.AsNoTracking()
                .OrderBy((CostoEnvio costo) => costo.NumeroGuia).ToArrayAsync()));
            Assert.Equal(0, await contexto.Database.SqlQuery<int>($"SELECT COUNT(*) AS [Value] FROM sys.columns WHERE [object_id] = OBJECT_ID(N'Envios') AND [name] LIKE N'Liquidacion[_]%'").SingleAsync());
            Assert.Equal(new[] { primero.Identificador, segundo.Identificador }, await contexto.Envios
                .OrderBy((Envio envio) => envio.NumeroGuia).Select((Envio envio) => envio.Identificador).ToArrayAsync());
            Assert.Equal(1000002, (await contexto.ConsecutivosEnvio.SingleAsync()).UltimoNumero);
            Assert.All(await contexto.CostosEnvios.ToArrayAsync(), (CostoEnvio costo) =>
            {
                Assert.Equal(0.012345m, costo.PorcentajeRecargo);
                Assert.Equal(0.1955m, costo.PorcentajeIva);
                Assert.Equal(54461.64m, costo.Total);
            });
            // Reaplicar el SQL idempotente contra el esquema final no debe referenciar las columnas retiradas.
            string guion = migrador.GenerateScript(MigracionAnterior, options: MigrationsSqlGenerationOptions.Idempotent);
            await contexto.Database.OpenConnectionAsync();
            try
            {
                for (int repeticion = 0; repeticion < 2; repeticion++)
                {
                    foreach (string lote in Regex.Split(guion, @"^\s*GO\s*$", RegexOptions.Multiline | RegexOptions.IgnoreCase))
                    {
                        if (!string.IsNullOrWhiteSpace(lote)) { await contexto.Database.ExecuteSqlRawAsync(lote); }
                    }
                }
            }
            finally { await contexto.Database.CloseConnectionAsync(); }
            Assert.Equal(esperado, JsonSerializer.Serialize(await contexto.CostosEnvios.AsNoTracking()
                .OrderBy((CostoEnvio costo) => costo.NumeroGuia).ToArrayAsync()));
            Assert.False(contexto.Database.HasPendingModelChanges());
        }
        finally { await EliminarTemporal(contexto); }
    }

    [SqlServerFact]
    public async Task Migrar_NoDescartaUnaLiquidacionParcialNiLaCompletaConImportesInventados()
    {
        await using ContextoBaseDatos contexto = CrearContexto();
        try
        {
            Guid operador = await Preparar(contexto);
            EnvioRegistradoDto registro = await CrearCaso(contexto).EjecutarAsync(DatosEnviosPruebas.Solicitud(), operador, CancellationToken.None);
            contexto.ChangeTracker.Clear();
            IMigrator migrador = contexto.GetService<IMigrator>();
            await migrador.MigrateAsync(MigracionAnterior);
            await contexto.Database.ExecuteSqlRawAsync("UPDATE [Envios] SET [Liquidacion_Total] = NULL");
            SqlException error = await Assert.ThrowsAsync<SqlException>(() => migrador.MigrateAsync());
            Assert.Equal(51001, error.Number);
            Assert.Contains("liquidaciones incompletas", error.Message);
            Assert.Single(await contexto.Database.GetPendingMigrationsAsync());
            Assert.Equal(0, await contexto.Database.SqlQuery<int>($"SELECT COUNT(*) AS [Value] FROM sys.tables WHERE [name] = N'CostosEnvios'").SingleAsync());
            Assert.Equal(1, await contexto.Database.SqlQuery<int>($"SELECT COUNT(*) AS [Value] FROM [Envios] WHERE [Liquidacion_Total] IS NULL AND [Liquidacion_TarifaBase] = 45000").SingleAsync());
            await contexto.Database.ExecuteSqlInterpolatedAsync($"UPDATE [Envios] SET [Liquidacion_Total] = {registro.Cobro.Total}");
            await migrador.MigrateAsync();
            CostoEnvio costo = await contexto.CostosEnvios.SingleAsync();
            Assert.Equal(registro.Identificador, costo.Identificador);
            Assert.Equal(registro.NumeroGuia, costo.NumeroGuia);
            Assert.Equal(registro.Cobro.Total, costo.Total);
        }
        finally { await EliminarTemporal(contexto); }
    }

    [SqlServerFact]
    public async Task Registrar_ExigeIdentificadorYGuiaCoherentesYRevierteTodoSiFallaElCosto()
    {
        await using ContextoBaseDatos contexto = CrearContexto();
        try
        {
            Guid operador = await Preparar(contexto);
            EnvioRegistradoDto primero = await CrearCaso(contexto).EjecutarAsync(DatosEnviosPruebas.Solicitud(), operador, CancellationToken.None);
            contexto.ChangeTracker.Clear();
            CostoEnvio costo = await contexto.CostosEnvios.AsNoTracking().SingleAsync();
            Assert.Equal(primero.Identificador, costo.Identificador);
            Assert.Equal(primero.NumeroGuia, costo.NumeroGuia);
            Assert.Equal(1, await contexto.Database.SqlQuery<int>($"SELECT COUNT(*) AS [Value] FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'CostosEnvios') AND [name] = N'IX_CostosEnvios_NumeroGuia' AND [is_unique] = 1").SingleAsync());
            SqlException guiaInexistente = await Assert.ThrowsAsync<SqlException>(() => contexto.Database.ExecuteSqlRawAsync("UPDATE [CostosEnvios] SET [NumeroGuia] = 9999999"));
            Assert.Equal(547, guiaInexistente.Number);
            SqlException guiaNula = await Assert.ThrowsAsync<SqlException>(() => contexto.Database.ExecuteSqlRawAsync("UPDATE [CostosEnvios] SET [NumeroGuia] = NULL"));
            Assert.Equal(515, guiaNula.Number);
            SqlException duplicado = await Assert.ThrowsAsync<SqlException>(() => contexto.Database.ExecuteSqlRawAsync("INSERT INTO [CostosEnvios] SELECT * FROM [CostosEnvios]"));
            Assert.Contains(duplicado.Number, new[] { 2601, 2627 });
            SqlException sinEnvio = await Assert.ThrowsAsync<SqlException>(() => contexto.Database.ExecuteSqlRawAsync("UPDATE [CostosEnvios] SET [Identificador] = NEWID()"));
            Assert.Equal(547, sinEnvio.Number);
            SqlException borrarEnvio = await Assert.ThrowsAsync<SqlException>(() => contexto.Database.ExecuteSqlRawAsync("DELETE FROM [Envios]"));
            Assert.Equal(547, borrarEnvio.Number);
            await contexto.Database.ExecuteSqlRawAsync("""
                CREATE TRIGGER [RechazarCostoPrueba] ON [CostosEnvios] AFTER INSERT AS
                    THROW 51002, N'Fallo de costo simulado en base temporal', 1;
                """);
            await Assert.ThrowsAsync<DbUpdateException>(() => CrearCaso(contexto).EjecutarAsync(DatosEnviosPruebas.Solicitud(), operador, CancellationToken.None));
            contexto.ChangeTracker.Clear();
            Assert.Equal(1, await contexto.Envios.CountAsync());
            Assert.Equal(1, await contexto.CostosEnvios.CountAsync());
            Assert.Equal(1000001, (await contexto.ConsecutivosEnvio.SingleAsync()).UltimoNumero);
            await contexto.Database.ExecuteSqlRawAsync("DROP TRIGGER [RechazarCostoPrueba]");
            EnvioRegistradoDto segundo = await CrearCaso(contexto).EjecutarAsync(DatosEnviosPruebas.Solicitud(), operador, CancellationToken.None);
            Assert.Equal(1000002, segundo.NumeroGuia);
            Assert.Equal(2, await contexto.CostosEnvios.CountAsync());
            // Una guia existente de otro envio tampoco puede asociarse a este identificador.
            await contexto.Database.ExecuteSqlInterpolatedAsync($"DELETE FROM [CostosEnvios] WHERE [NumeroGuia] = {segundo.NumeroGuia}");
            SqlException parejaDistinta = await Assert.ThrowsAsync<SqlException>(() => contexto.Database.ExecuteSqlInterpolatedAsync($"UPDATE [CostosEnvios] SET [NumeroGuia] = {segundo.NumeroGuia} WHERE [NumeroGuia] = {primero.NumeroGuia}"));
            Assert.Equal(547, parejaDistinta.Number);
        }
        finally { await EliminarTemporal(contexto); }
    }

    private static ContextoBaseDatos CrearContexto()
    {
        SqlConnectionStringBuilder cadena = new(Environment.GetEnvironmentVariable("PRUEBAS_SQLSERVER"))
        { InitialCatalog = $"PruebaTecnica_Pruebas_{Guid.NewGuid():N}" };
        return new ContextoBaseDatos(new DbContextOptionsBuilder<ContextoBaseDatos>().UseSqlServer(cadena.ConnectionString).Options);
    }

    private static async Task<Guid> Preparar(ContextoBaseDatos contexto)
    {
        await contexto.Database.MigrateAsync();
        await new CargaInicialCiudades().EjecutarAsync(contexto, CancellationToken.None);
        await new CargaInicialParametrosCotizacion().EjecutarAsync(contexto, CancellationToken.None);
        Usuario operador = DatosAutenticacionPruebas.CrearUsuario();
        contexto.Usuarios.Add(operador);
        await contexto.SaveChangesAsync();
        return operador.Identificador;
    }

    private static RegistrarEnvio CrearCaso(ContextoBaseDatos contexto) => new(new RepositorioEnvios(contexto),
        new RepositorioCiudades(contexto), new RepositorioParametrosCotizacion(contexto), TimeProvider.System);

    private static async Task EliminarTemporal(ContextoBaseDatos contexto)
    {
        Assert.StartsWith("PruebaTecnica_Pruebas_", contexto.Database.GetDbConnection().Database);
        await contexto.Database.EnsureDeletedAsync();
    }
}
