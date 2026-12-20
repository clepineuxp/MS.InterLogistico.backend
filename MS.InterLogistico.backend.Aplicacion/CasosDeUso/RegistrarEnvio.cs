using MS.InterLogistico.backend.Aplicacion.Ayudantes;
using MS.InterLogistico.backend.Aplicacion.Excepciones;
using MS.InterLogistico.backend.Dominio.Common;
using MS.InterLogistico.backend.Dominio.Dtos;
using MS.InterLogistico.backend.Dominio.Entidades;
using MS.InterLogistico.backend.Dominio.Interfaces.CasosDeUso;
using MS.InterLogistico.backend.Dominio.Interfaces.Repositorios;

namespace MS.InterLogistico.backend.Aplicacion.CasosDeUso;

public sealed class RegistrarEnvio(IRepositorioEnvios envios, IRepositorioCiudades ciudades,
    IRepositorioParametrosCotizacion parametros, TimeProvider proveedorTiempo) : IRegistrarEnvio
{
    public async Task<EnvioRegistradoDto> EjecutarAsync(SolicitudEnvioDto solicitud, Guid operador, CancellationToken cancelacion)
    {
        if (operador == Guid.Empty || solicitud.Paquete is null
            || !ContratoRegistroAyudante.EsValido(solicitud.Paquete))
        {
            throw new EnvioInvalidoExcepcion("Ingrese un paquete valido y un operador autenticado.");
        }
        ContactoEnvio remitente = ContactoEnvioAyudante.Crear(solicitud.Remitente);
        ContactoEnvio destinatario = ContactoEnvioAyudante.Crear(solicitud.Destinatario);
        if (!await ciudades.ExisteAsync(remitente.CodigoCiudad, cancelacion)
            || !await ciudades.ExisteAsync(destinatario.CodigoCiudad, cancelacion))
        {
            throw new EnvioInvalidoExcepcion("Seleccione ciudades existentes en el catalogo de origen y destino.");
        }
        SolicitudCotizacionDto paquete = solicitud.Paquete;
        decimal[] medidas = [paquete.Peso, paquete.Largo, paquete.Ancho, paquete.Alto];
        if (medidas.Any((decimal medida) => medida * 1000 != decimal.Truncate(medida * 1000)))
        {
            throw new EnvioInvalidoExcepcion("El peso y las medidas admiten hasta tres decimales.");
        }
        ParametrosCotizacion configuracion = await ParametrosCotizacionAyudante.ObtenerAsync(parametros, cancelacion);
        string? errorPaquete = PaqueteAyudante.ObtenerError(paquete, configuracion);
        if (errorPaquete is not null) { throw new EnvioInvalidoExcepcion(errorPaquete); }
        ResultadoCotizacionDto cobro = LiquidacionPaqueteAyudante.Calcular(paquete, configuracion);
        Envio envio = new()
        {
            Identificador = Guid.NewGuid(),
            OperadorIdentificador = operador,
            FechaRegistroUtc = proveedorTiempo.GetUtcNow(),
            Remitente = remitente,
            Destinatario = destinatario,
            Peso = paquete.Peso,
            Largo = paquete.Largo,
            Ancho = paquete.Ancho,
            Alto = paquete.Alto,
            Volumen = paquete.Largo * paquete.Ancho * paquete.Alto,
            ValorDeclarado = paquete.ValorDeclarado,
            Liquidacion = new LiquidacionEnvio
            {
                PesoBase = configuracion.PesoBase,
                TarifaBase = configuracion.TarifaBase,
                ValorKilogramoAdicional = configuracion.ValorKilogramoAdicional,
                ValorBruto = cobro.ValorBruto,
                PorcentajeRecargo = cobro.PorcentajeRecargo,
                CargoValorDeclarado = cobro.CargoValorDeclarado,
                Subtotal = cobro.Subtotal,
                PorcentajeIva = cobro.PorcentajeIva,
                Iva = cobro.Iva,
                Total = cobro.Total
            }
        };
        await envios.AgregarAsync(envio, cancelacion);
        return new EnvioRegistradoDto(envio.Identificador, envio.FechaRegistroUtc, envio.Volumen,
            envio.NumeroGuia, cobro, configuracion.PesoBase, configuracion.TarifaBase,
            configuracion.ValorKilogramoAdicional, Math.Max(0, paquete.Peso - configuracion.PesoBase));
    }
}
