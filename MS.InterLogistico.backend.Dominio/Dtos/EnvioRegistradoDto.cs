namespace MS.InterLogistico.backend.Dominio.Dtos;

public sealed record EnvioRegistradoDto(Guid Identificador, DateTimeOffset FechaRegistroUtc, decimal Volumen,
    long NumeroGuia, ResultadoCotizacionDto Cobro, decimal PesoBase, decimal TarifaBase,
    decimal ValorKilogramoAdicional, decimal KilosAdicionales);
