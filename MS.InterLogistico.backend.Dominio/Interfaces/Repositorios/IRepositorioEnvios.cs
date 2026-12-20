using MS.InterLogistico.backend.Dominio.Entidades;

namespace MS.InterLogistico.backend.Dominio.Interfaces.Repositorios;

public interface IRepositorioEnvios
{
    Task AgregarAsync(Envio envio, CancellationToken cancelacion);
}
