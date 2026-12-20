using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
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

public sealed class EnviosPersistenciaPruebas
{
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task Ciudades_InsertaCapitalesSinDuplicarNiSobrescribir(bool asincrono)
    {
        await using SqliteConnection conexion = new("Data Source=:memory:");
        await conexion.OpenAsync();
        await using ContextoBaseDatos contexto = CrearContexto(conexion);
        await contexto.Database.EnsureCreatedAsync();
        CargaInicialCiudades carga = new();
        await Cargar(carga, contexto, asincrono);
        Assert.Equal(32, await contexto.Ciudades.CountAsync());
        Ciudad bogota = await contexto.Ciudades.SingleAsync((Ciudad ciudad) => ciudad.Codigo == "11001");
        bogota.Nombre = "Nombre modificado por operador";
        await contexto.SaveChangesAsync();
        contexto.ChangeTracker.Clear();
        await Cargar(carga, contexto, asincrono);
        RepositorioCiudades repositorio = new(contexto);
        IReadOnlyList<Ciudad> ciudades = await repositorio.ListarAsync(CancellationToken.None);
        Assert.Equal(32, ciudades.Count);
        Assert.Equal("Nombre modificado por operador", ciudades.Single((Ciudad ciudad) => ciudad.Codigo == "11001").Nombre);
        Assert.Contains(ciudades, (Ciudad ciudad) => ciudad.Codigo == "97001" && ciudad.Nombre == "Mitú");
        Assert.Empty(contexto.ChangeTracker.Entries());
        Assert.True(await repositorio.ExisteAsync("05001", CancellationToken.None));
        Assert.False(await repositorio.ExisteAsync("99999", CancellationToken.None));
        contexto.Ciudades.Remove(await contexto.Ciudades.SingleAsync((Ciudad ciudad) => ciudad.Codigo == "97001"));
        await contexto.SaveChangesAsync();
        await Cargar(carga, contexto, asincrono);
        Assert.Equal(32, await contexto.Ciudades.CountAsync());
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => repositorio.ListarAsync(new CancellationToken(true)));
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => carga.EjecutarAsync(contexto, new CancellationToken(true)));
    }

    [Fact]
    public async Task Registrar_PersisteContactosYPaqueteConReferenciasValidas()
    {
        await using SqliteConnection conexion = new("Data Source=:memory:");
        await conexion.OpenAsync();
        await using ContextoBaseDatos contexto = CrearContexto(conexion);
        await contexto.Database.EnsureCreatedAsync();
        await new CargaInicialCiudades().EjecutarAsync(contexto, CancellationToken.None);
        await new CargaInicialParametrosCotizacion().EjecutarAsync(contexto, CancellationToken.None);
        Usuario usuario = DatosAutenticacionPruebas.CrearUsuario();
        contexto.Usuarios.Add(usuario);
        contexto.ConsecutivosEnvio.Add(new ConsecutivoEnvio { Identificador = 1, UltimoNumero = 1000000 });
        await contexto.SaveChangesAsync();
        RegistrarEnvio caso = new(new RepositorioEnvios(contexto), new RepositorioCiudades(contexto),
            new RepositorioParametrosCotizacion(contexto), TimeProvider.System);
        EnvioRegistradoDto respuesta = await caso.EjecutarAsync(DatosEnviosPruebas.Solicitud(), usuario.Identificador, CancellationToken.None);
        contexto.ChangeTracker.Clear();
        Envio persistido = await contexto.Envios.SingleAsync();
        Assert.Equal(respuesta.Identificador, persistido.Identificador);
        Assert.Equal(1000001, respuesta.NumeroGuia);
        Assert.Equal(54085.50m, respuesta.Cobro.Total);
        Assert.Equal(respuesta.Cobro.Total, persistido.Liquidacion!.Total);
        Assert.Equal(45000, persistido.Liquidacion.TarifaBase);
        CostoEnvio costo = await contexto.CostosEnvios.SingleAsync();
        Assert.Equal(persistido.Identificador, costo.Identificador);
        Assert.Equal(persistido.NumeroGuia, costo.NumeroGuia);
        Assert.Equal(respuesta.Cobro.Total, costo.Total);
        Assert.Equal(usuario.Identificador, persistido.OperadorIdentificador);
        Assert.Equal(0.024m, persistido.Volumen);
        Assert.Equal(80000, persistido.ValorDeclarado);
        Assert.Equal("María", persistido.Remitente.PrimerNombre);
        Assert.Equal("Muñoz", persistido.Destinatario.PrimerApellido);
        Assert.Equal("3001234567", persistido.Remitente.Telefono);
        Assert.Equal("Calle 10 # 20-30", persistido.Remitente.Direccion);
        Assert.Equal("11001", persistido.Remitente.CodigoCiudad);
        Assert.Equal("05001", persistido.Destinatario.CodigoCiudad);
        Assert.Equal("", persistido.Destinatario.SegundoApellido);
    }

    [Fact]
    public void Migracion_CreaGuiasYCobrosDesdeLaCreacionDeEnvios()
    {
        RegistrarEnviosYCiudades migracion = new();
        CreateTableOperation[] tablas = migracion.UpOperations.OfType<CreateTableOperation>().ToArray();
        Assert.Equal(3, tablas.Length);
        CreateTableOperation envios = tablas.Single((CreateTableOperation tabla) => tabla.Name == "Envios");
        Assert.Equal(3, envios.ForeignKeys.Count);
        Assert.Single(envios.CheckConstraints);
        Assert.Contains(envios.Columns, (AddColumnOperation columna) => columna.Name == "NumeroGuia" && !columna.IsNullable);
        Assert.Contains(envios.Columns, (AddColumnOperation columna) => columna.Name == "Liquidacion_Total");
        Assert.Contains(migracion.UpOperations.OfType<CreateIndexOperation>(),
            (CreateIndexOperation indice) => indice.Name == "IX_Envios_NumeroGuia" && indice.IsUnique);
        InsertDataOperation inicial = Assert.Single(migracion.UpOperations.OfType<InsertDataOperation>());
        Assert.Equal(1000000L, inicial.Values[0, 1]);
        Assert.Equal(3, migracion.DownOperations.Count);
        Assert.Equal(9, migracion.TargetModel.GetEntityTypes().Count());
    }

    [Fact]
    public async Task Repositorio_NoInventaUnConsecutivoSiFaltaSuConfiguracion()
    {
        await using SqliteConnection conexion = new("Data Source=:memory:");
        await conexion.OpenAsync();
        await using ContextoBaseDatos contexto = CrearContexto(conexion);
        await contexto.Database.EnsureCreatedAsync();
        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            new RepositorioEnvios(contexto).AgregarAsync(new Envio(), CancellationToken.None));
        Assert.Empty(await contexto.Envios.ToArrayAsync());
    }

    [Fact]
    public async Task Repositorio_RevierteElConsecutivoSiFallaLaInsercion()
    {
        await using SqliteConnection conexion = new("Data Source=:memory:");
        await conexion.OpenAsync();
        await using ContextoBaseDatos contexto = CrearContexto(conexion);
        await contexto.Database.EnsureCreatedAsync();
        contexto.ConsecutivosEnvio.Add(new ConsecutivoEnvio { Identificador = 1, UltimoNumero = 1000000 });
        await contexto.SaveChangesAsync();
        Envio invalido = new()
        {
            Identificador = Guid.NewGuid(),
            OperadorIdentificador = Guid.NewGuid(),
            Peso = 1,
            Largo = 1,
            Ancho = 1,
            Alto = 1,
            Volumen = 1,
            ValorDeclarado = 1
        };
        await Assert.ThrowsAsync<DbUpdateException>(() => new RepositorioEnvios(contexto).AgregarAsync(invalido, CancellationToken.None));
        contexto.ChangeTracker.Clear();
        Assert.Equal(1000000, (await contexto.ConsecutivosEnvio.SingleAsync()).UltimoNumero);
        Assert.Empty(await contexto.Envios.ToArrayAsync());
    }

    private static ContextoBaseDatos CrearContexto(SqliteConnection conexion) =>
        new(new DbContextOptionsBuilder<ContextoBaseDatos>().UseSqlite(conexion).Options);

    private static Task Cargar(CargaInicialCiudades carga, ContextoBaseDatos contexto, bool asincrono)
    {
        if (asincrono) { return carga.EjecutarAsync(contexto, CancellationToken.None); }
        carga.Ejecutar(contexto);
        return Task.CompletedTask;
    }
}
