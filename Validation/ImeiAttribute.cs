using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace DeviceHubLite.Validation
{
    [AttributeUsage(AttributeTargets.Property)]
    public class ImeiAttribute : ValidationAttribute, IClientModelValidator
    {
        public ImeiAttribute() { ErrorMessage = "IMEI must be 15 digits and pass the Luhn check."; }

        public void AddValidation(ClientModelValidationContext context)
        {
            context.Attributes.TryAdd("data-val", "true");
            context.Attributes.TryAdd("data-val-imei", ErrorMessage!);
        }

        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (value is null) return ValidationResult.Success;
            var s = Regex.Replace(value.ToString() ?? string.Empty, "\\D", "");
            if (s.Length != 15) return new ValidationResult(ErrorMessage);
            int sum = 0;
            for (int i = 0; i < s.Length; i++)
            {
                int d = s[i] - '0';
                if (i % 2 == 1) { d *= 2; if (d > 9) d -= 9; }
                sum += d;
            }
            return sum % 10 == 0 ? ValidationResult.Success : new ValidationResult(ErrorMessage);
        }
    }
}
