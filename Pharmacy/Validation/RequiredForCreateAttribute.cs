
using System;
using System.ComponentModel.DataAnnotations;

namespace Pharmacy.Validation
{
    [AttributeUsage(AttributeTargets.Property)]
    public class RequiredForCreateAttribute : ValidationAttribute
    {
        protected override ValidationResult? IsValid(
            object? value,
            ValidationContext validationContext)
        {
            var modeProperty = validationContext.ObjectType
                .GetProperty("FormMode");

            var mode = modeProperty?.GetValue(validationContext.ObjectInstance)
                ?.ToString();

            if (mode == "Edit")
                return ValidationResult.Success;

            if (value == null || string.IsNullOrWhiteSpace(value.ToString()))
                return new ValidationResult(ErrorMessage);

            return ValidationResult.Success;
        }
    }
}

