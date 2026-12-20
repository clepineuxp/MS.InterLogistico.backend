using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using MS.InterLogistico.backend.Dominio.Entidades;
using MS.InterLogistico.backend.Infraestructura.Persistencia;
using MS.InterLogistico.backend.Infraestructura.Persistencia.CargaInicial;
using MS.InterLogistico.backend.Infraestructura.Repositorios;

namespace Tests.Infraestructura;

public sealed class ParametrosCotizacionPruebas
{
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task Carga_InsertaSoloRegistrosAusentesYConservaValoresModificados(bool asincrono)
    {
        await using SqliteConnection conexion = new("Data Source=:memory:");
        await conexion.OpenAsync();
        await using ContextoBaseDatos contexto = new(new DbContextOptionsBuilder<ContextoBaseDatos>().UseSqlite(conexion).Options);
        await contexto.Database.EnsureCreatedAsync();
        RepositorioParametrosCotizacion repositorio = new(contexto);
        Assert.Null(await repositorio.ObtenerAsync(CancellationToken.None));
        CargaInicialParametrosCotizacion carga = new();
        await Ejecutar(carga, contexto, asincrono);
        ParametrosCotizacion parametros = await contexto.ParametrosCotizacion.SingleAsync();
        Assert.Equal(45000, parametros.TarifaBase);
        Assert.Equal(6000, parametros.FactorVolumetrico);
        Assert.Equal(5, await contexto.RangosValorDeclarado.CountAsync());
        parametros.FactorVolumetrico = 5000;
        parametros.TarifaBase = 51000;
        RangoValorDeclarado rango = await contexto.RangosValorDeclarado.FirstAsync();
        rango.Porcentaje = 0.02m;
        await contexto.SaveChangesAsync();
        contexto.ChangeTracker.Clear();
        await Ejecutar(carga, contexto, asincrono);
        ParametrosCotizacion? conservados = await repositorio.ObtenerAsync(CancellationToken.None);
        Assert.NotNull(conservados);
        Assert.Equal(51000, conservados.TarifaBase);
        Assert.Equal(5000, conservados.FactorVolumetrico);
        Assert.Equal(0.02m, conservados.Rangos.Single((RangoValorDeclarado elemento) => elemento.Identificador == rango.Identificador).Porcentaje);
        Assert.Equal(5, conservados.Rangos.Count);
        contexto.RangosValorDeclarado.Remove(await contexto.RangosValorDeclarado.SingleAsync((RangoValorDeclarado elemento) => elemento.Identificador == 5));
        await contexto.SaveChangesAsync();
        await Ejecutar(carga, contexto, asincrono);
        Assert.Equal(5, await contexto.RangosValorDeclarado.CountAsync());
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => repositorio.ObtenerAsync(new CancellationToken(true)));
    }

    private static Task Ejecutar(CargaInicialParametrosCotizacion carga, ContextoBaseDatos contexto, bool asincrono)
    {
        if (asincrono) { return carga.EjecutarAsync(contexto, CancellationToken.None); }
        carga.Ejecutar(contexto);
        return Task.CompletedTask;
    }
}
