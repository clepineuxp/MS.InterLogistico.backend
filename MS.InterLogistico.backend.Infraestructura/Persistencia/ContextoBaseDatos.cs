using Microsoft.EntityFrameworkCore;

namespace MS.InterLogistico.backend.Infraestructura.Persistencia;

public sealed class ContextoBaseDatos(DbContextOptions<ContextoBaseDatos> opciones) : DbContext(opciones)
{
}
