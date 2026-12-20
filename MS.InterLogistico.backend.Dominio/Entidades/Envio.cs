using MS.InterLogistico.backend.Dominio.Common;

namespace MS.InterLogistico.backend.Dominio.Entidades;

public sealed class Envio
{
    public Guid Identificador { get; set; }
    public long NumeroGuia { get; set; }
    public LiquidacionEnvio? Liquidacion { get; set; }
    public Guid OperadorIdentificador { get; set; }
    public DateTimeOffset FechaRegistroUtc { get; set; }
    public ContactoEnvio Remitente { get; set; } = new();
    public ContactoEnvio Destinatario { get; set; } = new();
    public decimal Peso { get; set; }
    public decimal Largo { get; set; }
    public decimal Ancho { get; set; }
    public decimal Alto { get; set; }
    public decimal Volumen { get; set; }
    public decimal ValorDeclarado { get; set; }
}
