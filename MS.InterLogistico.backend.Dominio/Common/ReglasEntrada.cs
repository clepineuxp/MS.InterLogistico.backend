namespace MS.InterLogistico.backend.Dominio.Common;

public static class ReglasEntrada
{
    public const string Nombre = @"^\p{L}[\p{L}\p{M}]*(?: \p{L}[\p{L}\p{M}]*)*$";
    public const string Documento = "^[a-zA-Z0-9]+$";
    public const string Numeros = "^[0-9]+$";
    public const string Direccion = @"^[\p{L}\p{M}0-9 #.,/º°-]+$";
}
