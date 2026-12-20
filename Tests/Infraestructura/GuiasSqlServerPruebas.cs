using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Migrations.Operations;
using MS.InterLogistico.backend.Aplicacion.CasosDeUso;
using MS.InterLogistico.backend.Dominio.Dtos;
using MS.InterLogistico.backend.Dominio.Entidades;
using MS.InterLogistico.backend.Infraestructura.Persistencia;
using MS.InterLogistico.backend.Infraestructura.Persistencia.CargaInicial;
using MS.InterLogistico.backend.Infraestructura.Persistencia.Migraciones;
using MS.InterLogistico.backend.Infraestructura.Repositorios;
using Tests.Ayudantes;

namespace Tests.Infraestructura;

public sealed class GuiasSqlServerPruebas
{
    [SqlServerFact]
    public async Task Registrar_ConcurrenciaYErroresConservanElConsecutivoYElCobro()
    {
        DbContextOptions<ContextoBaseDatos> opciones = CrearOpciones();
        await using ContextoBaseDatos contexto = new(opciones);
        try
        {
            await contexto.Database.MigrateAsync();
            Guid operador = await Preparar(contexto);
            EnvioRegistradoDto[] resultados = await Task.WhenAll(Enumerable.Range(0, 12)
                .Select(async (int indice) =>
                {
                    await using ContextoBaseDatos paralelo = new(opciones);
                    return await CrearCaso(paralelo).EjecutarAsync(DatosEnviosPruebas.Solicitud(), operador, CancellationToken.None);
                }));
            Assert.Equal(Enumerable.Range(1000001, 12).Select((int numero) => (long)numero),
                resultados.Select((EnvioRegistradoDto resultado) => resultado.NumeroGuia).Order());
            Assert.All(resultados, (EnvioRegistradoDto resultado) => Assert.Equal(54085.50m, resultado.Cobro.Total));
            contexto.ChangeTracker.Clear();
            Envio fallido = await contexto.Envios.AsNoTracking().FirstAsync();
            fallido.Identificador = Guid.NewGuid();
            fallido.OperadorIdentificador = Guid.NewGuid();
            await Assert.ThrowsAsync<DbUpdateException>(() => new RepositorioEnvios(contexto).AgregarAsync(fallido, CancellationToken.None));
            contexto.ChangeTracker.Clear();
            Assert.Equal(1000012, (await contexto.ConsecutivosEnvio.AsNoTracking().SingleAsync()).UltimoNumero);
            ParametrosCotizacion parametros = await contexto.ParametrosCotizacion.SingleAsync();
            parametros.TarifaBase = 60000;
            parametros.TasaIva = 0.1m;
            await contexto.SaveChangesAsync();
            EnvioRegistradoDto siguiente = await CrearCaso(contexto).EjecutarAsync(DatosEnviosPruebas.Solicitud(), operador, CancellationToken.None);
            Assert.Equal(1000013, siguiente.NumeroGuia);
            Assert.Equal(66660, siguiente.Cobro.Total);
            contexto.ChangeTracker.Clear();
            Envio[] guardados = await contexto.Envios.OrderBy((Envio envio) => envio.NumeroGuia).ToArrayAsync();
            Assert.Equal(13, guardados.Length);
            CostoEnvio[] costos = await contexto.CostosEnvios.OrderBy((CostoEnvio costo) => costo.NumeroGuia).ToArrayAsync();
            Assert.Equal(13, costos.Length);
            Assert.Equal(guardados.Select((Envio envio) => envio.Identificador), costos.Select((CostoEnvio costo) => costo.Identificador));
            Assert.Equal(guardados.Select((Envio envio) => envio.NumeroGuia), costos.Select((CostoEnvio costo) => costo.NumeroGuia));
            Assert.All(guardados.Take(12), (Envio envio) => Assert.Equal(54085.50m, envio.Liquidacion!.Total));
            Assert.Equal(60000, guardados[^1].Liquidacion!.TarifaBase);
            // La unicidad y obligatoriedad se exigen incluso al escribir SQL fuera de la API.
            SqlException duplicada = await Assert.ThrowsAsync<SqlException>(() => contexto.Database.ExecuteSqlRawAsync(
                "UPDATE [Envios] SET [NumeroGuia] = 1000001 WHERE [NumeroGuia] = 1000002"));
            Assert.Contains(duplicada.Number, new[] { 2601, 2627 });
            SqlException nula = await Assert.ThrowsAsync<SqlException>(() => contexto.Database.ExecuteSqlRawAsync(
                "UPDATE [Envios] SET [NumeroGuia] = NULL WHERE [NumeroGuia] = 1000002"));
            Assert.Equal(515, nula.Number);
            contexto.ChangeTracker.Clear();
            Assert.Equal(13, await contexto.Envios.Select((Envio envio) => envio.NumeroGuia).Distinct().CountAsync());
            Assert.Equal(1000013, (await contexto.ConsecutivosEnvio.SingleAsync()).UltimoNumero);
            // Reiniciar/migrar no restablece el contador ni los importes guardados.
            await contexto.Database.MigrateAsync();
            Assert.Equal(1000013, (await contexto.ConsecutivosEnvio.SingleAsync()).UltimoNumero);
        }
        finally { await EliminarTemporal(contexto); }
    }

    [SqlServerFact]
    public async Task Migrar_ConservaRegistrosPreviosAsignaGuiasYNoInventaCobrosHistoricos()
    {
        DbContextOptions<ContextoBaseDatos> opciones = CrearOpciones();
        await using ContextoBaseDatos contexto = new(opciones);
        try
        {
            await contexto.Database.MigrateAsync();
            Guid operador = await Preparar(contexto);
            EnvioRegistradoDto primero = await CrearCaso(contexto).EjecutarAsync(DatosEnviosPruebas.Solicitud(), operador, CancellationToken.None);
            EnvioRegistradoDto segundo = await CrearCaso(contexto).EjecutarAsync(DatosEnviosPruebas.Solicitud(), operador, CancellationToken.None);
            contexto.ChangeTracker.Clear();
            await contexto.GetService<IMigrator>().MigrateAsync("20261220040334_RegistrarEnviosYCiudades");
            // Reproducir el esquema anterior exclusivamente en esta base temporal.
            await contexto.Database.ExecuteSqlRawAsync("""
                DROP INDEX [IX_Envios_NumeroGuia] ON [Envios];
                ALTER TABLE [Envios] DROP COLUMN [NumeroGuia], [Liquidacion_PesoBase], [Liquidacion_TarifaBase],
                    [Liquidacion_ValorKilogramoAdicional], [Liquidacion_ValorBruto], [Liquidacion_PorcentajeRecargo],
                    [Liquidacion_CargoValorDeclarado], [Liquidacion_Subtotal], [Liquidacion_PorcentajeIva],
                    [Liquidacion_Iva], [Liquidacion_Total];
                DROP TABLE [ConsecutivosEnvio];
                """);
            contexto.ChangeTracker.Clear();
            await contexto.GetService<IMigrator>().MigrateAsync("20261220052126_CompatibilizarGuiasYCobros");
            CompatibilizarGuiasYCobros compatibilidad = new();
            foreach (SqlOperation operacion in compatibilidad.UpOperations.OfType<SqlOperation>())
            {
                await contexto.Database.ExecuteSqlRawAsync(operacion.Sql);
                await contexto.Database.ExecuteSqlRawAsync(operacion.Sql);
            }
            await contexto.Database.MigrateAsync();
            Assert.Equal(6000, (await contexto.ParametrosCotizacion.SingleAsync()).FactorVolumetrico);
            Envio[] previos = await contexto.Envios.OrderBy((Envio envio) => envio.FechaRegistroUtc).ToArrayAsync();
            Assert.Equal(new[] { primero.Identificador, segundo.Identificador }, previos.Select((Envio envio) => envio.Identificador));
            Assert.Equal(new long[] { 1000001, 1000002 }, previos.Select((Envio envio) => envio.NumeroGuia));
            Assert.All(previos, (Envio envio) => Assert.Null(envio.Liquidacion));
            Assert.Empty(await contexto.CostosEnvios.ToArrayAsync());
            DocumentosEnvioDto documentoHistorico = await new ConsultarDocumentosEnvio(new RepositorioEnvios(contexto),
                new RepositorioCiudades(contexto)).EjecutarAsync(1000001, CancellationToken.None);
            Assert.Equal(1000001, documentoHistorico.Remesa.NumeroGuia);
            Assert.Null(documentoHistorico.Factura);
            Assert.All(previos, (Envio envio) => Assert.Equal("María", envio.Remitente.PrimerNombre));
            EnvioRegistradoDto tercero = await CrearCaso(contexto).EjecutarAsync(DatosEnviosPruebas.Solicitud(), operador, CancellationToken.None);
            Assert.Equal(1000003, tercero.NumeroGuia);
            Assert.Equal(54085.50m, tercero.Cobro.Total);
            contexto.ChangeTracker.Clear();
            Assert.Equal(1000003, (await contexto.ConsecutivosEnvio.SingleAsync()).UltimoNumero);
            Assert.Equal(3, await contexto.Envios.CountAsync());
            Assert.Equal(9, compatibilidad.TargetModel.GetEntityTypes().Count());
            Assert.Empty(compatibilidad.DownOperations);
        }
        finally { await EliminarTemporal(contexto); }
    }

    private static DbContextOptions<ContextoBaseDatos> CrearOpciones()
    {
        SqlConnectionStringBuilder cadena = new(Environment.GetEnvironmentVariable("PRUEBAS_SQLSERVER"))
        { InitialCatalog = $"PruebaTecnica_Pruebas_{Guid.NewGuid():N}" };
        return new DbContextOptionsBuilder<ContextoBaseDatos>().UseSqlServer(cadena.ConnectionString).Options;
    }

    private static async Task<Guid> Preparar(ContextoBaseDatos contexto)
    {
        await new CargaInicialCiudades().EjecutarAsync(contexto, CancellationToken.None);
        await new CargaInicialParametrosCotizacion().EjecutarAsync(contexto, CancellationToken.None);
        Usuario usuario = DatosAutenticacionPruebas.CrearUsuario();
        contexto.Usuarios.Add(usuario);
        await contexto.SaveChangesAsync();
        return usuario.Identificador;
    }

    private static RegistrarEnvio CrearCaso(ContextoBaseDatos contexto) => new(new RepositorioEnvios(contexto),
        new RepositorioCiudades(contexto), new RepositorioParametrosCotizacion(contexto), TimeProvider.System);

    private static async Task EliminarTemporal(ContextoBaseDatos contexto)
    {
        Assert.StartsWith("PruebaTecnica_Pruebas_", contexto.Database.GetDbConnection().Database);
        await contexto.Database.EnsureDeletedAsync();
    }
}
