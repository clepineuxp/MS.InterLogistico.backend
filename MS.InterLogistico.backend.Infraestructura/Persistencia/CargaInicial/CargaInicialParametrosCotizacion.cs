using Microsoft.EntityFrameworkCore;
using MS.InterLogistico.backend.Dominio.Entidades;

namespace MS.InterLogistico.backend.Infraestructura.Persistencia.CargaInicial;

public sealed class CargaInicialParametrosCotizacion
{
    public void Ejecutar(ContextoBaseDatos contexto)
    {
        if (!contexto.ParametrosCotizacion.Any((ParametrosCotizacion parametros) => parametros.Identificador == 1))
        {
            contexto.ParametrosCotizacion.Add(CrearParametros());
        }
        HashSet<int> existentes = contexto.RangosValorDeclarado.Select((RangoValorDeclarado rango) => rango.Identificador).ToHashSet();
        contexto.RangosValorDeclarado.AddRange(CrearRangos().Where((RangoValorDeclarado rango) => !existentes.Contains(rango.Identificador)));
        contexto.SaveChanges();
    }

    public async Task EjecutarAsync(ContextoBaseDatos contexto, CancellationToken cancelacion)
    {
        if (!await contexto.ParametrosCotizacion.AnyAsync((ParametrosCotizacion parametros) => parametros.Identificador == 1, cancelacion))
        {
            contexto.ParametrosCotizacion.Add(CrearParametros());
        }
        HashSet<int> existentes = (await contexto.RangosValorDeclarado.Select((RangoValorDeclarado rango) => rango.Identificador)
            .ToArrayAsync(cancelacion)).ToHashSet();
        contexto.RangosValorDeclarado.AddRange(CrearRangos().Where((RangoValorDeclarado rango) => !existentes.Contains(rango.Identificador)));
        await contexto.SaveChangesAsync(cancelacion);
    }

    private static ParametrosCotizacion CrearParametros() => new()
    {
        Identificador = 1,
        TarifaBase = 45000,
        PesoBase = 5,
        ValorKilogramoAdicional = 2000,
        ValorDeclaradoMaximo = 1500000,
        VolumenMaximo = 1.2m,
        FactorVolumetrico = 6000,
        TasaIva = 0.19m
    };

    private static RangoValorDeclarado[] CrearRangos() =>
    [
        CrearRango(1, 0, 100000, 0.01m),
        CrearRango(2, 100000, 500000, 0.015m),
        CrearRango(3, 500000, 750000, 0.025m),
        CrearRango(4, 750000, 1000000, 0.03m),
        CrearRango(5, 1000000, 1500000, 0.04m)
    ];

    private static RangoValorDeclarado CrearRango(int identificador, decimal desde, decimal hasta, decimal porcentaje) => new()
    {
        Identificador = identificador,
        ParametrosCotizacionIdentificador = 1,
        DesdeExclusivo = desde,
        HastaIncluido = hasta,
        Porcentaje = porcentaje
    };
}
