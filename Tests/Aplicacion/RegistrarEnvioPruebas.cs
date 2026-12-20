using MS.InterLogistico.backend.Aplicacion.CasosDeUso;
using MS.InterLogistico.backend.Aplicacion.Excepciones;
using MS.InterLogistico.backend.Dominio.Dtos;
using MS.InterLogistico.backend.Dominio.Entidades;
using Tests.Ayudantes;

namespace Tests.Aplicacion;

public sealed class RegistrarEnvioPruebas
{
    [Theory]
    [InlineData("CC", "12345")]
    [InlineData("CE", "23456")]
    [InlineData("NIT", "900123456")]
    [InlineData("Pasaporte", "AB12345")]
    public async Task Registrar_ConservaDatosSeparadosUnicodeYOperador(string tipo, string numero)
    {
        RepositorioEnviosPruebas envios = new();
        RegistrarEnvio caso = CrearCaso(envios);
        Guid operador = Guid.NewGuid();
        SolicitudEnvioDto solicitud = DatosEnviosPruebas.Solicitud();
        solicitud = solicitud with
        {
            Remitente = solicitud.Remitente with { TipoDocumento = tipo, NumeroDocumento = numero, SegundoNombre = "José", SegundoApellido = "Peña" }
        };
        EnvioRegistradoDto resultado = await caso.EjecutarAsync(solicitud, operador, CancellationToken.None);
        Envio envio = Assert.Single(envios.Envios);
        Assert.Equal(operador, envio.OperadorIdentificador);
        Assert.Equal("María", envio.Remitente.PrimerNombre);
        Assert.Equal("José", envio.Remitente.SegundoNombre);
        Assert.Equal("Muñoz", envio.Remitente.PrimerApellido);
        Assert.Equal("Peña", envio.Remitente.SegundoApellido);
        Assert.Equal("", envio.Destinatario.SegundoNombre);
        Assert.Equal("05001", envio.Destinatario.CodigoCiudad);
        Assert.Equal(numero, envio.Remitente.NumeroDocumento);
        Assert.Equal(0.024m, resultado.Volumen);
        Assert.Equal(envio.Identificador, resultado.Identificador);
        Assert.NotEqual(Guid.Empty, resultado.Identificador);
        Assert.Equal(1000001, resultado.NumeroGuia);
        Assert.Equal(54085.5m, resultado.Cobro.Total);
        Assert.Equal(resultado.Cobro.Total, envio.Liquidacion!.Total);
        Assert.InRange(resultado.FechaRegistroUtc, DateTimeOffset.UtcNow.AddMinutes(-1), DateTimeOffset.UtcNow);
    }

    [Theory]
    [MemberData(nameof(SolicitudesInvalidas))]
    public async Task Registrar_RechazaDatosSinPersistir(SolicitudEnvioDto solicitud)
    {
        RepositorioEnviosPruebas envios = new();
        await Assert.ThrowsAsync<EnvioInvalidoExcepcion>(() =>
            CrearCaso(envios).EjecutarAsync(solicitud, Guid.NewGuid(), CancellationToken.None));
        Assert.Empty(envios.Envios);
    }

    public static IEnumerable<object[]> SolicitudesInvalidas()
    {
        SolicitudEnvioDto valida = DatosEnviosPruebas.Solicitud();
        yield return [valida with { Remitente = null! }];
        yield return [valida with { Destinatario = null! }];
        yield return [valida with { Paquete = null! }];
        yield return [valida with { Remitente = valida.Remitente with { PrimerNombre = "Ana1" } }];
        yield return [valida with { Remitente = valida.Remitente with { SegundoApellido = "Peña!" } }];
        yield return [valida with { Remitente = valida.Remitente with { NumeroDocumento = "AB123" } }];
        yield return [valida with { Destinatario = valida.Destinatario with { TipoDocumento = "Otro" } }];
        yield return [valida with { Remitente = valida.Remitente with { CodigoCiudad = "99999" } }];
        yield return [valida with { Destinatario = valida.Destinatario with { CodigoCiudad = "99999" } }];
        yield return [valida with { Destinatario = valida.Destinatario with { Telefono = "300 123" } }];
        yield return [valida with { Paquete = valida.Paquete with { Peso = 0 } }];
        yield return [valida with { Paquete = valida.Paquete with { Alto = -1 } }];
        yield return [valida with { Paquete = valida.Paquete with { Peso = 1.2345m } }];
        yield return [valida with { Paquete = valida.Paquete with { ValorDeclarado = 1.5m } }];
        yield return [valida with { Paquete = valida.Paquete with { ValorDeclarado = 1500001 } }];
        yield return [valida with { Paquete = valida.Paquete with { Largo = 1.21m, Ancho = 1, Alto = 1 } }];
    }

    [Fact]
    public async Task Registrar_ConsultaLimitesActualizadosYAdmiteFronterasExactas()
    {
        RepositorioEnviosPruebas envios = new();
        RepositorioParametrosPruebas parametros = new();
        RegistrarEnvio caso = CrearCaso(envios, parametros);
        SolicitudEnvioDto solicitud = DatosEnviosPruebas.Solicitud() with
        { Paquete = new SolicitudCotizacionDto(5, 1.2m, 1, 1, 1500000) };
        await caso.EjecutarAsync(solicitud, Guid.NewGuid(), CancellationToken.None);
        parametros.Parametros!.VolumenMaximo = 1.1m;
        await Assert.ThrowsAsync<EnvioInvalidoExcepcion>(() => caso.EjecutarAsync(solicitud, Guid.NewGuid(), CancellationToken.None));
        parametros.Parametros.VolumenMaximo = 1.2m;
        parametros.Parametros.ValorDeclaradoMaximo = 1400000;
        await Assert.ThrowsAsync<EnvioInvalidoExcepcion>(() => caso.EjecutarAsync(solicitud, Guid.NewGuid(), CancellationToken.None));
        Assert.Single(envios.Envios);
    }

    [Fact]
    public async Task Registrar_ValidaOperadorParametrosYCancelacion()
    {
        RepositorioEnviosPruebas envios = new();
        RegistrarEnvio caso = CrearCaso(envios);
        await Assert.ThrowsAsync<EnvioInvalidoExcepcion>(() =>
            caso.EjecutarAsync(DatosEnviosPruebas.Solicitud(), Guid.Empty, CancellationToken.None));
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
            caso.EjecutarAsync(DatosEnviosPruebas.Solicitud(), Guid.NewGuid(), new CancellationToken(true)));
        await Assert.ThrowsAsync<ParametrosCotizacionNoDisponiblesExcepcion>(() =>
            CrearCaso(envios, new RepositorioParametrosPruebas { Parametros = null })
                .EjecutarAsync(DatosEnviosPruebas.Solicitud(), Guid.NewGuid(), CancellationToken.None));
        Assert.Empty(envios.Envios);
    }

    private static RegistrarEnvio CrearCaso(RepositorioEnviosPruebas envios, RepositorioParametrosPruebas? parametros = null) =>
        new(envios, new RepositorioCiudadesPruebas(), parametros ?? new RepositorioParametrosPruebas(), TimeProvider.System);

    [Theory]
    [InlineData(4, 80000, 54085.50, 0)]
    [InlineData(8, 600000, 62207.25, 3)]
    [InlineData(15, 1200000, 80444, 10)]
    public async Task Registrar_ConfirmaLaLiquidacionDelServidorYConservaSuHistorico(decimal peso,
        decimal declarado, decimal esperado, decimal kilosAdicionales)
    {
        RepositorioEnviosPruebas envios = new();
        RepositorioParametrosPruebas parametros = new();
        RegistrarEnvio caso = CrearCaso(envios, parametros);
        SolicitudEnvioDto solicitud = DatosEnviosPruebas.Solicitud();
        solicitud = solicitud with { Paquete = solicitud.Paquete with { Peso = peso, ValorDeclarado = declarado } };
        EnvioRegistradoDto resultado = await caso.EjecutarAsync(solicitud, Guid.NewGuid(), CancellationToken.None);
        Assert.Equal(esperado, resultado.Cobro.Total);
        Assert.Equal(kilosAdicionales, resultado.KilosAdicionales);
        Assert.Equal(45000, resultado.TarifaBase);
        Assert.Equal(5, resultado.PesoBase);
        Assert.Equal(2000, resultado.ValorKilogramoAdicional);
        parametros.Parametros!.TarifaBase = 90000;
        parametros.Parametros.TasaIva = 0.1m;
        Assert.Equal(esperado, envios.Envios[0].Liquidacion!.Total);
        Assert.Equal(0.19m, envios.Envios[0].Liquidacion!.PorcentajeIva);
        EnvioRegistradoDto siguiente = await caso.EjecutarAsync(solicitud, Guid.NewGuid(), CancellationToken.None);
        Assert.Equal(1000002, siguiente.NumeroGuia);
        Assert.NotEqual(resultado.Cobro.Total, siguiente.Cobro.Total);
        Assert.Equal(0.1m, siguiente.Cobro.PorcentajeIva);
    }
}
