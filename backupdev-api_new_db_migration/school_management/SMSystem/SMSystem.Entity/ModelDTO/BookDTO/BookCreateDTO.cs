using SMSystem.Entity.CustomValidations;
using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace SMSystem.Entity.ModelDTO.BookDTO
{
    public class BookCreateDTO
    {
        [Required]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Title must be between 1 and 100 characters.")]
        public string? Title { get; set; }

        [Required]
        [StringLength(100, MinimumLength = 1, ErrorMessage = "Author name must be between 1 and 100 characters.")]
        public string? Author { get; set; }

        [Required]
        [IsbnNumberOnly(ErrorMessage = "ISBN must contain only digits and must not exceed 13 digits.")]
        public string? ISBN { get; set; }

        [Required]
        [Range(1, 99999, ErrorMessage = "Book price must be between 0 and 99,999.")]
        public decimal BookPrice { get; set; }

        [StringLength(50, ErrorMessage = "Genre cannot exceed 50 characters.")]
        public string? Genre { get; set; }

        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Total count must be greater than 0.")]
        public int TotalCount { get; set; }

        public int AvailableCount { get; set; }

        [Required]
        [ValidYear(1900)]
        public int Year { get; set; }

        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "School ID must be valid.")]
        public int SchoolId { get; set; }
        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Academic Year ID must be valid.")]
        public int AcademicYearId { get; set; }

    }


}
public class ValidYearAttribute : ValidationAttribute
{
    private readonly int _minYear;
    private readonly int _maxYear;

    public ValidYearAttribute(int minYear)
    {
        _minYear = minYear;
        _maxYear = DateTime.Now.Year; // Maximum year is the current year
    }

    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (value is int year)
        {
            if (year < _minYear || year > _maxYear)
            {
                return new ValidationResult($"Year must be between {_minYear} and {_maxYear}.");
            }
        }

        return ValidationResult.Success;
    }
}

public class IsbnNumberOnlyAttribute : ValidationAttribute
{
    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (value == null)
            return new ValidationResult("ISBN is required.");

        var isbn = value.ToString()?.Trim();

        if (string.IsNullOrEmpty(isbn))
            return new ValidationResult("ISBN is required.");
        if (!Regex.IsMatch(isbn, @"^\d{13}$"))
            return new ValidationResult("ISBN must contain exactly 13 digits.");

        return ValidationResult.Success;
    }
}