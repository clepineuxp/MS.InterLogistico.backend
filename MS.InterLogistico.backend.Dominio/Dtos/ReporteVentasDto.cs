namespace MS.InterLogistico.backend.Dominio.Dtos;

public sealed record VentaReporteDto(long NumeroGuia, string CiudadOrigen, string DireccionOrigen,
    string CiudadDestino, string DireccionDestino, decimal Peso, decimal ValorDeclarado, bool TieneFactura);

public sealed record ReporteVentasDto(IReadOnlyList<VentaReporteDto> Ventas, int TotalRegistros, int Pagina, int TamanoPagina);
