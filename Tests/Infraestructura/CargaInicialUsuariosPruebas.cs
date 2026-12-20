using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using MS.InterLogistico.backend.Aplicacion.Servicios;
using MS.InterLogistico.backend.Dominio.Entidades;
using MS.InterLogistico.backend.Infraestructura.Persistencia;
using MS.InterLogistico.backend.Infraestructura.Persistencia.CargaInicial;
using MS.InterLogistico.backend.Infraestructura.Repositorios;
using Tests.Ayudantes;

namespace Tests.Infraestructura;

public sealed class CargaInicialUsuariosPruebas
{
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task Ejecutar_InsertaUnaVezYConservaLosCambiosExistentes(bool asincrono)
    {
        await using SqliteConnection conexion = new("Data Source=:memory:");
        await conexion.OpenAsync();
        await using ContextoBaseDatos contexto = CrearContexto(conexion);
        await contexto.Database.EnsureCreatedAsync();
        CargaInicialUsuarios carga = CrearCarga(habilitada: true);
        await EjecutarCarga(carga, contexto, asincrono);
        Usuario usuario = await contexto.Usuarios.SingleAsync();
        Assert.Equal(DatosAutenticacionPruebas.NombreUsuario, usuario.NombreUsuario);
        Assert.Equal("OPERADOR.PRUEBA", usuario.NombreUsuarioNormalizado);
        Assert.True(usuario.Activo);
        Assert.Equal("Operador", usuario.Rol.ToString());
        Assert.True(DatosAutenticacionPruebas.Protector.Verificar(usuario.HashContrasena, DatosAutenticacionPruebas.Contrasena));
        string nuevoHash = DatosAutenticacionPruebas.Protector.CrearHash("ContrasenaModificada!2026");
        usuario.HashContrasena = nuevoHash;
        usuario.Activo = false;
        usuario.NombreUsuario = "usuario.modificado";
        usuario.NombreUsuarioNormalizado = "USUARIO.MODIFICADO";
        await contexto.SaveChangesAsync();
        contexto.ChangeTracker.Clear();

        await EjecutarCarga(carga, contexto, asincrono);
        Usuario conservado = await contexto.Usuarios.SingleAsync();
        Assert.Equal(nuevoHash, conservado.HashContrasena);
        Assert.False(conservado.Activo);
        Assert.Equal("usuario.modificado", conservado.NombreUsuario);
        Assert.Equal(usuario.Identificador, conservado.Identificador);
        Assert.Equal(usuario.FechaCreacionUtc, conservado.FechaCreacionUtc);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task Ejecutar_ConservaUsuarioConMismoNombreYOtroIdentificador(bool asincrono)
    {
        await using SqliteConnection conexion = new("Data Source=:memory:");
        await conexion.OpenAsync();
        await using ContextoBaseDatos contexto = CrearContexto(conexion);
        await contexto.Database.EnsureCreatedAsync();
        Usuario existente = DatosAutenticacionPruebas.CrearUsuario();
        contexto.Usuarios.Add(existente);
        await contexto.SaveChangesAsync();
        await EjecutarCarga(CrearCarga(habilitada: true), contexto, asincrono);
        Assert.Equal(existente.Identificador, (await contexto.Usuarios.SingleAsync()).Identificador);
    }

    [Fact]
    public async Task Ejecutar_DeshabilitadoNoAccedeALaBaseDatos()
    {
        await using SqliteConnection conexion = new("Data Source=:memory:");
        await using ContextoBaseDatos contexto = CrearContexto(conexion);
        CargaInicialUsuarios carga = CrearCarga(habilitada: false);
        carga.Ejecutar(contexto);
        await carga.EjecutarAsync(contexto, CancellationToken.None);
        Assert.Equal(System.Data.ConnectionState.Closed, conexion.State);
    }

    [Fact]
    public async Task Repositorio_ConsultaSinSeguimientoYRespetaElIndiceUnico()
    {
        await using SqliteConnection conexion = new("Data Source=:memory:");
        await conexion.OpenAsync();
        await using ContextoBaseDatos contexto = CrearContexto(conexion);
        await contexto.Database.EnsureCreatedAsync();
        await CrearCarga(habilitada: true).EjecutarAsync(contexto, CancellationToken.None);
        contexto.ChangeTracker.Clear();
        RepositorioUsuarios repositorio = new(contexto);
        Usuario? encontrado = await repositorio.ObtenerPorNombreNormalizadoAsync("OPERADOR.PRUEBA", CancellationToken.None);
        Assert.NotNull(encontrado);
        Assert.Empty(contexto.ChangeTracker.Entries());
        Assert.Null(await repositorio.ObtenerPorNombreNormalizadoAsync("INEXISTENTE", CancellationToken.None));
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => repositorio.ObtenerPorNombreNormalizadoAsync(
            "OPERADOR.PRUEBA", new CancellationToken(true)));
        contexto.Usuarios.Add(DatosAutenticacionPruebas.CrearUsuario());
        await Assert.ThrowsAsync<DbUpdateException>(() => contexto.SaveChangesAsync());
    }

    private static ContextoBaseDatos CrearContexto(SqliteConnection conexion)
    {
        DbContextOptions<ContextoBaseDatos> opciones = new DbContextOptionsBuilder<ContextoBaseDatos>()
            .UseSqlite(conexion).Options;
        return new ContextoBaseDatos(opciones);
    }

    private static CargaInicialUsuarios CrearCarga(bool habilitada)
    {
        return new CargaInicialUsuarios(Options.Create(new OpcionesCargaInicial
        {
            Habilitada = habilitada,
            NombreUsuario = DatosAutenticacionPruebas.NombreUsuario,
            Contrasena = DatosAutenticacionPruebas.Contrasena
        }), new NormalizadorNombreUsuario(), DatosAutenticacionPruebas.Protector, TimeProvider.System);
    }

    private static Task EjecutarCarga(CargaInicialUsuarios carga, ContextoBaseDatos contexto, bool asincrono)
    {
        if (asincrono) { return carga.EjecutarAsync(contexto, CancellationToken.None); }
        carga.Ejecutar(contexto);
        return Task.CompletedTask;
    }
}
