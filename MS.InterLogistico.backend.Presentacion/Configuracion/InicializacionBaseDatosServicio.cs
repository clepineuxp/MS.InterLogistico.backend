using Microsoft.Extensions.Options;
using MS.InterLogistico.backend.Dominio.Interfaces.Puertos;

namespace MS.InterLogistico.backend.Presentacion.Configuracion;

public sealed class InicializacionBaseDatosServicio(
    IServiceScopeFactory fabricaAlcances,
    IOptions<OpcionesInicializacionBaseDatos> opciones) : IHostedService
{
    public async Task StartAsync(CancellationToken cancelacion)
    {
        if (!opciones.Value.AplicarMigracionesAlIniciar)
        {
            return;
        }
        await using AsyncServiceScope alcance = fabricaAlcances.CreateAsyncScope();
        IInicializadorBaseDatos inicializador = alcance.ServiceProvider.GetRequiredService<IInicializadorBaseDatos>();
        await inicializador.InicializarAsync(cancelacion);
    }

    public Task StopAsync(CancellationToken cancelacion) => Task.CompletedTask;
}
