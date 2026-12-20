using Microsoft.EntityFrameworkCore;
using MS.InterLogistico.backend.Dominio.Entidades;
using MS.InterLogistico.backend.Dominio.Interfaces.Repositorios;
using MS.InterLogistico.backend.Infraestructura.Persistencia;

namespace MS.InterLogistico.backend.Infraestructura.Repositorios;

public sealed class RepositorioUsuarios(ContextoBaseDatos contexto) : IRepositorioUsuarios
{
    public Task<Usuario?> ObtenerPorNombreNormalizadoAsync(string nombreNormalizado, CancellationToken cancelacion)
    {
        return contexto.Usuarios.AsNoTracking().SingleOrDefaultAsync(
            (Usuario usuario) => usuario.NombreUsuarioNormalizado == nombreNormalizado, cancelacion);
    }
}
