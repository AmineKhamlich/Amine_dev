using System.ComponentModel.DataAnnotations;

namespace BibliotecaAPI.Validaciones
{
    public class PrimeraLetraMayusculaAttribute: ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            // aqui se verifica si el valor es null o vacío
            if (value == null || string.IsNullOrEmpty(value.ToString()))
            {
                return ValidationResult.Success;
            }

            //aqui se verifica si el valor es un string
            // Verificar si el primer caracter es mayúscula
            var primerCaracter = value.ToString()![0].ToString();
            if (primerCaracter != primerCaracter.ToUpper()) //(char.IsUpper(primerCaracter))
            {
                return new ValidationResult("La primera letra debe ser mayúscula.");
            }
            return ValidationResult.Success;
        }
    }
}
