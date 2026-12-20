namespace MS.InterLogistico.backend.Dominio.Entidades;

public sealed class CostoEnvio
{
    public Guid Identificador { get; set; }
    public long NumeroGuia { get; set; }
    public decimal PesoBase { get; set; }
    public decimal TarifaBase { get; set; }
    public decimal ValorKilogramoAdicional { get; set; }
    public decimal ValorBruto { get; set; }
    public decimal PorcentajeRecargo { get; set; }
    public decimal CargoValorDeclarado { get; set; }
    public decimal Subtotal { get; set; }
    public decimal PorcentajeIva { get; set; }
    public decimal Iva { get; set; }
    public decimal Total { get; set; }
}
