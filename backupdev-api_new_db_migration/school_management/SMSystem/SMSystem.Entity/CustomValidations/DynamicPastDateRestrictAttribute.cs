using System;
using System.ComponentModel.DataAnnotations;

namespace SMSystem.Entity.CustomValidations;

public class DynamicPastDateRestrictAttribute : ValidationAttribute
{

     private readonly int _yearRange;  // Allowed past years
    private readonly int _monthRange; // Allowed past months
    private readonly int _dayRange;   // Allowed past days

    public DynamicPastDateRestrictAttribute(int yearRange = 0, int monthRange = 0, int dayRange = 0)
    {
        _yearRange = yearRange;
        _monthRange = monthRange;
        _dayRange = dayRange;
    }

    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (value is not DateOnly date)
        {
            return new ValidationResult("Invalid date format.");
        }

        // Get the current date
        DateOnly today = DateOnly.FromDateTime(DateTime.UtcNow);

        // Calculate the minimum allowed date
        DateOnly minAllowedDate = today.AddYears(-_yearRange)
                                       .AddMonths(-_monthRange)
                                       .AddDays(-_dayRange);

        // Validate the input date
        if (date < minAllowedDate)
        {
            return new ValidationResult($"The selected date must be within the last " +
                                        $"{(_yearRange > 0 ? $"{_yearRange} year{(_yearRange > 1 ? "s" : "")}" : "")}" +
                                        $"{(_monthRange > 0 ? $"{(_yearRange > 0 ? ", " : "")}{_monthRange} month{(_monthRange > 1 ? "s" : "")}" : "")}" +
                                        $"{(_dayRange > 0 ? $"{(_yearRange > 0 || _monthRange > 0 ? ", " : "")}{_dayRange} day{(_dayRange > 1 ? "s" : "")}" : "")}.");
        }

        return ValidationResult.Success;
    }
}
