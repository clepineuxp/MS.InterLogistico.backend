namespace Tests.Ayudantes;

public sealed class SqlServerFactAttribute : FactAttribute
{
    public SqlServerFactAttribute()
    {
        if (string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("PRUEBAS_SQLSERVER")))
        {
            Skip = "Defina PRUEBAS_SQLSERVER con una conexion para ejecutar la integracion en SQL Server.";
        }
    }
}
