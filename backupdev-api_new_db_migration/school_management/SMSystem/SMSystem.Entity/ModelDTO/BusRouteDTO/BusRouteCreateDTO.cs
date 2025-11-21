using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.BusRouteDTO
{
    public class BusRouteCreateDTO
    {


        [Required(ErrorMessage = "Route number is required.")]
        [StringLength(10, ErrorMessage = "Route number cannot exceed 10 characters.")]
        [RouteNoCannotBeAllZeros(ErrorMessage = "Route number cannot be all zeros or blank spaces.")]
        [RouteNoCannotBeSpecialCharacters(ErrorMessage = "Route number must be alphanumeric and cannot contain special characters.")]
        [RouteNoMustContainAtLeastOneDigit(ErrorMessage = "Route number must contain at least one digit if it is longer than one character.")]
        [RouteNoCannotBeSingleCharacter(ErrorMessage = "Route number must not be a single character without a number.")]
        public string? RouteNo { get; set; }


        [Required(ErrorMessage = "Route Name is required.")]
        [StringLength(100, ErrorMessage = "Route Name cannot exceed 100 characters.")]
        [RegularExpression(@"^(?:[a-zA-Z]+[-\s]?)+(?:Route(?:\s\d{1,2})?)?$", ErrorMessage = "Route name must contain letters and may include numbers, but cannot be only numbers.")]
        [RouteNameCannotContainSpaces(ErrorMessage = "Route name cannot contain leading, trailing, or interspersed spaces.")]
        [RouteNameCannotBeSingleCharacter(ErrorMessage = "Route name must be at least 2 characters long.")]
        [DefaultValue("Main Street Route")]
        public string? RouteName { get; set; }

        [Required(ErrorMessage = "Driver ID is required.")]
        public string DriverId { get; set; }
        [Required(ErrorMessage = "Caretaker ID is required.")]
        public string CaretakerId { get; set; }
        public int TotalAssignedStudents { get; set; }
        public int RemainingCapacity { get; set; }

        [Required(ErrorMessage = "Bus ID is required.")]
        public int VehicleId { get; set; }

        // [Required(ErrorMessage = "Route timings are required.")]
        [RegularExpression(@"^([0]?[1-9]|1[0-2]):[0-5][0-9]\s?(AM|PM)(\s*-\s*([0]?[1-9]|1[0-2]):[0-5][0-9]\s?(AM|PM))*(,(?! )[0]?[1-9]|1[0-2]):[0-5][0-9]\s?(AM|PM)(\s*-\s*([0]?[1-9]|1[0-2]):[0-5][0-9]\s?(AM|PM))*$",
            ErrorMessage = "Route timings must be comma-separated valid times in 'hh:mm tt' format.")]

        //ErrorMessage = "Route timings must be comma-separated valid times in 'hh:mm tt' format.")]
        [NoDuplicateTimings(ErrorMessage = "Route timings must not contain duplicates.")]
        [DefaultValue("07:00 AM - 08:00 AM,04:00 PM - 05:00 PM")]
        public string? RouteTimings { get; set; }


        public int SchoolId { get; set; }
    }

        public class NoDuplicateTimingsAttribute : ValidationAttribute
        {
            protected override ValidationResult IsValid(object? value, ValidationContext validationContext)
            {
                if (value == null || string.IsNullOrWhiteSpace(value.ToString()))
                {
                    return ValidationResult.Success; // Consider null or empty as valid
                }

                var timings = value.ToString()!
                    .Split(',')
                    .Select(t => t.Trim())
                    .ToList();

                var encounteredTimings = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

                foreach (var timing in timings)
                {
                    // Check for exact duplicates
                    if (!encounteredTimings.Add(timing))
                    {
                        return new ValidationResult(ErrorMessage ?? "Route timings must not contain exact duplicates.");
                    }

                    // Additional parsing and validation for individual times
                    var individualTimings = timing.Split('-')
                        .Select(t => t.Trim())
                        .ToList();

                    // Check for duplicates in individual timings
                    var parsedTimings = new HashSet<DateTime>();
                    foreach (var individualTiming in individualTimings)
                    {
                        // Attempt parsing time to handle duplicates by time
                        if (DateTime.TryParse(individualTiming, out DateTime parsedTime))
                        {
                            if (!parsedTimings.Add(parsedTime))
                            {
                                return new ValidationResult(ErrorMessage ?? "Route timings must not contain duplicate times.");
                            }
                        }
                    }
                }

                return ValidationResult.Success;
            }
        }


       //ROUTE NAME VALIDATION
        public class RouteNameCannotContainSpacesAttribute : ValidationAttribute
        {
            protected override ValidationResult IsValid(object? value, ValidationContext validationContext)
            {
                if (value is string routeName)
                {
                    // Check for leading, trailing, and interspersed spaces
                    // Split by space and check if any parts are empty
                    if (routeName.Split(' ').Any(part => string.IsNullOrWhiteSpace(part)))
                    {
                        return new ValidationResult(ErrorMessage ?? "Route name cannot contain leading, trailing, or interspersed spaces.");
                    }
                }

                return ValidationResult.Success;
            }
        }
        public class RouteNameCannotBeSingleCharacterAttribute : ValidationAttribute
        {
            protected override ValidationResult IsValid(object? value, ValidationContext validationContext)
            {
                if (value is string routeName && routeName.Length < 2)
                {
                    return new ValidationResult(ErrorMessage ?? "Route name must be at least 2 characters long.");
                }

                return ValidationResult.Success;
            }
        }


    }
//ROUTENUMBER VALIDATION
public class RouteNoCannotBeAllZerosAttribute : ValidationAttribute
{
    protected override ValidationResult IsValid(object? value, ValidationContext validationContext)
    {
        if (value is string routeNumber)
        {
            routeNumber = routeNumber.Trim(); // Remove leading and trailing spaces
            // Check for blank input or all zeros or invalid format
            if (string.IsNullOrWhiteSpace(routeNumber) || IsAllZeros(routeNumber))
            {
                return new ValidationResult(ErrorMessage ?? "Route number cannot be all zeros or blank spaces.");
            }

            // Check for spaces within the route number, which is also invalid
            if (routeNumber.Contains(" "))
            {
                return new ValidationResult(ErrorMessage ?? "Route number cannot contain spaces.");
            }
        }

        return ValidationResult.Success;
    }

    private bool IsAllZeros(string routeNumber)
    {
        return routeNumber.All(c => c == '0');
    }
}

// ValidationAttribute for RouteNoCannotBeSpecialCharacters
public class RouteNoCannotBeSpecialCharactersAttribute : ValidationAttribute
{
    protected override ValidationResult IsValid(object? value, ValidationContext validationContext)
    {
        if (value is string routeNumber)
        {
            routeNumber = routeNumber.Trim();

            // Allow single digits directly
            if (routeNumber.Length == 1 && char.IsDigit(routeNumber[0]))
            {
                return ValidationResult.Success;
            }

            // Validate further for general cases
            if (string.IsNullOrWhiteSpace(routeNumber) || routeNumber.Contains(" "))
            {
                return new ValidationResult(ErrorMessage ?? "Route number cannot be empty, all zeros, or contain spaces.");
            }

            if (!routeNumber.All(char.IsLetterOrDigit))
            {
                return new ValidationResult(ErrorMessage ?? "Route number must be alphanumeric and cannot contain special characters.");
            }

            // If the length is more than 1, ensure at least one digit is included
            if (routeNumber.Length > 1 && !routeNumber.Any(char.IsDigit))
            {
                return new ValidationResult(ErrorMessage ?? "Route number must contain at least one digit if it is longer than one character.");
            }
        }

        return ValidationResult.Success;
    }
}

// Add a new attribute to ensure at least one digit is present if it's a multi-character string
public class RouteNoMustContainAtLeastOneDigitAttribute : ValidationAttribute
{
    protected override ValidationResult IsValid(object? value, ValidationContext validationContext)
    {
        if (value is string routeNumber)
        {
            routeNumber = routeNumber.Trim(); // Remove leading and trailing spaces

            // Return success on empty string to let other attributes handle it.
            if (string.IsNullOrWhiteSpace(routeNumber)) return ValidationResult.Success;

            // Allow single digits:
            if (routeNumber.Length == 1 && char.IsDigit(routeNumber[0])) return ValidationResult.Success;

            // Validate if it's longer than one character, check for at least one digit.
            if (routeNumber.Length > 1 && !routeNumber.Any(char.IsDigit))
            {
                return new ValidationResult(ErrorMessage ?? "Route number must contain at least one digit if it is longer than one character.");
            }
        }

        return ValidationResult.Success;
    }
}

public class RouteNoCannotBeSingleCharacterAttribute : ValidationAttribute
{
    protected override ValidationResult IsValid(object? value, ValidationContext validationContext)
    {
        // Check if value is a string.
        if (value is string routeNumber)
        {
            routeNumber = routeNumber.Trim(); // Remove leading and trailing spaces

            // Allow single digit (0-9) as valid.
            if (routeNumber.Length == 1 && char.IsLetter(routeNumber[0]) && !char.IsDigit(routeNumber[0]))
            {
                return new ValidationResult(ErrorMessage ?? "Route number must not be a single character without a number.");
            }

            // Further check trimmed string to ensure it doesn't consist of a single special character.
            if (routeNumber.Length == 1 && !char.IsDigit(routeNumber[0]))
            {
                return new ValidationResult(ErrorMessage ?? "Route number cannot be a single character without a digit.");
            }
        }

        return ValidationResult.Success;
    }
}

















