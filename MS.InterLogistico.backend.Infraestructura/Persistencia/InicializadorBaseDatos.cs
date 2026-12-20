using Microsoft.EntityFrameworkCore;
using MS.InterLogistico.backend.Dominio.Interfaces.Puertos;

namespace MS.InterLogistico.backend.Infraestructura.Persistencia;

public sealed class InicializadorBaseDatos(ContextoBaseDatos contexto) : IInicializadorBaseDatos
{
    public Task InicializarAsync(CancellationToken cancelacion) => contexto.Database.MigrateAsync(cancelacion);
}
