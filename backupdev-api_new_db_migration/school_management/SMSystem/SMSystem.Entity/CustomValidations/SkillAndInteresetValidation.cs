using System.ComponentModel.DataAnnotations;

namespace SMSystem.Entity.CustomValidations
{
    public class SkillAndInteresetValidation : ValidationAttribute
    {
        protected override ValidationResult IsValid(object? value, ValidationContext validationContext)
        {
            if (value is List<string> list)
            {
                foreach (var item in list)
                {
                    // Regular Expression for validation of individual string.
                    var regex = new System.Text.RegularExpressions.Regex(@"^[a-zA-Z\s.'\-_\/(),]+$");

                    if ( item != null && item.Length < 3)
                    {
                        return new ValidationResult(ErrorMessage ?? $"{validationContext.DisplayName} have Insufficient Input.");
                    }
                    if (item != null && !regex.IsMatch(item))
                    {
                        return new ValidationResult(ErrorMessage ?? $"{validationContext.DisplayName} can be only contains letters.");
                    }
                    if (item is string name)
                    {
                        if (name.Split(' ').Any(part => string.IsNullOrWhiteSpace(part)))
                        {
                            return new ValidationResult(ErrorMessage ?? $"{validationContext.DisplayName} cannot contain leading, trailing, or interspersed spaces.");
                        }
                    }
                }
            }
            return ValidationResult.Success;
        }
    }
}
