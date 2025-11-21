using Microsoft.AspNetCore.Http;
using SMSystem.Entity.CustomValidations;
using SMSystem.Entity.Models.Shared;
using System.ComponentModel.DataAnnotations;

namespace SMSystem.Entity.ModelDTO.StudentDTO
{
    public class CreateAcademicDetailsDto
    {
        [Required(ErrorMessage ="Academicyear is Required")]
        public int Academicyear { get; set; }
        //[Required(ErrorMessage = "Class Details must present")]
        //[RegularExpression(@"^\d+$", ErrorMessage = "Id must be a valid integer.")]
        public int? ClassId { get; set; }
       
        //[Required(ErrorMessage = "Division Details must present")]
        //[RegularExpression(@"^\d+$", ErrorMessage = "Id must be a valid integer.")]
        public int? DivisionId { get; set; }

        //[StringLength(250,  ErrorMessage = "Previous School Name can't be too long and short")]
        //[RegularExpression(@"^(?=.*[A-Za-z])[A-Za-z0-9\s\p{P}]*$", ErrorMessage = "Previous School Name must include at least one alphabetic character and cannot consist only of numbers, zeros, or special characters")]

        public string? PreviousSchoolName { get; set; }

        //[StringLength(250, MinimumLength = 3, ErrorMessage = "Board Previous School can't be too long and short")]
        //[RegularExpression(@"^(?=.*[A-Za-z])[A-Za-z0-9\s\p{P}]*$", ErrorMessage = "Board Previous School must include at least one alphabetic character and cannot consist only of numbers, zeros, or special characters")]
        //public string? BoardPreviousSchool { get; set; }

        //[StringLength(1000, MinimumLength = 3, ErrorMessage = "Previous School Address can't be too short")]
        //public string? PreviousSchoolAddress { get; set; }

        //[RequiredNonEmptyList]
        //[ValidNamePatternList(@"^(?=.*[A-Za-z])[A-Za-z0-9\s\p{P}]*$", ErrorMessage = "Cocurricular Activities must include at least one alphabetic character and cannot consist only of numbers, zeros, or special characters")]
        public List<string>? Cocurricularactivities { get; set; }
        
        //[EnumDataType(typeof(firstlanguage), ErrorMessage = "Enter valid firstlanguage")]
        public firstlanguage? firstlanguage { get; set; }
        //[RequiredNonEmptyList]
        //[ValidNamePatternList(@"^(?=.*[A-Za-z])[A-Za-z0-9\s\p{P}]*$", ErrorMessage ="Language must include at least one alphabetic character and cannot consist only of numbers, zeros, or special characters")]
        public List<string>? languagesknown { get; set; }

        // [RequiredNonEmptyList]
        //[ValidNamePatternList(@"^(?=.*[A-Za-z])[A-Za-z0-9\s\p{P}]*$", ErrorMessage = "Hobbies must include at least one alphabetic character and cannot consist only of numbers, zeros, or special characters")]
        //public List<string>? Hobbies { get; set; }
        public string? Transfercertificateno { get; set; }
        public IFormFile? TransferCertificate { get; set; }
        public string? certificatepath { get; set; }

        //public IFormFile? PreviousSchoolMarklist { get; set; }
        public string? lastclassattende { get; set; }
        public string? classto { get; set; }
        //[ValidYear(ErrorMessage = "Please enter a valid Year From. Future years are not allowed.")]
        public string? yearfrom { get; set; }
        //[ValidYear(ErrorMessage = "Please enter a valid Year To. Future years are not allowed.")]
        public string? yearto { get; set; }
        public string? Reason { get; set; }
        public string? previousadmissionnumber { get; set; }
        
        //[EnumDataType(typeof(curriculum), ErrorMessage = "Enter valid curriculum")]
        public curriculum? syllabus { get; set; }
        public string? specificsyllabus { get; set; }
        public string? transport { get; set; }

        //[Required(ErrorMessage = "Need to select Bus Facility")]
        public bool IsBusFacilityEnabled { get; set; }
        public string? RequestedPickupPoint { get; set; }
        public bool Hassibilings { get; set; }
        public int? SchoolStreamId { get; set; }

        //[RequiredNonEmptyList(ErrorMessage = "Siblings must be provided if present")]
        public List<SiblingDto>? Siblings { get; set; }





    }
    public class SiblingDto
    {
        public string? Name { get; set; }
        public int? ClassId { get; set; }
        public int? DivisionId { get; set; }
    }

    public class medicaldetailsdto
    {
        public string? longtermmedicalcondition { get; set; }
        public string? Allergies { get; set; }

        public string? specialneeds { get;set; }

        public IFormFile? medicalreports { get; set; }
    }
    public class ValidYearAttribute : ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (string.IsNullOrWhiteSpace(value?.ToString()))
                return ValidationResult.Success; // allow empty

            if (int.TryParse(value.ToString(), out int year))
            {
                int currentYear = DateTime.Now.Year;
                if (year <= currentYear && year >= 1800)
                    return ValidationResult.Success;
            }

            return new ValidationResult(ErrorMessage ?? "Please enter a valid year. Future years are not allowed.");
        }
    }

}

