using MS.InterLogistico.backend.Dominio.Entidades;
using MS.InterLogistico.backend.Dominio.Interfaces.Repositorios;

namespace Tests.Ayudantes;

public sealed class RepositorioParametrosPruebas : IRepositorioParametrosCotizacion
{
    public ParametrosCotizacion? Parametros { get; set; } = CrearParametros();

    public Task<ParametrosCotizacion?> ObtenerAsync(CancellationToken cancelacion)
    {
        cancelacion.ThrowIfCancellationRequested();
        return Task.FromResult(Parametros);
    }

    public static ParametrosCotizacion CrearParametros() => new()
    {
        Identificador = 1,
        TarifaBase = 45000,
        PesoBase = 5,
        ValorKilogramoAdicional = 2000,
        ValorDeclaradoMaximo = 1500000,
        VolumenMaximo = 1.2m,
        FactorVolumetrico = 6000,
        TasaIva = 0.19m,
        Rangos = new List<RangoValorDeclarado>
        {
            new() { Identificador = 1, ParametrosCotizacionIdentificador = 1, DesdeExclusivo = 0, HastaIncluido = 100000, Porcentaje = 0.01m },
            new() { Identificador = 2, ParametrosCotizacionIdentificador = 1, DesdeExclusivo = 100000, HastaIncluido = 500000, Porcentaje = 0.015m },
            new() { Identificador = 3, ParametrosCotizacionIdentificador = 1, DesdeExclusivo = 500000, HastaIncluido = 750000, Porcentaje = 0.025m },
            new() { Identificador = 4, ParametrosCotizacionIdentificador = 1, DesdeExclusivo = 750000, HastaIncluido = 1000000, Porcentaje = 0.03m },
            new() { Identificador = 5, ParametrosCotizacionIdentificador = 1, DesdeExclusivo = 1000000, HastaIncluido = 1500000, Porcentaje = 0.04m }
        }
    };
}
