namespace MS.InterLogistico.backend.Infraestructura.Persistencia.CargaInicial;

public sealed class OpcionesCargaInicial
{
    public bool Habilitada { get; set; }
    public string NombreUsuario { get; set; } = "operador.prueba";
    public string Contrasena { get; set; } = string.Empty;
}
