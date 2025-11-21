using System;
using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace SMSystem.Entity.CustomValidations;

public class LandMarkValidationAttribute : ValidationAttribute
{
    protected override ValidationResult IsValid(object value, ValidationContext validationContext)
    {
        var landmark = value as string;

        if (string.IsNullOrWhiteSpace(landmark))
        {
            return new ValidationResult("Landmark is required.");
        }

        // Trim leading and trailing spaces
        landmark = landmark.Trim();

        // Rule 1: Must not contain only numbers
        if (Regex.IsMatch(landmark, @"^\d+$"))
        {
            return new ValidationResult("Landmark cannot contain only numbers.");
        }

        // Rule 2: Must not start with a leading space (already trimmed)
        // Rule 3: Must not be a long sequence of numbers
        if (Regex.IsMatch(landmark, @"^\d{10,}$"))
        {
            return new ValidationResult("Landmark cannot contain a long sequence of numbers.");
        }

        // Rule 4: Must not contain repeated characters
        if (Regex.IsMatch(landmark, @"(.)\1{4,}"))
        {
            return new ValidationResult("Landmark cannot contain repeated characters.");
        }

        // Rule 5: Must not contain unnecessary symbols
        if (Regex.IsMatch(landmark, @"[^a-zA-Z0-9\s.,'-]"))
        {
            return new ValidationResult("Landmark contains invalid characters.");
        }

        // If all rules are satisfied
        return ValidationResult.Success;
    }
}
