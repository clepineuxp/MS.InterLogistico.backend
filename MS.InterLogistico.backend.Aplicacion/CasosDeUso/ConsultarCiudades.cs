using MS.InterLogistico.backend.Dominio.Dtos;
using MS.InterLogistico.backend.Dominio.Entidades;
using MS.InterLogistico.backend.Dominio.Interfaces.CasosDeUso;
using MS.InterLogistico.backend.Dominio.Interfaces.Repositorios;

namespace MS.InterLogistico.backend.Aplicacion.CasosDeUso;

public sealed class ConsultarCiudades(IRepositorioCiudades repositorio) : IConsultarCiudades
{
    public async Task<IReadOnlyList<CiudadDto>> EjecutarAsync(CancellationToken cancelacion)
    {
        IReadOnlyList<Ciudad> ciudades = await repositorio.ListarAsync(cancelacion);
        return ciudades.Select((Ciudad ciudad) => new CiudadDto(ciudad.Codigo, ciudad.Nombre, ciudad.Departamento)).ToArray();
    }
}
