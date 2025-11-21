using Microsoft.AspNetCore.Http;
using SMSystem.Entity.CustomValidations;
using SMSystem.Entity.Models.Shared;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace SMSystem.Entity.ModelDTO.StudentDTO
{
    public class CreateStudentDTO
    {



        [RegularExpression(@"^\d+$", ErrorMessage = "Id must be a valid integer.")]
        public int? SchoolId { get; set; }

        [Required(ErrorMessage = "First Name is Required")]
        [StringLength(50, ErrorMessage = "First Name cannot be long characters.")]
        [NameValidation]
        [DefaultValue("Anatt")]
        public required string FirstName { get; set; }

        [StringLength(50, ErrorMessage = "Middle Name cannot be long characters.")]
        [NameValidation]
        [DefaultValue("Maria")]
        public string? MiddleName { get; set; } = string.Empty;

        [StringLength(50, ErrorMessage = "Last Name cannot be long characters.")]
        [NameValidation]
        [DefaultValue("Joseph")]
        public string? LastName { get; set; }

        [NoFutureDate(ErrorMessage = "Admission Date cannot be in the future.")]
        [DataType(DataType.Date, ErrorMessage = "Invalid date format.")]
        public DateTime? AdmissionDate { get; set; }

        [EnumDataType(typeof(Gender), ErrorMessage = "Enter valid Gender")]
        public Gender? Gender { get; set; }

        //[NoFutureDate(ErrorMessage = "Date Of Birth cannot be in the future.")]
        //[DataType(DataType.Date, ErrorMessage = "Invalid date format.")]
        //[MinimumAge(2)]
        //[MaximumStudentAge(20)]
        public DateOnly? dob { get; set; }

        public int? NationalityId { get; set; }

        public int? stateId { get; set; }
        public int? districtId { get; set; }
        public string? city { get; set; }
        public int? pincode { get; set; }
        public string? Address { get; set; }
        public string? landmark { get; set; }
        public int? MothertongueId { get; set; }
        //[ResidentStatusValidation]
        public int? residentstatusId { get; set; }
        public string? category { get; set; }


        [AadhaarCardNumber(ErrorMessage = "Please enter a valid Aadhaar card number.")]
        [DefaultValue("")]
        public long? AadhaarCardNumber { get; set; }

        public int? ReligionId { get; set; }
        public string? CasteName { get; set; }

        public string? BloodType { get; set; }

        public IFormFile? BirthCertificate { get; set; }
        public IFormFile? OCIcard { get; set; }
        public IFormFile? passportcopy { get; set; }
        public IFormFile? ProfileImageFile { get; set; }
    }
    public class StudentImportDTO
    {
        // Student
        public string StudentFirstName { get; set; }
        public string? StudentMiddleName { get; set; }
        public string StudentLastName { get; set; }
        public string StudentGender { get; set; }
        //[NoFutureDate(ErrorMessage = "Date Of Birth cannot be in the future.")]
        public DateOnly StudentDOB { get; set; }
        [NoFutureDate(ErrorMessage = "Admission Date cannot be in the future.")]
        public string AdmissionPrefix { get; set; }

        public DateTime? AdmissionDate { get; set; }
        public string? StudentAddress { get; set; }
        public string? StudentDistrict { get; set; }
        public string? StudentState { get; set; }
        public string? StudentCity { get; set; }
        public string? StudentNationality { get; set; }
        public string? category { get; set; }

        public string? ResidentStatus { get; set; }
        public string? mothertongue { get; set; }


        [RegularExpression(@"^\d{4,6}$", ErrorMessage = "Invalid Pin code format. Must be 4, 5, or 6 digits.")]
        public int? StudentPincode { get; set; }
        public int? RollNo { get; set; }
        public string academicyearId { get; set; }
        public string? Landmark { get; set; }
        public  string? classes{ get; set; }
        public string? Division { get; set; }
        public string AadhaarCardNumber { get; set; }
        public string? Religion { get; set; }
        public string? Caste { get; set; }
        public string? Category { get; set; }
        public string? BloodType { get; set; }
        public string? Transportmode { get; set; }
        public bool IsBusFacilityRequired { get; set; }
        public string? RequestedPickupPoint { get; set; }
        public string? ProfileImageName { get; set; }
        public string? BirthCertificate { get; set; }
        public string? OCIcard { get; set; }
        public string? passportcopy { get; set; }
       
        public string? previousschoolname { get; set; }
        public string? specificsyllabus { get; set; }
        public string? syllabus { get; set; }
        //public string? firstlanguage { get; set; }
        public string? yearto { get; set; }
        public string?yearfrom { get; set; }
        public string? lastclassattende { get; set; }
        public string? classto { get; set; }
        public string? reason { get; set; }
        //public string? previousadmissionnumber { get; set; }
        public string? TCno { get; set; }
        public string? transfercertificate { get; set; }

        public bool isparentemployed { get; set; }
        //public bool? loginrequired { get; set; }
        public string? communicationmode { get; set; }
        // Father
        public string? FatherFirstName { get; set; }
        public string? FatherMiddleName { get; set; }
        public string? FatherLastName { get; set; }
       
        [RegularExpression(@"^[^\s@]+@[^\s@]+\.[a-z5A-Z]{2,}$", ErrorMessage = "Please enter a valid Email.Email cannot contain spaces or must contain a domain suffix, e.g., '.com' or '.org'.")]
        public string? FatherEmail { get; set; }
        [RegularExpression(@"^\+?\d{1,4}?[-.\s]?\(?\d{1,4}?\)?[-.\s]?\d{3,4}[-.\s]?\d{3,4}$",
   ErrorMessage = "Father Phone number is not valid.  Expected formats: (123) 456-7890, 123-456-7890 or +91 9876543210.")]
        public string? FatherPhoneNumber { get; set; }
        public string? FatherProfession { get; set; }
        public string? FatherQualification { get; set; }
        public bool FatherLoginRequired { get; set; }
        public string? FatherAadharcard { get; set; }
        public string? FatherAnnualincome { get; set; }

        // Mother
        public string? MotherFirstName { get; set; }
        public string? MotherMiddleName { get; set; }
        public string? MotherLastName { get; set; }
        
        [RegularExpression(@"^[^\s@]+@[^\s@]+\.[a-zA-Z]{2,}$", ErrorMessage = "Please enter a valid Email.Email cannot contain spaces or must contain a domain suffix, e.g., '.com' or '.org'.")]
        public string? MotherEmail { get; set; }
        [RegularExpression(@"^\+?\d{1,4}?[-.\s]?\(?\d{1,4}?\)?[-.\s]?\d{3,4}[-.\s]?\d{3,4}$",
   ErrorMessage = "Mother Phonenumber is not valid.  Expected formats: (123) 456-7890, 123-456-7890 or +91 9876543210.")]
        public string? MotherPhoneNumber { get; set; }
        public string? MotherProfession { get; set; }
        public string? MotherQualification { get; set; }
        public bool MotherLoginRequired { get; set; }
        public string? MotherAadharcard { get; set; }
        public string? MotherAnnualincome { get; set; }


        // Guardian
        public string? GuardianFirstName { get; set; }
        public string? GuardianMiddleName { get; set; }
        public string? GuardianLastName { get; set; }

        [RegularExpression(@"^[^\s@]+@[^\s@]+\.[a-zA-Z]{2,}$", ErrorMessage = "Please enter a valid Email.Email cannot contain spaces or must contain a domain suffix, e.g., '.com' or '.org'.")]
        public string? GuardianEmail { get; set; }
        [RegularExpression(@"^\+?\d{1,4}?[-.\s]?\(?\d{1,4}?\)?[-.\s]?\d{3,4}[-.\s]?\d{3,4}$",
    ErrorMessage = " Guardian Phone number is not valid.  Expected formats: (123) 456-7890, 123-456-7890 or +91 9876543210.")]
        public string? GuardianPhoneNumber { get; set; }
        public string? GuardianProfession { get; set; }
        public string? GuardianQualification { get; set; }
        public bool GuardianLoginRequired { get; set; }
        public string? GuardianAadharcard { get; set; }
        public string? relation { get; set; }
        public string? guardiantype { get; set; }

        // Emergency Contact
        public string? EmergencyContactName { get; set; }
        public string? EmergencyContactRelationship { get; set; }
        public string? EmergencyContactAddress { get; set; }
        [RegularExpression(@"^\+?\d{1,4}?[-.\s]?\(?\d{1,4}?\)?[-.\s]?\d{3,4}[-.\s]?\d{3,4}$",
    ErrorMessage = "EmergencyContactMobile is not valid.  Expected formats: (123) 456-7890, 123-456-7890 or +91 9876543210.")]
        public string? EmergencyContactMobile { get; set; }
        [RegularExpression(@"^[^\s@]+@[^\s@]+\.[a-zA-Z]{2,}$", ErrorMessage = "Please enter a valid Email for EmergencyContactEmail.Email cannot contain spaces or must contain a domain suffix, e.g., '.com' or '.org'.")]
        public string? EmergencyContactEmail { get; set; }
          

            public string? AreaOfInterest { get; set; }  // comma-separated values from Excel
        //public string? languageknown { get; set; }
            public string? Hobbies { get; set; }         // comma-separated values from Excel
        public string? AdmissionNumber { get; set; }
        public string? AlternativeNo { get; set; }
        public string? longtermmedicalcondtion { get; set; }
        public string? Allergies { get; set; }
        public string? specialneeds { get; set; }
        public string? Sibling1Name { get; set; }
        public string? Sibling1Class { get; set; }
        public string? Sibling1Division { get; set; }

        public string? Sibling2Name { get; set; }
        public string? Sibling2Class { get; set; }
        public string? Sibling2Division { get; set; }

        public string? Sibling3Name { get; set; }
        public string? Sibling3Class { get; set; }
        public string? Sibling3Division { get; set; }

    }
    public class SiblingDTO
    {
        public string Name { get; set; }
        public string? Class { get; set; }
        public string? Division { get; set; }
    }
    public class ExportStudentParentDTO
    {  public string academicyear { get; set; }
        public string FullName { get; set; }
        public int? RollNo { get; set; }
        public string ClassName { get; set; }
        public string DivisionName { get; set; }
        public DateOnly? Dob { get; set; }
        public DateOnly AdmissionDate{get;set;}
        public Gender? Gender { get; set; }
        public long? Aadhaar { get; set; }
        public string nationality { get; set; }
        public string residentstatus { get; set; }
        public string caste { get; set; }
        public string mothertongue { get; set; }
        public string category { get; set; }
        public string religion { get; set; }
        public string bloodtype { get; set; }
        // Father (detected via name or assumption)
        public string transportmode { get; set; }
        public bool isbusfacilityrequired { get; set; }
        public string requestedpickuppoint { get; set; }
        public string FatherName { get; set; }
        public string FatherMobile { get; set; }
        public string FatherEmail { get; set; }
        public string FatherQualification { get; set; }
        public string FatherProfession { get; set; }
        public string Adharcard { get; set; }


        // Mother (detected via name or assumption)
        public string MotherName { get; set; }
        public string MotherMobile { get; set; }
        
        public string MotherEmail { get; set; }
        public string MotherQualification { get; set; }
        public string MotherProfession { get; set; }
        public string Adharcardmother { get; set; }

        public string Name { get; set; }
        public string Mobile { get; set; }

        public string Email { get; set; }
        public string Qualification { get; set; }
        public string Profession { get; set; }
        public string Adharcardguardian { get; set; }


        public string Address { get; set; }
        public string State { get; set; }
        public string District { get; set; }
        public string City { get; set; }
        public int? pincode { get; set; }
        public string landmark { get; set; }
        // Emergency Contact
        public string EmergencyContactName { get; set; }
        public string EmergencyContactRelationship { get; set; }
        public string EmergencyContactMobile { get; set; }
        public string EmergencyContactEmail { get; set; }
        public string previousschool { get; set; }
        public string lastclassattende { get; set; }
        public string classto { get; set; }
        public string previousboard { get; set; }
        public string specificsyllabbus { get; set; }
        public string firstlanguage { get; set; }
        public string syllabus { get; set; }
        public string languageknown { get; set; }
        public string AreaOfInterest { get; set; }
        public string sibilingname { get; set; }
        public string classsid { get; set; }
        public string classdivid { get; set; }
        public string yearfrom { get; set; }
        public string yearto { get; set; }
        public string previousadmissionnumber { get; set; }
        public string reasonforleavingschool { get; set; }
        public string relation { get; set; }
        public bool loginrequired { get; set; }
        public string preferredemail { get; set; }
        public string Siblings { get; set; }

    }
    //VALIDATION FOR MAX AGE IN STUDENT
    public class MaximumStudentAgeAttribute : ValidationAttribute
    {
        private readonly int _maxAge;

        public MaximumStudentAgeAttribute(int maxAge)
        {
            _maxAge = maxAge;
        }

        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            //if (value == null)
            //    return new ValidationResult("Date of Birth is required.");

            if (value is not DateOnly dob)
                return new ValidationResult("Invalid Date of Birth format.");

            var today = DateOnly.FromDateTime(DateTime.Today);
            var age = today.Year - dob.Year;

            // Adjust if birthday hasn't occurred yet this year
            if (dob > today.AddYears(-age))
                age--;

            if (age > _maxAge)
                return new ValidationResult($"Student age cannot be greater than {_maxAge} years.");

            return ValidationResult.Success;
        }
        public class UpdateRollNumbersRequest
        {
            public List<StudentRollNumberDTO> StudentRollNumbers { get; set; }
        }

        public class StudentRollNumberDTO
        {
            public int StudentId { get; set; }
            public int RollNo { get; set; }
        }

    }



}
