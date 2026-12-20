using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using MS.InterLogistico.backend.Dominio.Entidades;
using MS.InterLogistico.backend.Dominio.Interfaces.Repositorios;
using MS.InterLogistico.backend.Infraestructura.Persistencia;

namespace MS.InterLogistico.backend.Infraestructura.Repositorios;

public sealed class RepositorioEnvios(ContextoBaseDatos contexto) : IRepositorioEnvios
{
    public Task<Envio?> ObtenerPorNumeroGuiaAsync(long numeroGuia, CancellationToken cancelacion) =>
        contexto.Envios.AsNoTracking().Include((Envio envio) => envio.Liquidacion)
            .SingleOrDefaultAsync((Envio envio) => envio.NumeroGuia == numeroGuia, cancelacion);

    public async Task AgregarAsync(Envio envio, CancellationToken cancelacion)
    {
        await using IDbContextTransaction transaccion = await contexto.Database.BeginTransactionAsync(cancelacion);
        await contexto.Database.ExecuteSqlRawAsync(
            "UPDATE [ConsecutivosEnvio] SET [UltimoNumero] = [UltimoNumero] + 1 WHERE [Identificador] = 1", cancelacion);
        long? numero = await contexto.ConsecutivosEnvio.AsNoTracking()
            .Where((ConsecutivoEnvio consecutivo) => consecutivo.Identificador == 1)
            .Select((ConsecutivoEnvio consecutivo) => (long?)consecutivo.UltimoNumero).SingleOrDefaultAsync(cancelacion);
        if (numero is null)
        {
            throw new InvalidOperationException("El consecutivo de envios no esta inicializado.");
        }
        envio.NumeroGuia = numero.Value;
        if (envio.Liquidacion is not null)
        {
            envio.Liquidacion.Identificador = envio.Identificador;
            envio.Liquidacion.NumeroGuia = numero.Value;
        }
        contexto.Envios.Add(envio);
        await contexto.SaveChangesAsync(cancelacion);
        await transaccion.CommitAsync(cancelacion);
    }
}
