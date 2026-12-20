using MS.InterLogistico.backend.Dominio.Entidades;

namespace MS.InterLogistico.backend.Dominio.Interfaces.Repositorios;

public interface IRepositorioCiudades
{
    Task<IReadOnlyList<Ciudad>> ListarAsync(CancellationToken cancelacion);
    Task<bool> ExisteAsync(string codigo, CancellationToken cancelacion);
}
