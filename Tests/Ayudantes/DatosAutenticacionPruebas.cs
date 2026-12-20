using System.Security.Cryptography;
using MS.InterLogistico.backend.Dominio.Entidades;
using MS.InterLogistico.backend.Dominio.Enums;
using MS.InterLogistico.backend.Infraestructura.Seguridad;

namespace Tests.Ayudantes;

public static class DatosAutenticacionPruebas
{
    public const string NombreUsuario = "operador.prueba";
    public const string Contrasena = "PruebaLogistica!2026";
    public static readonly string ClaveFirma = Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));
    public static readonly ProtectorContrasenas Protector = new();

    public static Usuario CrearUsuario()
    {
        return new Usuario
        {
            Identificador = Guid.NewGuid(),
            NombreUsuario = NombreUsuario,
            NombreUsuarioNormalizado = "OPERADOR.PRUEBA",
            HashContrasena = Protector.CrearHash(Contrasena),
            Rol = RolUsuario.Operador,
            Activo = true,
            FechaCreacionUtc = DateTimeOffset.UtcNow
        };
    }
}
