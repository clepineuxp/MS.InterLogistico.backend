using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using MS.InterLogistico.backend.Dominio.Interfaces.Puertos;

namespace MS.InterLogistico.backend.Infraestructura.Seguridad;

public sealed class ProtectorContrasenas : IProtectorContrasenas
{
    private readonly PasswordHasher<object> _protector = new(Options.Create(new PasswordHasherOptions
    {
        IterationCount = 210_000
    }));
    private readonly object _contexto = new();
    private readonly string _hashAlternativo;

    public ProtectorContrasenas()
    {
        _hashAlternativo = _protector.HashPassword(_contexto, Guid.NewGuid().ToString());
    }

    public string CrearHash(string contrasena) => _protector.HashPassword(_contexto, contrasena);

    public bool Verificar(string? hashContrasena, string contrasena)
    {
        bool hashAusente = string.IsNullOrEmpty(hashContrasena);
        string hashAVerificar = hashAusente ? _hashAlternativo : hashContrasena!;
        try
        {
            PasswordVerificationResult resultado = _protector.VerifyHashedPassword(_contexto, hashAVerificar, contrasena);
            return !hashAusente && resultado != PasswordVerificationResult.Failed;
        }
        catch (FormatException)
        {
            return false;
        }
    }
}
