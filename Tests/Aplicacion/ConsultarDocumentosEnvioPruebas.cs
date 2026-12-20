using MS.InterLogistico.backend.Aplicacion.CasosDeUso;
using MS.InterLogistico.backend.Aplicacion.Excepciones;
using MS.InterLogistico.backend.Dominio.Dtos;
using MS.InterLogistico.backend.Dominio.Entidades;
using Tests.Ayudantes;

namespace Tests.Aplicacion;

public sealed class ConsultarDocumentosEnvioPruebas
{
    [Fact]
    public async Task Consultar_DevuelveDatosGuardadosYFacturaSiempreAlRemitenteSinConsultarTarifas()
    {
        RepositorioEnviosPruebas envios = new();
        RepositorioCiudadesPruebas ciudades = new();
        RepositorioParametrosPruebas parametros = new();
        SolicitudEnvioDto solicitud = DatosEnviosPruebas.Solicitud() with
        {
            Remitente = DatosEnviosPruebas.Persona() with { SegundoNombre = "José", SegundoApellido = "Peña" },
            Destinatario = DatosEnviosPruebas.Persona("05001") with { PrimerNombre = "Andrea", NumeroDocumento = "998877" }
        };
        EnvioRegistradoDto registro = await new RegistrarEnvio(envios, ciudades, parametros, TimeProvider.System)
            .EjecutarAsync(solicitud, Guid.NewGuid(), CancellationToken.None);
        parametros.Parametros = null;
        DocumentosEnvioDto documentos = await new ConsultarDocumentosEnvio(envios, ciudades)
            .EjecutarAsync(registro.NumeroGuia, CancellationToken.None);
        Assert.Equal(registro.Identificador, documentos.Remesa.Identificador);
        Assert.Equal(registro.NumeroGuia, documentos.Remesa.NumeroGuia);
        Assert.Equal(registro.FechaRegistroUtc, documentos.Remesa.FechaRegistroUtc);
        Assert.Equal("María", documentos.Remesa.Remitente.PrimerNombre);
        Assert.Equal("José", documentos.Remesa.Remitente.SegundoNombre);
        Assert.Equal("Peña", documentos.Remesa.Remitente.SegundoApellido);
        Assert.Equal("Bogotá D.C.", documentos.Remesa.Remitente.Ciudad);
        Assert.Equal("Andrea", documentos.Remesa.Destinatario.PrimerNombre);
        Assert.Equal("Medellín", documentos.Remesa.Destinatario.Ciudad);
        Assert.Equal("Antioquia", documentos.Remesa.Destinatario.Departamento);
        Assert.Equal(new PaqueteDocumentoEnvioDto(4, 0.4m, 0.3m, 0.2m, 0.024m, 80000), documentos.Remesa.Paquete);
        Assert.NotNull(documentos.Factura);
        Assert.Equal(documentos.Remesa.Remitente, documentos.Factura.Titular);
        Assert.NotEqual(documentos.Remesa.Destinatario, documentos.Factura.Titular);
        Assert.Equal(registro.Cobro, documentos.Factura.Cobro);
        Assert.Equal(registro.NumeroGuia, documentos.Factura.NumeroGuia);
        Assert.Equal(registro.FechaRegistroUtc, documentos.Factura.FechaRegistroUtc);
        Assert.Equal(5, documentos.Factura.PesoBase);
        Assert.Equal(45000, documentos.Factura.TarifaBase);
        Assert.Equal(2000, documentos.Factura.ValorKilogramoAdicional);
        Assert.Equal(0, documentos.Factura.KilosAdicionales);
        Assert.Single(envios.Envios);
    }

    [Fact]
    public async Task Consultar_HistoricoSinCobroPermiteRemesaSinInventarFactura()
    {
        RepositorioEnviosPruebas envios = new();
        await new RegistrarEnvio(envios, new RepositorioCiudadesPruebas(), new RepositorioParametrosPruebas(), TimeProvider.System)
            .EjecutarAsync(DatosEnviosPruebas.Solicitud(), Guid.NewGuid(), CancellationToken.None);
        envios.Envios[0].Liquidacion = null;
        DocumentosEnvioDto documentos = await new ConsultarDocumentosEnvio(envios, new RepositorioCiudadesPruebas())
            .EjecutarAsync(1000001, CancellationToken.None);
        Assert.Equal(1000001, documentos.Remesa.NumeroGuia);
        Assert.Null(documentos.Factura);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(0)]
    [InlineData(1000000)]
    [InlineData(1000001)]
    public async Task Consultar_GuiaInexistenteOInvalidaNoGeneraDocumentos(long guia)
    {
        await Assert.ThrowsAsync<EnvioNoEncontradoExcepcion>(() => new ConsultarDocumentosEnvio(
            new RepositorioEnviosPruebas(), new RepositorioCiudadesPruebas()).EjecutarAsync(guia, CancellationToken.None));
    }

    [Fact]
    public async Task Consultar_CatalogoIncompletoProduceUnErrorControladoYRespetaCancelacion()
    {
        RepositorioEnviosPruebas envios = new();
        RepositorioCiudadesPruebas ciudades = new();
        await new RegistrarEnvio(envios, ciudades, new RepositorioParametrosPruebas(), TimeProvider.System)
            .EjecutarAsync(DatosEnviosPruebas.Solicitud(), Guid.NewGuid(), CancellationToken.None);
        ciudades.Ciudades.Clear();
        ConsultarDocumentosEnvio caso = new(envios, ciudades);
        await Assert.ThrowsAsync<DocumentoEnvioNoDisponibleExcepcion>(() => caso.EjecutarAsync(1000001, CancellationToken.None));
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => caso.EjecutarAsync(1000001, new CancellationToken(true)));
    }
}
