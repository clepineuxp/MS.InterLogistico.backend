using MS.InterLogistico.backend.Dominio.Dtos;
using MS.InterLogistico.backend.Dominio.Entidades;
using MS.InterLogistico.backend.Dominio.Interfaces.Repositorios;

namespace Tests.Ayudantes;

public static class DatosEnviosPruebas
{
    public static SolicitudPersonaEnvioDto Persona(string ciudad = "11001") =>
        new("CC", "1012345678", "María", null, "Muñoz", "", ciudad, "Calle 10 # 20-30", "3001234567");

    public static SolicitudEnvioDto Solicitud() =>
        new(Persona(), Persona("05001"), new SolicitudCotizacionDto(4, 0.4m, 0.3m, 0.2m, 80000));
}

public sealed class RepositorioCiudadesPruebas : IRepositorioCiudades
{
    public List<Ciudad> Ciudades { get; } =
    [
        new() { Codigo = "11001", Nombre = "Bogotá D.C.", Departamento = "Bogotá D.C." },
        new() { Codigo = "05001", Nombre = "Medellín", Departamento = "Antioquia" }
    ];

    public Task<IReadOnlyList<Ciudad>> ListarAsync(CancellationToken cancelacion)
    {
        cancelacion.ThrowIfCancellationRequested();
        return Task.FromResult<IReadOnlyList<Ciudad>>(Ciudades);
    }

    public Task<bool> ExisteAsync(string codigo, CancellationToken cancelacion)
    {
        cancelacion.ThrowIfCancellationRequested();
        return Task.FromResult(Ciudades.Any((Ciudad ciudad) => ciudad.Codigo == codigo));
    }
}

public sealed class RepositorioEnviosPruebas : IRepositorioEnvios
{
    public List<Envio> Envios { get; } = [];

    public Task<Envio?> ObtenerPorNumeroGuiaAsync(long numeroGuia, CancellationToken cancelacion)
    {
        cancelacion.ThrowIfCancellationRequested();
        return Task.FromResult(Envios.SingleOrDefault((Envio envio) => envio.NumeroGuia == numeroGuia));
    }

    public Task AgregarAsync(Envio envio, CancellationToken cancelacion)
    {
        cancelacion.ThrowIfCancellationRequested();
        envio.NumeroGuia = 1000001 + Envios.Count;
        if (envio.Liquidacion is not null)
        {
            envio.Liquidacion.Identificador = envio.Identificador;
            envio.Liquidacion.NumeroGuia = envio.NumeroGuia;
        }
        Envios.Add(envio);
        return Task.CompletedTask;
    }
}

public sealed class RepositorioReporteVentasPruebas(RepositorioEnviosPruebas envios, RepositorioCiudadesPruebas ciudades) : IRepositorioReporteVentas
{
    public Task<ReporteVentasDto> ConsultarAsync(int pagina, int tamanoPagina, CancellationToken cancelacion)
    {
        cancelacion.ThrowIfCancellationRequested();
        VentaReporteDto[] ventas = envios.Envios.OrderByDescending((Envio envio) => envio.NumeroGuia)
            .Skip((pagina - 1) * tamanoPagina).Take(tamanoPagina)
            .Select((Envio envio) => new VentaReporteDto(envio.NumeroGuia,
                ciudades.Ciudades.Single((Ciudad ciudad) => ciudad.Codigo == envio.Remitente.CodigoCiudad).Nombre,
                envio.Remitente.Direccion,
                ciudades.Ciudades.Single((Ciudad ciudad) => ciudad.Codigo == envio.Destinatario.CodigoCiudad).Nombre,
                envio.Destinatario.Direccion, envio.Peso, envio.ValorDeclarado, envio.Liquidacion is not null)).ToArray();
        return Task.FromResult(new ReporteVentasDto(ventas, envios.Envios.Count, pagina, tamanoPagina));
    }
}
