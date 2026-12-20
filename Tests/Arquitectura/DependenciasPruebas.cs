using System.Reflection;
using MS.InterLogistico.backend.Aplicacion;
using MS.InterLogistico.backend.Dominio;
using MS.InterLogistico.backend.Infraestructura;

namespace Tests.Arquitectura;

public sealed class DependenciasPruebas
{
    [Theory]
    [InlineData("MS.InterLogistico.backend.Dominio", "MS.InterLogistico.backend.Aplicacion")]
    [InlineData("MS.InterLogistico.backend.Dominio", "MS.InterLogistico.backend.Infraestructura")]
    [InlineData("MS.InterLogistico.backend.Dominio", "MS.InterLogistico.backend.Presentacion")]
    [InlineData("MS.InterLogistico.backend.Aplicacion", "MS.InterLogistico.backend.Infraestructura")]
    [InlineData("MS.InterLogistico.backend.Aplicacion", "MS.InterLogistico.backend.Presentacion")]
    [InlineData("MS.InterLogistico.backend.Infraestructura", "MS.InterLogistico.backend.Aplicacion")]
    [InlineData("MS.InterLogistico.backend.Infraestructura", "MS.InterLogistico.backend.Presentacion")]
    public void CapasInternas_NoReferencianCapasExternas(string capa, string prohibida)
    {
        Dictionary<string, Assembly> ensamblados = new()
        {
            ["MS.InterLogistico.backend.Dominio"] = typeof(DominioModulo).Assembly,
            ["MS.InterLogistico.backend.Aplicacion"] = typeof(AplicacionModulo).Assembly,
            ["MS.InterLogistico.backend.Infraestructura"] = typeof(InfraestructuraModulo).Assembly
        };

        Assert.DoesNotContain(ensamblados[capa].GetReferencedAssemblies(),
            (AssemblyName referencia) => referencia.Name == prohibida);
    }
}
