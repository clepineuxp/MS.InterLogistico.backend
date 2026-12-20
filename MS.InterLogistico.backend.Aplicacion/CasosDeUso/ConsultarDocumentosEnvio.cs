using MS.InterLogistico.backend.Aplicacion.Ayudantes;
using MS.InterLogistico.backend.Aplicacion.Excepciones;
using MS.InterLogistico.backend.Dominio.Dtos;
using MS.InterLogistico.backend.Dominio.Entidades;
using MS.InterLogistico.backend.Dominio.Interfaces.CasosDeUso;
using MS.InterLogistico.backend.Dominio.Interfaces.Repositorios;

namespace MS.InterLogistico.backend.Aplicacion.CasosDeUso;

public sealed class ConsultarDocumentosEnvio(IRepositorioEnvios envios, IRepositorioCiudades ciudades) : IConsultarDocumentosEnvio
{
    public async Task<DocumentosEnvioDto> EjecutarAsync(long numeroGuia, CancellationToken cancelacion)
    {
        if (numeroGuia < 1000001) { throw new EnvioNoEncontradoExcepcion(); }
        Envio envio = await envios.ObtenerPorNumeroGuiaAsync(numeroGuia, cancelacion)
            ?? throw new EnvioNoEncontradoExcepcion();
        IReadOnlyList<Ciudad> catalogo = await ciudades.ListarAsync(cancelacion);
        ContactoDocumentoEnvioDto remitente = DocumentoEnvioAyudante.CrearContacto(envio.Remitente, catalogo);
        ContactoDocumentoEnvioDto destinatario = DocumentoEnvioAyudante.CrearContacto(envio.Destinatario, catalogo);
        PaqueteDocumentoEnvioDto paquete = new(envio.Peso, envio.Largo, envio.Ancho, envio.Alto, envio.Volumen, envio.ValorDeclarado);
        RemesaEnvioDto remesa = new(envio.Identificador, envio.NumeroGuia, envio.FechaRegistroUtc, remitente, destinatario, paquete);
        FacturaEnvioDto? factura = null;
        if (envio.Liquidacion is CostoEnvio costo)
        {
            ResultadoCotizacionDto cobro = new(envio.Volumen, costo.ValorBruto, costo.PorcentajeRecargo,
                costo.CargoValorDeclarado, costo.Subtotal, costo.PorcentajeIva, costo.Iva, costo.Total);
            factura = new FacturaEnvioDto(envio.NumeroGuia, envio.FechaRegistroUtc, remitente, cobro,
                costo.PesoBase, costo.TarifaBase, costo.ValorKilogramoAdicional, Math.Max(0, envio.Peso - costo.PesoBase));
        }
        return new DocumentosEnvioDto(remesa, factura);
    }
}
