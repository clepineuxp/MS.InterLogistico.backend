using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Tests.Ayudantes;

namespace Tests.Infraestructura;

public sealed class ProtectorContrasenasPruebas
{
    [Fact]
    public void CrearHash_UsaSalAleatoriaYPermiteVerificarLaContrasena()
    {
        string primerHash = DatosAutenticacionPruebas.Protector.CrearHash(DatosAutenticacionPruebas.Contrasena);
        string segundoHash = DatosAutenticacionPruebas.Protector.CrearHash(DatosAutenticacionPruebas.Contrasena);
        Assert.NotEqual(primerHash, segundoHash);
        Assert.NotEqual(DatosAutenticacionPruebas.Contrasena, primerHash);
        Assert.True(DatosAutenticacionPruebas.Protector.Verificar(primerHash, DatosAutenticacionPruebas.Contrasena));
        Assert.False(DatosAutenticacionPruebas.Protector.Verificar(primerHash, "incorrecta"));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("no-es-base64")]
    [InlineData("AAAA")]
    public void Verificar_RechazaHashAusenteOInvalido(string? hash)
    {
        Assert.False(DatosAutenticacionPruebas.Protector.Verificar(hash, DatosAutenticacionPruebas.Contrasena));
    }

    [Fact]
    public void Verificar_AdmiteHashesValidosDeIdentityQueRecomiendanActualizacion()
    {
        PasswordHasher<object> protectorAnterior = new(Options.Create(new PasswordHasherOptions { IterationCount = 100_000 }));
        string hashAnterior = protectorAnterior.HashPassword(new object(), DatosAutenticacionPruebas.Contrasena);
        Assert.True(DatosAutenticacionPruebas.Protector.Verificar(hashAnterior, DatosAutenticacionPruebas.Contrasena));
    }
}
