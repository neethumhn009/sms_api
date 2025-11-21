using Microsoft.AspNetCore.Http;
using SMSystem.Entity.CustomValidations;
using SMSystem.Entity.Models.Shared;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace SMSystem.Entity.ModelDTO.StudentDTO
{
    public class UpdateStudentDto
    {
        [Required(ErrorMessage = "First Name is Required")]
        [StringLength(50, ErrorMessage = "First Name cannot be long characters.")]
        [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "First Name must contain only letters")]
        [DefaultValue("Anatt")]
        public required string FirstName { get; set; }

        //[RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "Middle Name must contain only letters")]
        //[StringLength(50, ErrorMessage = "Middle Name cannot be long characters.")]
        //[DefaultValue("Maria")]
        public string? MiddleName { get; set; } = string.Empty;

        //[Required(ErrorMessage = "Last Name is Required")]
        //[RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "Last Name must contain only letters")]
        //[StringLength(50, ErrorMessage = "Last Name cannot be long characters.")]
        //[DefaultValue("Joseph")]
        public string? LastName { get; set; }

        //[Required(ErrorMessage = "Admission Date is required.")]
        //[NoFutureDate(ErrorMessage = "Admission Date cannot be in the future.")]
        //[DataType(DataType.Date, ErrorMessage = "Invalid date format.")]
        public DateTime? AdmissionDate { get; set; }

        //[Required(ErrorMessage = "Gender is required.")]
        //[EnumDataType(typeof(Gender), ErrorMessage = "Enter valid Gender")]
        public Gender? Gender { get; set; }

        //[Required(ErrorMessage = "Date of Birth is required.")]
        //[NoFutureDate(ErrorMessage = "Date Of Birth cannot be in the future.")]
        //[DataType(DataType.Date, ErrorMessage = "Invalid date format.")]
        //[MinimumAge(2)]
        public DateOnly? dob { get; set; }
      
        //[Required(ErrorMessage = "Nationality is required.")]
        public int? NationalityId { get; set; }
        public int? stateId { get; set; }
        public int? districtId { get; set; }
      public string? city { get; set; }
        public string? address { get; set; }
        public string?landmark { get; set; }
        public int? pincode { get; set; }
        public int? MothertongueId { get; set; }
        //[updateResidentStatusValidationAttribute]
        public int? residentstatusId { get; set; }
        public string? category { get; set; }



        //[AadhaarCardNumber(ErrorMessage = "Please enter a valid Aadhaar card number.")]
        //[DefaultValue("")]
        public long? AadhaarCardNumber { get; set; }

        
        public int? ReligionId { get; set; }
        public string? CasteName { get; set; }

        


        public string? BloodType { get; set; }
        public IFormFile? ProfileImageFile { get; set; }
        public string? profileimagepath { get; set; }
        public IFormFile? BirthCertificate { get; set; }
        public string? birthcertificatepath { get; set; }
        public IFormFile? OCIcard { get; set; }
        public string? ocicardpath { get; set; }
        public IFormFile? passportcopy { get; set; }
        public string? passportcopypath { get; set; }





    }
}
