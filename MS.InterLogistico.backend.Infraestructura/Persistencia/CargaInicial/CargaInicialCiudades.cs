using Microsoft.EntityFrameworkCore;
using MS.InterLogistico.backend.Dominio.Entidades;

namespace MS.InterLogistico.backend.Infraestructura.Persistencia.CargaInicial;

public sealed class CargaInicialCiudades
{
    public void Ejecutar(ContextoBaseDatos contexto)
    {
        HashSet<string> existentes = contexto.Ciudades.Select((Ciudad ciudad) => ciudad.Codigo).ToHashSet();
        contexto.Ciudades.AddRange(CrearCiudades().Where((Ciudad ciudad) => !existentes.Contains(ciudad.Codigo)));
        contexto.SaveChanges();
    }

    public async Task EjecutarAsync(ContextoBaseDatos contexto, CancellationToken cancelacion)
    {
        HashSet<string> existentes = (await contexto.Ciudades.Select((Ciudad ciudad) => ciudad.Codigo).ToArrayAsync(cancelacion)).ToHashSet();
        contexto.Ciudades.AddRange(CrearCiudades().Where((Ciudad ciudad) => !existentes.Contains(ciudad.Codigo)));
        await contexto.SaveChangesAsync(cancelacion);
    }

    // Codigos DIVIPOLA del DANE. Bogota tambien es la capital de Cundinamarca.
    private static Ciudad[] CrearCiudades() =>
    [
        Crear("91001", "Leticia", "Amazonas"),
        Crear("05001", "Medellín", "Antioquia"),
        Crear("81001", "Arauca", "Arauca"),
        Crear("08001", "Barranquilla", "Atlántico"),
        Crear("11001", "Bogotá D.C.", "Bogotá D.C."),
        Crear("13001", "Cartagena de Indias", "Bolívar"),
        Crear("15001", "Tunja", "Boyacá"),
        Crear("17001", "Manizales", "Caldas"),
        Crear("18001", "Florencia", "Caquetá"),
        Crear("85001", "Yopal", "Casanare"),
        Crear("19001", "Popayán", "Cauca"),
        Crear("20001", "Valledupar", "Cesar"),
        Crear("27001", "Quibdó", "Chocó"),
        Crear("23001", "Montería", "Córdoba"),
        Crear("94001", "Inírida", "Guainía"),
        Crear("95001", "San José del Guaviare", "Guaviare"),
        Crear("41001", "Neiva", "Huila"),
        Crear("44001", "Riohacha", "La Guajira"),
        Crear("47001", "Santa Marta", "Magdalena"),
        Crear("50001", "Villavicencio", "Meta"),
        Crear("52001", "Pasto", "Nariño"),
        Crear("54001", "Cúcuta", "Norte de Santander"),
        Crear("86001", "Mocoa", "Putumayo"),
        Crear("63001", "Armenia", "Quindío"),
        Crear("66001", "Pereira", "Risaralda"),
        Crear("88001", "San Andrés", "San Andrés y Providencia"),
        Crear("68001", "Bucaramanga", "Santander"),
        Crear("70001", "Sincelejo", "Sucre"),
        Crear("73001", "Ibagué", "Tolima"),
        Crear("76001", "Cali", "Valle del Cauca"),
        Crear("97001", "Mitú", "Vaupés"),
        Crear("99001", "Puerto Carreño", "Vichada")
    ];

    private static Ciudad Crear(string codigo, string nombre, string departamento) =>
        new() { Codigo = codigo, Nombre = nombre, Departamento = departamento };
}
