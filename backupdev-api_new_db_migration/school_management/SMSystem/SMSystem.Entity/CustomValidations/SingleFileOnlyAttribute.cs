using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace SMSystem.Entity.CustomValidations
{
    /// <summary>
    /// Custom validation attribute to ensure only a single file is uploaded for profile images.
    /// Validates that the IFormFile property contains only one file if provided.
    /// </summary>
    [AttributeUsage(AttributeTargets.Property | AttributeTargets.Field, AllowMultiple = false)]
    public class SingleFileOnlyAttribute : ValidationAttribute
    {
        public SingleFileOnlyAttribute()
        {
            ErrorMessage = "Only one profile image file is allowed. Please select a single image file.";
        }

        public override bool IsValid(object? value)
        {
            // If no file is provided, validation passes (null is valid)
            if (value == null)
                return true;

            // If it's an IFormFile, it's already a single file, so validation passes
            if (value is IFormFile formFile)
            {
                // Additional validation: ensure file is not empty if provided
                return formFile.Length > 0;
            }

            // If it's any other type, validation fails
            return false;
        }

        public override string FormatErrorMessage(string name)
        {
            return ErrorMessage ?? $"The {name} field must contain only a single file.";
        }
    }
}