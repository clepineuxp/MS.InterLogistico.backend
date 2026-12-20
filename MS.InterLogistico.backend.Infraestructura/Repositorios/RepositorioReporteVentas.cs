using Microsoft.EntityFrameworkCore;
using MS.InterLogistico.backend.Dominio.Dtos;
using MS.InterLogistico.backend.Dominio.Entidades;
using MS.InterLogistico.backend.Dominio.Interfaces.Repositorios;
using MS.InterLogistico.backend.Infraestructura.Persistencia;

namespace MS.InterLogistico.backend.Infraestructura.Repositorios;

public sealed class RepositorioReporteVentas(ContextoBaseDatos contexto) : IRepositorioReporteVentas
{
    public async Task<ReporteVentasDto> ConsultarAsync(int pagina, int tamanoPagina, CancellationToken cancelacion)
    {
        int total = await contexto.Envios.CountAsync(cancelacion);
        VentaReporteDto[] ventas = await contexto.Envios.AsNoTracking()
            .OrderByDescending((Envio envio) => envio.NumeroGuia)
            .Skip((pagina - 1) * tamanoPagina).Take(tamanoPagina)
            .Select((Envio envio) => new VentaReporteDto(envio.NumeroGuia,
                contexto.Ciudades.Where((Ciudad ciudad) => ciudad.Codigo == envio.Remitente.CodigoCiudad)
                    .Select((Ciudad ciudad) => ciudad.Nombre).FirstOrDefault() ?? envio.Remitente.CodigoCiudad,
                envio.Remitente.Direccion,
                contexto.Ciudades.Where((Ciudad ciudad) => ciudad.Codigo == envio.Destinatario.CodigoCiudad)
                    .Select((Ciudad ciudad) => ciudad.Nombre).FirstOrDefault() ?? envio.Destinatario.CodigoCiudad,
                envio.Destinatario.Direccion, envio.Peso, envio.ValorDeclarado, envio.Liquidacion != null))
            .ToArrayAsync(cancelacion);
        return new ReporteVentasDto(ventas, total, pagina, tamanoPagina);
    }
}
