namespace MS.InterLogistico.backend.Dominio.Interfaces.Puertos;

public interface IInicializadorBaseDatos
{
    Task InicializarAsync(CancellationToken cancelacion);
}
