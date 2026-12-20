namespace MS.InterLogistico.backend.Dominio.Entidades;

public sealed class ParametrosCotizacion
{
    public int Identificador { get; set; }
    public decimal TarifaBase { get; set; }
    public decimal PesoBase { get; set; }
    public decimal ValorKilogramoAdicional { get; set; }
    public decimal ValorDeclaradoMaximo { get; set; }
    public decimal VolumenMaximo { get; set; }
    public decimal TasaIva { get; set; }
    public decimal FactorVolumetrico { get; set; }
    public ICollection<RangoValorDeclarado> Rangos { get; set; } = new List<RangoValorDeclarado>();
}
