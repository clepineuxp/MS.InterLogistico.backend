using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using MS.InterLogistico.backend.Aplicacion.CasosDeUso;
using MS.InterLogistico.backend.Dominio.Dtos;
using MS.InterLogistico.backend.Dominio.Entidades;
using MS.InterLogistico.backend.Infraestructura.Persistencia;
using MS.InterLogistico.backend.Infraestructura.Persistencia.CargaInicial;
using MS.InterLogistico.backend.Infraestructura.Repositorios;
using Tests.Ayudantes;

namespace Tests.Infraestructura;

public sealed class ReporteVentasSqlServerPruebas
{
    [SqlServerFact]
    public async Task Consultar_PaginaHistoricosSinTrackingNiCambiarVentasCostosOConsecutivo()
    {
        SqlConnectionStringBuilder cadena = new(Environment.GetEnvironmentVariable("PRUEBAS_SQLSERVER"))
        { InitialCatalog = $"PruebaTecnica_Pruebas_{Guid.NewGuid():N}" };
        await using ContextoBaseDatos contexto = new(new DbContextOptionsBuilder<ContextoBaseDatos>().UseSqlServer(cadena.ConnectionString).Options);
        try
        {
            await contexto.Database.MigrateAsync();
            await new CargaInicialCiudades().EjecutarAsync(contexto, CancellationToken.None);
            await new CargaInicialParametrosCotizacion().EjecutarAsync(contexto, CancellationToken.None);
            Usuario usuario = DatosAutenticacionPruebas.CrearUsuario();
            contexto.Usuarios.Add(usuario);
            await contexto.SaveChangesAsync();
            ConsultarReporteVentas reporte = new(new RepositorioReporteVentas(contexto));
            Assert.Empty((await reporte.EjecutarAsync(1, 2, CancellationToken.None)).Ventas);
            RegistrarEnvio registrar = new(new RepositorioEnvios(contexto), new RepositorioCiudades(contexto),
                new RepositorioParametrosCotizacion(contexto), TimeProvider.System);
            for (int indice = 0; indice < 3; indice++)
            {
                await registrar.EjecutarAsync(DatosEnviosPruebas.Solicitud(), usuario.Identificador, CancellationToken.None);
            }
            await contexto.Database.ExecuteSqlRawAsync("DELETE FROM [CostosEnvios] WHERE [NumeroGuia] = 1000001");
            contexto.ChangeTracker.Clear();
            ReporteVentasDto primera = await reporte.EjecutarAsync(1, 2, CancellationToken.None);
            Assert.Equal(3, primera.TotalRegistros);
            Assert.Equal(new long[] { 1000003, 1000002 }, primera.Ventas.Select((VentaReporteDto venta) => venta.NumeroGuia));
            Assert.All(primera.Ventas, (VentaReporteDto venta) =>
            {
                Assert.Equal("Bogotá D.C.", venta.CiudadOrigen);
                Assert.Equal("Medellín", venta.CiudadDestino);
                Assert.Equal("Calle 10 # 20-30", venta.DireccionOrigen);
                Assert.Equal("Calle 10 # 20-30", venta.DireccionDestino);
                Assert.Equal(4, venta.Peso);
                Assert.Equal(80000, venta.ValorDeclarado);
                Assert.True(venta.TieneFactura);
            });
            VentaReporteDto historico = Assert.Single((await reporte.EjecutarAsync(2, 2, CancellationToken.None)).Ventas);
            Assert.Equal(1000001, historico.NumeroGuia);
            Assert.False(historico.TieneFactura);
            Assert.Empty((await reporte.EjecutarAsync(3, 2, CancellationToken.None)).Ventas);
            Assert.Empty(contexto.ChangeTracker.Entries());
            // El catálogo referenciado por una venta no se puede eliminar accidentalmente.
            SqlException restriccion = await Assert.ThrowsAsync<SqlException>(() => contexto.Database.ExecuteSqlRawAsync(
                "DELETE FROM [Ciudades] WHERE [Codigo] IN ('11001', '05001')"));
            Assert.Equal(547, restriccion.Number);
            Assert.Equal(3, (await reporte.EjecutarAsync(1, 20, CancellationToken.None)).Ventas.Count);
            Assert.Equal(3, await contexto.Envios.CountAsync());
            Assert.Equal(2, await contexto.CostosEnvios.CountAsync());
            Assert.All(await contexto.CostosEnvios.AsNoTracking().ToArrayAsync(), (CostoEnvio costo) => Assert.Equal(54085.50m, costo.Total));
            Assert.Equal(1000003, (await contexto.ConsecutivosEnvio.AsNoTracking().SingleAsync()).UltimoNumero);
        }
        finally
        {
            Assert.StartsWith("PruebaTecnica_Pruebas_", contexto.Database.GetDbConnection().Database);
            await contexto.Database.EnsureDeletedAsync();
        }
    }
}
