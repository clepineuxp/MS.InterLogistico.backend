using MS.InterLogistico.backend.Aplicacion.CasosDeUso;
using MS.InterLogistico.backend.Dominio.Dtos;

namespace Tests.Aplicacion;

public sealed class ConsultarEstadoSistemaPruebas
{
    [Fact]
    public void Ejecutar_DevuelveEstadoYFechaDelProveedor()
    {
        DateTimeOffset fechaEsperada = new(2026, 12, 19, 12, 0, 0, TimeSpan.Zero);
        ConsultarEstadoSistema casoDeUso = new(new ProveedorTiempoFijo(fechaEsperada));

        EstadoSistemaDto resultado = casoDeUso.Ejecutar();

        Assert.Equal("MS.InterLogistico.backend", resultado.Nombre);
        Assert.Equal("Disponible", resultado.Estado);
        Assert.Equal(fechaEsperada, resultado.FechaUtc);
    }

    private sealed class ProveedorTiempoFijo(DateTimeOffset fecha) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => fecha;
    }
}
