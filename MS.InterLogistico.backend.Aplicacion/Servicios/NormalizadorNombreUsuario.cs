using MS.InterLogistico.backend.Dominio.Interfaces.Servicios;

namespace MS.InterLogistico.backend.Aplicacion.Servicios;

public sealed class NormalizadorNombreUsuario : INormalizadorNombreUsuario
{
    public string Normalizar(string nombreUsuario) => nombreUsuario.Trim().ToUpperInvariant();
}
