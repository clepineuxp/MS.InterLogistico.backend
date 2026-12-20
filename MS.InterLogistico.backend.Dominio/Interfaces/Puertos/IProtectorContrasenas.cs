namespace MS.InterLogistico.backend.Dominio.Interfaces.Puertos;

public interface IProtectorContrasenas
{
    string CrearHash(string contrasena);
    bool Verificar(string? hashContrasena, string contrasena);
}
