using MS.InterLogistico.backend.Aplicacion.Excepciones;
using MS.InterLogistico.backend.Dominio.Dtos;
using MS.InterLogistico.backend.Dominio.Entidades;
using MS.InterLogistico.backend.Dominio.Interfaces.CasosDeUso;
using MS.InterLogistico.backend.Dominio.Interfaces.Puertos;
using MS.InterLogistico.backend.Dominio.Interfaces.Repositorios;
using MS.InterLogistico.backend.Dominio.Interfaces.Servicios;

namespace MS.InterLogistico.backend.Aplicacion.CasosDeUso;

public sealed class AutenticarUsuario(
    IRepositorioUsuarios repositorioUsuarios,
    INormalizadorNombreUsuario normalizador,
    IProtectorContrasenas protectorContrasenas,
    IEmisorTokenAcceso emisorToken) : IAutenticarUsuario
{
    public async Task<RespuestaAutenticacionDto> EjecutarAsync(
        SolicitudAutenticacionDto solicitud, CancellationToken cancelacion)
    {
        string nombreNormalizado = normalizador.Normalizar(solicitud.NombreUsuario);
        Usuario? usuario = await repositorioUsuarios.ObtenerPorNombreNormalizadoAsync(nombreNormalizado, cancelacion);
        bool contrasenaValida = protectorContrasenas.Verificar(usuario?.HashContrasena, solicitud.Contrasena);

        if (usuario is null || !usuario.Activo || !contrasenaValida)
        {
            throw new CredencialesInvalidasExcepcion();
        }

        return emisorToken.Emitir(usuario);
    }
}
