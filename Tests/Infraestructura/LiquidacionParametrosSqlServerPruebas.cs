using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using MS.InterLogistico.backend.Aplicacion.CasosDeUso;
using MS.InterLogistico.backend.Aplicacion.Excepciones;
using MS.InterLogistico.backend.Dominio.Dtos;
using MS.InterLogistico.backend.Dominio.Entidades;
using MS.InterLogistico.backend.Infraestructura.Persistencia;
using MS.InterLogistico.backend.Infraestructura.Persistencia.CargaInicial;
using MS.InterLogistico.backend.Infraestructura.Repositorios;
using Tests.Ayudantes;

namespace Tests.Infraestructura;

public sealed class LiquidacionParametrosSqlServerPruebas
{
    [SqlServerFact]
    public async Task Liquidar_ReflejaEdicionesSqlSinRecrearLosCasosDeUsoYConservaCambiosAlReiniciar()
    {
        SqlConnectionStringBuilder cadena = new(Environment.GetEnvironmentVariable("PRUEBAS_SQLSERVER"))
        { InitialCatalog = $"PruebaTecnica_Pruebas_{Guid.NewGuid():N}" };
        DbContextOptions<ContextoBaseDatos> opciones = new DbContextOptionsBuilder<ContextoBaseDatos>()
            .UseSqlServer(cadena.ConnectionString).Options;
        await using ContextoBaseDatos contexto = new(opciones);
        try
        {
            await contexto.Database.MigrateAsync();
            await new CargaInicialParametrosCotizacion().EjecutarAsync(contexto, CancellationToken.None);
            await new CargaInicialCiudades().EjecutarAsync(contexto, CancellationToken.None);
            Usuario operador = DatosAutenticacionPruebas.CrearUsuario();
            contexto.Usuarios.Add(operador);
            await contexto.SaveChangesAsync();
            RepositorioParametrosCotizacion repositorio = new(contexto);
            ConsultarParametrosCotizacion consultar = new(repositorio);
            CotizarPaquete cotizar = new(repositorio);
            RegistrarEnvio registrar = new(new RepositorioEnvios(contexto), new RepositorioCiudades(contexto), repositorio, TimeProvider.System);
            SolicitudEnvioDto solicitud = DatosEnviosPruebas.Solicitud() with
            { Paquete = DatosEnviosPruebas.Solicitud().Paquete with { Peso = 8, ValorDeclarado = 600000 } };
            Assert.Equal(45000, (await consultar.EjecutarAsync(CancellationToken.None)).TarifaBase);
            Assert.Equal(62207.25m, (await cotizar.EjecutarAsync(solicitud.Paquete, CancellationToken.None)).Total);

            await contexto.Database.ExecuteSqlRawAsync("""
                UPDATE [ParametrosCotizacion] SET [TarifaBase] = 60000, [PesoBase] = 3,
                    [ValorKilogramoAdicional] = 2500, [TasaIva] = 0.1, [VolumenMaximo] = 0.5,
                    [ValorDeclaradoMaximo] = 700000, [FactorVolumetrico] = 5000 WHERE [Identificador] = 1;
                UPDATE [RangosValorDeclarado] SET [Porcentaje] = 0.035 WHERE [Identificador] = 3;
                """);
            ParametrosCotizacionDto parametros = await consultar.EjecutarAsync(CancellationToken.None);
            Assert.Equal(60000, parametros.TarifaBase);
            Assert.Equal(5000, parametros.FactorVolumetrico);
            Assert.Equal(3, parametros.PesoBase);
            Assert.Equal(2500, parametros.ValorKilogramoAdicional);
            Assert.Equal(0.1m, parametros.TasaIva);
            Assert.Equal(0.5m, parametros.VolumenMaximo);
            Assert.Equal(700000, parametros.ValorDeclaradoMaximo);
            Assert.Equal(0.035m, parametros.Rangos[2].Porcentaje);
            ResultadoCotizacionDto calculo = await cotizar.EjecutarAsync(solicitud.Paquete, CancellationToken.None);
            Assert.Equal(72500, calculo.ValorBruto);
            Assert.Equal(2537.50m, calculo.CargoValorDeclarado);
            Assert.Equal(75037.50m, calculo.Subtotal);
            Assert.Equal(7503.75m, calculo.Iva);
            Assert.Equal(82541.25m, calculo.Total);
            EnvioRegistradoDto registrado = await registrar.EjecutarAsync(solicitud, operador.Identificador, CancellationToken.None);
            Assert.Equal(calculo, registrado.Cobro);
            Assert.Equal(1000001, registrado.NumeroGuia);
            Assert.Equal(5, registrado.KilosAdicionales);

            SolicitudEnvioDto excesoVolumen = solicitud with
            { Paquete = solicitud.Paquete with { Largo = 1, Ancho = 1, Alto = 0.6m } };
            SolicitudEnvioDto excesoDeclarado = solicitud with
            { Paquete = solicitud.Paquete with { ValorDeclarado = 700001 } };
            await Assert.ThrowsAsync<EnvioInvalidoExcepcion>(() => registrar.EjecutarAsync(excesoVolumen, operador.Identificador, CancellationToken.None));
            await Assert.ThrowsAsync<EnvioInvalidoExcepcion>(() => registrar.EjecutarAsync(excesoDeclarado, operador.Identificador, CancellationToken.None));
            await Assert.ThrowsAsync<CotizacionInvalidaExcepcion>(() => cotizar.EjecutarAsync(excesoVolumen.Paquete, CancellationToken.None));
            await Assert.ThrowsAsync<CotizacionInvalidaExcepcion>(() => cotizar.EjecutarAsync(excesoDeclarado.Paquete, CancellationToken.None));

            await using (ContextoBaseDatos reiniciado = new(opciones))
            {
                await reiniciado.Database.MigrateAsync();
                await new CargaInicialParametrosCotizacion().EjecutarAsync(reiniciado, CancellationToken.None);
                Assert.Equal(82541.25m, (await new CotizarPaquete(new RepositorioParametrosCotizacion(reiniciado))
                    .EjecutarAsync(solicitud.Paquete, CancellationToken.None)).Total);
                Assert.Equal(82541.25m, (await reiniciado.Envios.SingleAsync()).Liquidacion!.Total);
                Assert.Equal(5000, (await new ConsultarParametrosCotizacion(new RepositorioParametrosCotizacion(reiniciado))
                    .EjecutarAsync(CancellationToken.None)).FactorVolumetrico);
            }

            await contexto.Database.ExecuteSqlRawAsync("""
                UPDATE [ParametrosCotizacion] SET [TarifaBase] = 45000, [PesoBase] = 5,
                    [ValorKilogramoAdicional] = 2000, [TasaIva] = 0.1955 WHERE [Identificador] = 1;
                UPDATE [RangosValorDeclarado] SET [Porcentaje] = 0.012345 WHERE [Identificador] = 1;
                """);
            ParametrosCotizacionDto parametrosPrecisos = await consultar.EjecutarAsync(CancellationToken.None);
            Assert.Equal(0.012345m, parametrosPrecisos.Rangos[0].Porcentaje);
            Assert.Equal(0.1955m, parametrosPrecisos.TasaIva);
            ResultadoCotizacionDto calculoPreciso = await cotizar.EjecutarAsync(
                new SolicitudCotizacionDto(4, 0.4m, 0.3m, 0.2m, 80000), CancellationToken.None);
            Assert.Equal(0.012345m, calculoPreciso.PorcentajeRecargo);
            Assert.Equal(0.1955m, calculoPreciso.PorcentajeIva);
            Assert.Equal(555.53m, calculoPreciso.CargoValorDeclarado);
            Assert.Equal(8906.11m, calculoPreciso.Iva);
            Assert.Equal(54461.64m, calculoPreciso.Total);
            EnvioRegistradoDto registroPreciso = await registrar.EjecutarAsync(
                DatosEnviosPruebas.Solicitud(), operador.Identificador, CancellationToken.None);
            Assert.Equal(calculoPreciso, registroPreciso.Cobro);
            contexto.ChangeTracker.Clear();
            Envio envioPreciso = await contexto.Envios.AsNoTracking().SingleAsync(
                (Envio envio) => envio.Identificador == registroPreciso.Identificador);
            Assert.Equal(0.012345m, envioPreciso.Liquidacion!.PorcentajeRecargo);
            Assert.Equal(0.1955m, envioPreciso.Liquidacion.PorcentajeIva);
            Assert.Equal(54461.64m, envioPreciso.Liquidacion.Total);

            await contexto.Database.ExecuteSqlRawAsync("UPDATE [ParametrosCotizacion] SET [TasaIva] = 1.1 WHERE [Identificador] = 1");
            await Assert.ThrowsAsync<ParametrosCotizacionNoDisponiblesExcepcion>(() => consultar.EjecutarAsync(CancellationToken.None));
            await Assert.ThrowsAsync<ParametrosCotizacionNoDisponiblesExcepcion>(() => registrar.EjecutarAsync(solicitud, operador.Identificador, CancellationToken.None));
            contexto.ChangeTracker.Clear();
            ConsultarDocumentosEnvio documentos = new(new RepositorioEnvios(contexto), new RepositorioCiudades(contexto));
            DocumentosEnvioDto original = await documentos.EjecutarAsync(registrado.NumeroGuia, CancellationToken.None);
            Assert.Equal(82541.25m, original.Factura!.Cobro.Total);
            Assert.Equal(0.1m, original.Factura.Cobro.PorcentajeIva);
            Assert.Equal(5, original.Factura.KilosAdicionales);
            DocumentosEnvioDto preciso = await documentos.EjecutarAsync(registroPreciso.NumeroGuia, CancellationToken.None);
            Assert.Equal(54461.64m, preciso.Factura!.Cobro.Total);
            Assert.Equal(0.012345m, preciso.Factura.Cobro.PorcentajeRecargo);
            Assert.Equal(0.1955m, preciso.Factura.Cobro.PorcentajeIva);
            Assert.Equal(0.024m, preciso.Remesa.Paquete.Volumen);
            Assert.Empty(contexto.ChangeTracker.Entries());
            Assert.Null(await new RepositorioEnvios(contexto).ObtenerPorNumeroGuiaAsync(9999999, CancellationToken.None));
            await Assert.ThrowsAnyAsync<OperationCanceledException>(() => new RepositorioEnvios(contexto)
                .ObtenerPorNumeroGuiaAsync(registroPreciso.NumeroGuia, new CancellationToken(true)));
            Assert.Equal(2, await contexto.Envios.CountAsync());
            Assert.Equal(1000002, (await contexto.ConsecutivosEnvio.SingleAsync()).UltimoNumero);
        }
        finally
        {
            Assert.StartsWith("PruebaTecnica_Pruebas_", contexto.Database.GetDbConnection().Database);
            await contexto.Database.EnsureDeletedAsync();
        }
    }
}
