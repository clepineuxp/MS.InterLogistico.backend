using MS.InterLogistico.backend.Dominio.Dtos;
using MS.InterLogistico.backend.Dominio.Entidades;

namespace MS.InterLogistico.backend.Dominio.Interfaces.Puertos;

public interface IEmisorTokenAcceso
{
    RespuestaAutenticacionDto Emitir(Usuario usuario);
}
