namespace MS.InterLogistico.backend.Aplicacion.Excepciones;

public sealed class ConsultaReporteInvalidaExcepcion() : Exception("La pagina debe ser positiva y el tamano de pagina debe estar entre 1 y 100, sin exceder el rango de consulta.");
