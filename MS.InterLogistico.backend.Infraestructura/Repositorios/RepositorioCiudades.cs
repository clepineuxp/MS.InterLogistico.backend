using Microsoft.EntityFrameworkCore;
using MS.InterLogistico.backend.Dominio.Entidades;
using MS.InterLogistico.backend.Dominio.Interfaces.Repositorios;
using MS.InterLogistico.backend.Infraestructura.Persistencia;

namespace MS.InterLogistico.backend.Infraestructura.Repositorios;

public sealed class RepositorioCiudades(ContextoBaseDatos contexto) : IRepositorioCiudades
{
    public async Task<IReadOnlyList<Ciudad>> ListarAsync(CancellationToken cancelacion) =>
        await contexto.Ciudades.AsNoTracking().OrderBy((Ciudad ciudad) => ciudad.Nombre).ToArrayAsync(cancelacion);

    public Task<bool> ExisteAsync(string codigo, CancellationToken cancelacion) =>
        contexto.Ciudades.AnyAsync((Ciudad ciudad) => ciudad.Codigo == codigo, cancelacion);
}
