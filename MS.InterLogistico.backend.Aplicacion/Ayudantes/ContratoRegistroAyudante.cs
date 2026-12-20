using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace MS.InterLogistico.backend.Aplicacion.Ayudantes;

public static class ContratoRegistroAyudante
{
    public static bool EsValido(object contrato)
    {
        // MVC valida los atributos de los parametros del record, no de sus propiedades.
        Type tipo = contrato.GetType();
        ConstructorInfo constructor = tipo.GetConstructors().Single();
        foreach (ParameterInfo parametro in constructor.GetParameters())
        {
            object? valor = tipo.GetProperty(parametro.Name!)!.GetValue(contrato);
            if (!Validator.TryValidateValue(valor, new ValidationContext(contrato), null,
                parametro.GetCustomAttributes<ValidationAttribute>()))
            {
                return false;
            }
        }
        return true;
    }
}
