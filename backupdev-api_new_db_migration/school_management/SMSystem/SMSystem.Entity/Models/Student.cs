using Microsoft.AspNetCore.Http;
using SMSystem.Entity.CustomValidations;
using SMSystem.Entity.Models.FeeManagementModels;
using SMSystem.Entity.Models.LibraryManagement;
using SMSystem.Entity.Models.Shared;
using SMSystem.Entity.Models.TransportationModels;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace SMSystem.Entity.Models
{
    public class Student : BaseTimeEntry
    {

        [Key]
        public int StudentId { get; set; }
        public string? StudentCodePrefix { get; set; }
        public string? StudentCodeNumber { get; set; }

        [Required]
        [StringLength(255, ErrorMessage = "First name cannot be longer than 255 characters.")]
        public string FirstName { get; set; } = null!;

        [StringLength(255, ErrorMessage = "Middle name cannot be longer than 255 characters.")]
        public string? MiddelName { get; set; }= "N/A";

        [StringLength(255, ErrorMessage = "Last name cannot be longer than 255 characters.")]
        public string? LastName { get; set; } = "N/A";

        [EmailAddress(ErrorMessage = "Invalid Email Address")]
        public string? Email { get; set; } = "N/A";

        [DataType(DataType.Date)]
        public DateOnly? dob { get; set; }

        [StringLength(10, ErrorMessage = "Gender cannot be longer than 10 characters.")]
        public Gender? Gender { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Roll number must be a positive integer.")]
        public int? RollNo { get; set; }  = 0;

        [Range(1, int.MaxValue, ErrorMessage = "Admission number must be a positive integer.")]
        public string? AdmissionPrefix { get; set; }

        [ConcurrencyCheck]
        public string? AdmissionNumber { get; set; }

        [DataType(DataType.Date)]
        public DateTime? AdmissionDate { get; set; }

        [AadhaarCardNumber(ErrorMessage = "Please enter a valid Aadhaar card number.")]
        public long? AadhaarCardNumber { get; set; } = 0;

        [StringLength(255, ErrorMessage = "Address cannot be longer than 255 characters.")]
        public string? Address { get; set; } = "N/A";

        [Range(10000, 99999, ErrorMessage = "Pincode must be a 5-digit number.")]
        public int? PinCode { get; set; } = 0;

        [StringLength(255, ErrorMessage = "Landmark cannot be longer than 255 characters.")]
        public string? Landmark { get; set; }= "N/A";

        [Phone(ErrorMessage = "Invalid mobile number")]
        public string? Mobile { get; set; }

        [Phone(ErrorMessage = "Invalid mobile number")]
        public string? AlternateMobile { get; set; } = "N/A";

        public string? ProfileImageName { get; set; } = "N/A";
        [NotMapped]
        public IFormFile? ProfileImageFile { get; set; }
        public string? BloodType { get; set; } = "N/A";

        public string? TransferCerificate { get; set; } = "N/A";

        // Relationship


        // public int EmergId { get; set; }


        public bool IsBusFacilityEnabled { get; set; } = false;
        public string? RequestedPickupPoint { get; set; } = "N/A";
        public string? Marklist { get; set; } = "N/A";

        public string? BirthCertificate { get; set; } = "N/A";
        public string? Ocicard { get; set; } = "N/A";
        public string? passportcopy { get; set; } = "N/A";
        [ForeignKey("Religion")]
        public int? ReligionId { get; set; }
        public Religion? Religion { get; set; }
        [ForeignKey("Caste")]
        public int? casteId { get; set; }
        public Caste? Caste { get; set; }
        public string? PreviousSchoolName { get; set; } = "N/A";
        public string? BoardPreviousSchool { get; set; } = "N/A";
        public string? PreviousSchoolAddress { get; set; } = "N/A";
        public bool issibiling { get; set; } = false;
        public string? previousadmissionnumber { get; set; } = "N/A";
        public string? reasonforleaving { get; set; } = "N/A";
        public string? lastclassattende { get; set; } = "N/A";
        public string? classto { get; set; } = "N/A";
        public string? transportmode { get; set; } = "N/A";
        
        
        public string? yearfrom { get; set; } = "N/A";
        public string? yearto { get; set; } = "N/A";
        public string? specificsyllabus { get; set; } = "N/A";
        public curriculum? curriculums { get; set; } = curriculum.NA;
        public firstlanguage? language { get; set; }=  firstlanguage.NA;
        public string? category { get; set; }="N/A";
        [ForeignKey("Nationality")]
        public int? nationalityId { get; set; }
      
        public Nationality? Nationality { get; set; }
        [ForeignKey("MotherTongue")]
        public int? mothertongueId { get; set; }

        public MotherTongue? MotherTongue { get; set; }
        [ForeignKey("ResidentStatuses")]
        public int? residentstatus { get; set; } = 1;
        public ResidentStatuses? ResidentStatuses { get; set; }
        [ForeignKey("nameofstates")]
        public int? mystateId { get; set; }
        public nameofstates? nameofstates { get; set; }
        [ForeignKey("District")]
        public int? mydistrictId { get; set; }
        public District? District { get; set; }
        [ForeignKey("Class")]
        public int? ClassId { get; set; }
        public Class? Class { get; set; }

        [ForeignKey("Division")]
        public int? DivisionId { get; set; } 
        public Division? Division { get; set; }

        [ForeignKey("AcademicYear")]
        public int? AcademicYearId { get; set; }
        public AcademicYear? AcademicYear { get; set; }

        [ForeignKey("School")]
        public int? SchoolId { get; set; }
        public School? School { get; set; }
        public string? City { get; set; } = "N/A";
        public bool isparentstaff { get; set; } = false;
        public string? transfercertificateno { get; set; } = "N/A";
        [ForeignKey("StreamSchool")]
        public int? SchoolStreamId { get; set; }

        public StreamSchool? StreamSchool { get; set; }
        //Navigation Property
        public ICollection<AcademicBackground>? AcademicBackgrounds { get; set; }
        public ICollection<EmergencyContact>? EmergencyContacts { get; set; }
        public ICollection<ParentStudent>? ParentStudents { get; set; }

        public ICollection<Leave>? leaves { get; set; }
        public ICollection<StudentAchievement>? achievements { get; set; }


        public ICollection<Attendance>? Attendances { get; set; }

        public ICollection<Income>? Income { get; set; }

        public ICollection<Studentresults>? studentsresults { get; set; }
        public ICollection<HomeworkCorrection> HomeworkCorrections { get; set; } = null!;
        public ICollection<Homework> Homeworks { get; set; } = null!;
        public ICollection<BorrowerTransactions>? BorrowerTransactions { get; set; }
        public ICollection<MedicalHistory>? MedicalHistory { get; set; }
        public ICollection<StudentCurrentMedication>? medications { get; set; }
        public ICollection<StudentFee>? StudentFees { get; set; }
        public ICollection<TransportAttendance>? TransportAttendance { get; set; }
        public StudentTransportAllocation? StudentTransportAllocations { get; set; }
        public ICollection<AreaOfIntereset> AreaOfInteresets { get; set; } = new List<AreaOfIntereset>();
        public ICollection<Hobbies> Hobbies { get; set; } = new List<Hobbies>();
        public ICollection<StudentRFID>? studentRFIDs { get; set; }
        public ICollection<SocialContact> SocialContact { get; set; }
        public ICollection<Promotion>promotions { get; set; }
        public ICollection<LiveClassparticipants> LiveClassparticipants { get; set; }
        public ICollection<StudentFeeTransaction> StudentFeeTransactions { get; set; }
        public virtual ICollection<TeacherHomeworkNotification> teacherHomeworkNotifications { get; set; }
        public virtual ICollection<TeacherNotification> TeacherNotification { get; set; }
        public virtual ICollection<ParentSuggestion> ParentSuggestion { get; set; }
        public virtual ICollection<Adminsuggestion> Adminsuggestions { get; set; }
        public virtual ICollection<TeacherSuggestion> TeacherSuggestions { get; set; }
        public virtual ICollection<SpcStudentProgressResultRemark>? SpcStudentProgressResultRemarks { get; set; }
        public virtual ICollection<SpcStudentProgressResultCognitive>? SpcStudentProgressResultCognitives { get; set; }
        public virtual ICollection<SpcStudentProgressResultCompetency>? SpcStudentProgressResultCompetencies { get; set; }
        public virtual ICollection<SpcStudentProgressResultPublication>? SpcStudentProgressResultPublications { get; set; }
        public virtual ICollection<medicalinformation> Medicalinformations { get; set; }
        public virtual ICollection<Studentsibiling> Studentsibilings { get; set; }=new List<Studentsibiling>();
        public virtual ICollection<studentlanguage> studentlanguages { get; set; }
        public virtual ICollection<StudentParentLoginSetting> StudentParentLoginSettings { get; set; }
        public virtual ICollection<StudentFeeTransactionHeader> StudentFeeTransactionHeader { get; set; } = new List<StudentFeeTransactionHeader>();
        public virtual ICollection<StudentFeeAssignmentRuleStudent> StudentFeeAssignmentRuleStudents { get; set; } = new List<StudentFeeAssignmentRuleStudent>();
        public virtual ICollection<StudentSwipeAttendance> StudentSwipeAttendances { get; set; } = new List<StudentSwipeAttendance>();
        public virtual StudentHouseAssignment StudentHouseAssignment { get; set; } 


        // Delete Flag
        public bool IsDeleted { get; set; } = false;
    }

}