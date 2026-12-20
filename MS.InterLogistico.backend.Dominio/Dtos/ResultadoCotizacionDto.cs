namespace MS.InterLogistico.backend.Dominio.Dtos;

public sealed record ResultadoCotizacionDto(decimal Volumen, decimal ValorBruto, decimal PorcentajeRecargo,
    decimal CargoValorDeclarado, decimal Subtotal, decimal PorcentajeIva, decimal Iva, decimal Total);
