using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using MS.InterLogistico.backend.Aplicacion;
using MS.InterLogistico.backend.Dominio;
using MS.InterLogistico.backend.Dominio.Dtos;
using MS.InterLogistico.backend.Dominio.Entidades;
using MS.InterLogistico.backend.Dominio.Interfaces.CasosDeUso;
using MS.InterLogistico.backend.Dominio.Interfaces.Puertos;
using MS.InterLogistico.backend.Aplicacion.Excepciones;
using MS.InterLogistico.backend.Infraestructura;
using MS.InterLogistico.backend.Infraestructura.Persistencia;
using MS.InterLogistico.backend.Infraestructura.Persistencia.CargaInicial;
using MS.InterLogistico.backend.Infraestructura.Seguridad;
using Tests.Ayudantes;

namespace Tests.Infraestructura;

public sealed class SqlServerIntegracionPruebas
{
    [SqlServerFact]
    public async Task Inicializar_MigraAutenticaYConservaLosDatosEnReiniciosConcurrentes()
    {
        SqlConnectionStringBuilder cadena = new(Environment.GetEnvironmentVariable("PRUEBAS_SQLSERVER"))
        {
            InitialCatalog = $"PruebaTecnica_Pruebas_{Guid.NewGuid():N}"
        };
        ServiceCollection servicios = new();
        servicios.AddLogging();
        DominioModulo.Configurar(servicios);
        AplicacionModulo.Configurar(servicios);
        InfraestructuraModulo.Configurar(servicios, cadena.ConnectionString);
        servicios.Configure<OpcionesCargaInicial>((OpcionesCargaInicial opciones) =>
        {
            opciones.Habilitada = true;
            opciones.NombreUsuario = DatosAutenticacionPruebas.NombreUsuario;
            opciones.Contrasena = DatosAutenticacionPruebas.Contrasena;
        });
        servicios.Configure<OpcionesJwt>((OpcionesJwt opciones) =>
        {
            opciones.ClaveFirma = DatosAutenticacionPruebas.ClaveFirma;
            opciones.Emisor = "MS.InterLogistico.backend.Pruebas";
            opciones.Audiencia = "MS.InterLogistico.backend.ClientePruebas";
        });
        await using ServiceProvider proveedor = servicios.BuildServiceProvider(validateScopes: true);
        try
        {
            await Inicializar(proveedor);
            Guid identificador;
            string hashModificado = DatosAutenticacionPruebas.Protector.CrearHash("ContrasenaModificada!2026");
            await using (AsyncServiceScope alcance = proveedor.CreateAsyncScope())
            {
                ContextoBaseDatos contexto = alcance.ServiceProvider.GetRequiredService<ContextoBaseDatos>();
                Usuario usuario = await contexto.Usuarios.SingleAsync();
                identificador = usuario.Identificador;
                Assert.True(DatosAutenticacionPruebas.Protector.Verificar(usuario.HashContrasena, DatosAutenticacionPruebas.Contrasena));
                RespuestaAutenticacionDto autenticacion = await alcance.ServiceProvider.GetRequiredService<IAutenticarUsuario>()
                    .EjecutarAsync(new SolicitudAutenticacionDto("OPERADOR.PRUEBA", DatosAutenticacionPruebas.Contrasena), CancellationToken.None);
                Assert.Equal(identificador, autenticacion.Usuario.Identificador);
                Assert.Equal(32, await contexto.Ciudades.CountAsync());
                IRegistrarEnvio registrar = alcance.ServiceProvider.GetRequiredService<IRegistrarEnvio>();
                EnvioRegistradoDto registro = await registrar.EjecutarAsync(DatosEnviosPruebas.Solicitud(), identificador, CancellationToken.None);
                Assert.Equal(registro.Identificador, (await contexto.Envios.SingleAsync()).Identificador);
                Assert.Equal(1000001, registro.NumeroGuia);
                Assert.Equal(54085.50m, registro.Cobro.Total);
                SolicitudEnvioDto invalida = DatosEnviosPruebas.Solicitud() with
                { Paquete = new SolicitudCotizacionDto(4, 1.5m, 1, 0.9m, 80000) };
                await Assert.ThrowsAsync<EnvioInvalidoExcepcion>(() =>
                    registrar.EjecutarAsync(invalida, identificador, CancellationToken.None));
                Ciudad ciudad = await contexto.Ciudades.SingleAsync((Ciudad elemento) => elemento.Codigo == "11001");
                ciudad.Nombre = "Capital modificada por operador";
                usuario.HashContrasena = hashModificado;
                usuario.Activo = false;
                usuario.NombreUsuario = "usuario.modificado";
                usuario.NombreUsuarioNormalizado = "USUARIO.MODIFICADO";
                await contexto.SaveChangesAsync();
            }

            await Task.WhenAll(Inicializar(proveedor), Inicializar(proveedor));
            await using (AsyncServiceScope alcance = proveedor.CreateAsyncScope())
            {
                ContextoBaseDatos contexto = alcance.ServiceProvider.GetRequiredService<ContextoBaseDatos>();
                contexto.Database.Migrate();
                Usuario conservado = await contexto.Usuarios.SingleAsync();
                Assert.Equal(identificador, conservado.Identificador);
                Assert.Equal(hashModificado, conservado.HashContrasena);
                Assert.Equal("usuario.modificado", conservado.NombreUsuario);
                Assert.False(conservado.Activo);
                Assert.Equal(32, await contexto.Ciudades.CountAsync());
                Assert.Equal("Capital modificada por operador",
                    (await contexto.Ciudades.SingleAsync((Ciudad ciudad) => ciudad.Codigo == "11001")).Nombre);
                Assert.Single(await contexto.Envios.ToArrayAsync());
                Assert.False(contexto.Database.HasPendingModelChanges());

                OpcionesCargaInicial opciones = alcance.ServiceProvider.GetRequiredService<IOptions<OpcionesCargaInicial>>().Value;
                opciones.Habilitada = false;
                await contexto.GetService<IMigrator>().MigrateAsync("0");
                contexto.ChangeTracker.Clear();
                Assert.Empty(await contexto.Database.GetAppliedMigrationsAsync());
                opciones.Habilitada = true;
                contexto.Database.Migrate();
                contexto.ChangeTracker.Clear();
                Assert.True((await contexto.Usuarios.SingleAsync()).Activo);
            }
        }
        finally
        {
            await using AsyncServiceScope alcance = proveedor.CreateAsyncScope();
            ContextoBaseDatos contexto = alcance.ServiceProvider.GetRequiredService<ContextoBaseDatos>();
            Assert.StartsWith("PruebaTecnica_Pruebas_", contexto.Database.GetDbConnection().Database);
            await contexto.Database.EnsureDeletedAsync();
        }
    }

    private static async Task Inicializar(IServiceProvider proveedor)
    {
        await using AsyncServiceScope alcance = proveedor.CreateAsyncScope();
        await alcance.ServiceProvider.GetRequiredService<IInicializadorBaseDatos>().InicializarAsync(CancellationToken.None);
    }
}
