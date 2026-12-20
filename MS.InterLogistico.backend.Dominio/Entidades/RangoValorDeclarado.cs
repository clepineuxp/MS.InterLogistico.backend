namespace MS.InterLogistico.backend.Dominio.Entidades;

public sealed class RangoValorDeclarado
{
    public int Identificador { get; set; }
    public int ParametrosCotizacionIdentificador { get; set; }
    public decimal DesdeExclusivo { get; set; }
    public decimal HastaIncluido { get; set; }
    public decimal Porcentaje { get; set; }
}
