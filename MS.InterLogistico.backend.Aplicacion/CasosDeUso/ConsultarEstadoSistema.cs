using MS.InterLogistico.backend.Dominio.Dtos;
using MS.InterLogistico.backend.Dominio.Interfaces.CasosDeUso;

namespace MS.InterLogistico.backend.Aplicacion.CasosDeUso;

public sealed class ConsultarEstadoSistema(TimeProvider proveedorTiempo) : IConsultarEstadoSistema
{
    public EstadoSistemaDto Ejecutar()
    {
        return new EstadoSistemaDto("MS.InterLogistico.backend", "Disponible", proveedorTiempo.GetUtcNow());
    }
}
