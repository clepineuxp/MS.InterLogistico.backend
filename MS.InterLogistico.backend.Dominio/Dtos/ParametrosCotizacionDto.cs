namespace MS.InterLogistico.backend.Dominio.Dtos;

public sealed record RangoValorDeclaradoDto(decimal DesdeExclusivo, decimal HastaIncluido, decimal Porcentaje);

public sealed record ParametrosCotizacionDto(decimal TarifaBase, decimal PesoBase, decimal ValorKilogramoAdicional,
    decimal ValorDeclaradoMaximo, decimal VolumenMaximo, decimal TasaIva, IReadOnlyList<RangoValorDeclaradoDto> Rangos,
    decimal FactorVolumetrico);
