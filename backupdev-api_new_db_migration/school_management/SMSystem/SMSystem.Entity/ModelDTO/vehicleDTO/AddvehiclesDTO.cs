using Microsoft.AspNetCore.Http;
using SMSystem.Entity.CustomValidations;
using SMSystem.Entity.Models.Shared;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace SMSystem.Entity.ModelDTO.vehicleDTO
{

    public class AddvehiclesDTO
    {
        [Required]
        public int schoolId { get; set; }

        [Required]
        [StringLength(10, MinimumLength = 1, ErrorMessage = "Vehicle number must be between 1 and 10 characters.")]
        [RegularExpression(@"^(?:[A-Za-z][0-9]{1,2}|[1-9][0-9]{0,9})$", ErrorMessage = "Vehicle number must be either a number (1-10) or a letter (uppercase or lowercase) followed by 1-2 digits (e.g., A1, a1).")]
        [DefaultValue("A1")]
        public string vehicleCode { get; set; }


        [Required(ErrorMessage = "Vehicle registration number is required.")]
        [RegularExpression(@"^[A-Z][A-Z0-9]{5,9}$", ErrorMessage = "Invalid vehicle registration number format.")]

        public string vehicleRegistrationNumber { get; set; }

        [Required(ErrorMessage = "Vehicletype is required.")]
        [EnumDataType(typeof(VehicleType), ErrorMessage = "Enter valid Vehicletype")]
        public VehicleType type { get; set; }

        [Required(ErrorMessage = "VehicleModel is required.")]
        [StringLength(100, ErrorMessage = "Vehicle model cannot exceed 50 characters.")]
        [RegularExpression(@"^[a-zA-Z0-9\s]+$", ErrorMessage = "Vehicle model can only contain alphabets, numbers, and spaces.")]
        public string? VehicleModel { get; set; }
        [Required]
        [StringLength(100, ErrorMessage = "Vehicle make cannot exceed 50 characters.")]
        [RegularExpression(@"^[a-zA-Z0-9\s]+$", ErrorMessage = "Vehicle make can only contain alphabets, numbers, and spaces.")]
        public string VehicleMake { get; set; }

        [Required]
        [Range(1, 400, ErrorMessage = "Seat capacity must be between 1 and 400.")]
        public int seatcapacity { get; set; }

        public string? DriverId { get; set; } // Optional
        public string? CaretakerId { get; set; }

        [Required(ErrorMessage = "Status is required.")]
        [StringLength(20, ErrorMessage = "Status cannot exceed 20 characters.")]
        [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "Status can only contain letters and spaces.")]
        [CustomStatusValidation(ErrorMessage = "Status cannot be a numeric value or zero.")]
        public string Status { get; set; }
      

        [Required]
        public IFormFile vehicleRegistrationDoc { get; set; }

        [Required]
        public IFormFile insuranceDocument { get; set; }

        [Required]
        public IFormFile PUCcertificates { get; set; }
        [Required]
        public IFormFile fitnesscertificate { get; set; }
        public IFormFile? BusImageFile { get; set; }

    }
    // Custom Status Validation Attribute to disallow 0 or numeric values
    public class CustomStatusValidation : ValidationAttribute
    {
        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            if (value is string status)
            {
                // Check if the status is a numeric value (including 0)
                if (int.TryParse(status, out _))
                {
                    return new ValidationResult(ErrorMessage); // Error message if it's numeric
                }
            }
            return ValidationResult.Success;
        }
    }

    public class ManufactureDateValidation : ValidationAttribute
    {
        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            if (value is DateOnly manufactureDate)
            {
                int currentYear = DateOnly.FromDateTime(DateTime.Now).Year;
                if (manufactureDate.Year >= currentYear)
                {
                    return new ValidationResult(ErrorMessage);
                }
            }
            return ValidationResult.Success;
        }
    }

}

