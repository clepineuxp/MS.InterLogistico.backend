using MS.InterLogistico.backend.Dominio.Entidades;

namespace MS.InterLogistico.backend.Dominio.Interfaces.Repositorios;

public interface IRepositorioUsuarios
{
    Task<Usuario?> ObtenerPorNombreNormalizadoAsync(string nombreNormalizado, CancellationToken cancelacion);
}
