using Microsoft.EntityFrameworkCore;

namespace MS.InterLogistico.backend.Infraestructura.Persistencia.CargaInicial;

public sealed class CargaInicialSistema(CargaInicialUsuarios usuarios)
{
    public void Ejecutar(ContextoBaseDatos contexto)
    {
        if (!contexto.Database.GetAppliedMigrations().Any()) { return; }
        usuarios.Ejecutar(contexto);
    }

    public async Task EjecutarAsync(ContextoBaseDatos contexto, CancellationToken cancelacion)
    {
        if (!(await contexto.Database.GetAppliedMigrationsAsync(cancelacion)).Any()) { return; }
        await usuarios.EjecutarAsync(contexto, cancelacion);
    }
}
