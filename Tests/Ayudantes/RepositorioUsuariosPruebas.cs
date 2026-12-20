using MS.InterLogistico.backend.Dominio.Entidades;
using MS.InterLogistico.backend.Dominio.Interfaces.Repositorios;

namespace Tests.Ayudantes;

public sealed class RepositorioUsuariosPruebas : IRepositorioUsuarios
{
    public Usuario? Usuario { get; set; }
    public string? NombreConsultado { get; private set; }

    public Task<Usuario?> ObtenerPorNombreNormalizadoAsync(string nombreNormalizado, CancellationToken cancelacion)
    {
        cancelacion.ThrowIfCancellationRequested();
        NombreConsultado = nombreNormalizado;
        return Task.FromResult(Usuario?.NombreUsuarioNormalizado == nombreNormalizado ? Usuario : null);
    }
}
