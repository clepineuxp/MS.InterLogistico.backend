using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using MS.InterLogistico.backend.Dominio.Entidades;
using MS.InterLogistico.backend.Dominio.Enums;
using MS.InterLogistico.backend.Dominio.Interfaces.Puertos;
using MS.InterLogistico.backend.Dominio.Interfaces.Servicios;

namespace MS.InterLogistico.backend.Infraestructura.Persistencia.CargaInicial;

public sealed class CargaInicialUsuarios(
    IOptions<OpcionesCargaInicial> opciones,
    INormalizadorNombreUsuario normalizador,
    IProtectorContrasenas protector,
    TimeProvider proveedorTiempo)
{
    private static readonly Guid IdentificadorUsuarioPrueba = new("ed5479a8-8b13-41de-aa8f-a609636db12c");

    public void Ejecutar(ContextoBaseDatos contexto)
    {
        if (!opciones.Value.Habilitada)
        {
            return;
        }
        string nombreNormalizado = normalizador.Normalizar(opciones.Value.NombreUsuario);
        if (contexto.Usuarios.Any((Usuario usuario) => usuario.Identificador == IdentificadorUsuarioPrueba
            || usuario.NombreUsuarioNormalizado == nombreNormalizado))
        {
            return;
        }
        contexto.Usuarios.Add(CrearUsuario(nombreNormalizado));
        contexto.SaveChanges();
    }

    public async Task EjecutarAsync(ContextoBaseDatos contexto, CancellationToken cancelacion)
    {
        if (!opciones.Value.Habilitada)
        {
            return;
        }
        string nombreNormalizado = normalizador.Normalizar(opciones.Value.NombreUsuario);
        if (await contexto.Usuarios.AnyAsync((Usuario usuario) => usuario.Identificador == IdentificadorUsuarioPrueba
            || usuario.NombreUsuarioNormalizado == nombreNormalizado, cancelacion))
        {
            return;
        }
        contexto.Usuarios.Add(CrearUsuario(nombreNormalizado));
        await contexto.SaveChangesAsync(cancelacion);
    }

    private Usuario CrearUsuario(string nombreNormalizado)
    {
        return new Usuario
        {
            Identificador = IdentificadorUsuarioPrueba,
            NombreUsuario = opciones.Value.NombreUsuario,
            NombreUsuarioNormalizado = nombreNormalizado,
            HashContrasena = protector.CrearHash(opciones.Value.Contrasena),
            Rol = RolUsuario.Operador,
            Activo = true,
            FechaCreacionUtc = proveedorTiempo.GetUtcNow()
        };
    }
}
