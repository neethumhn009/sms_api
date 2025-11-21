using SMSystem.Entity.ModelDTO.AssignTeacherDTO;
using SMSystem.Entity.ModelDTO.ClassDTO;
using SMSystem.Entity.ModelDTO.DivisionDTO;
using SMSystem.Entity.Models;
using SMSystem.Entity.Models.Shared;

namespace SMSystem.Entity.ModelDTO.StudentDTO
{
    public class GetStudentDTO
    {
        public int StudentId { get; set; }
        public string? StudentCodePrefix { get; set; }
        public string? StudentCodeNumber { get; set; }
        public string FirstName { get; set; } = null!;
        public string? MiddleName { get; set; }
        public string LastName { get; set; } = null!;
        public string Email { get; set; } = string.Empty;
        public DateOnly? dob { get; set; }
        public Gender? Gender { get; set; }
        public int? RollNo { get; set; }
        public string? AdmissionPrefix { get; set; }
        public string? AdmissionNumber { get; set; }
        public DateTime? AdmissionDate { get; set; }
        public int? academicyearId { get; set; }
        public string? AcademicYear { get; set; }
        public long? AadhaarCardNumber { get; set; }
        public string? Address { get; set; } = null!;
        public int? district{ get; set; } = null!;
        public int? State { get; set; } = null!;
        public string? City { get; set; }
        public int? nationalityId { get; set; } = null!;
        public int? mothertongueId { get; set; }
        public int? residentstatusId { get; set; } = null!;
        public int? religionId { get; set; }
        public int? casteId { get; set; }
        public string? Landmark { get; set; }
        public int? PinCode { get; set; }
        public string? Mobile { get; set; }
        public string? AlternativeMobile { get; set; }
        public string? ProfileImageName { get; set; }
        public string? BloodType { get; set; }
        public string? TransferCertificate { get; set; }
        public string? TransferCertificateno { get; set; }
        public string? MarkList { get; set; }
        public string? BirthCertificate { get; set; }
        public string? Religion { get; set; }
        public string? PreviousSchoolName { get; set; }
        public string? BoardPreviousSchool { get; set; }
        public string? PreviousSchoolAddress { get; set; }
        public bool? IsBusFacilityEnabled { get; set; }
        public bool? sendlogincredentials { get; set; }
        public NotificationOption? logincredentialsnotifyby { get; set; }
        public string? RequestedPickupPoint { get; set; }
        public string? OCICard { get; set; }
        public string? passportcopy { get; set; }
        public bool issibiling { get; set; } = false;
        public string? previousadmissionnumber { get; set; }
        public string? reasonforleaving { get; set; }
        public string? lastclassattende { get; set; }
        public string? classto { get; set; }
        public string? nationalityname { get; set; }
        public string? residentstatusname { get; set; }
        public string? religionname { get; set; }
        public string? castename { get; set; }
        public string? mothertonguename { get; set; }
        public string? statename { get; set; }
        public string? districtname { get; set; }
        public string? transportmode { get; set; }

        public string? yearfrom { get; set; }
        public string? yearto { get; set; }
        public string? specificsyllabus { get; set; }
        public curriculum? curriculum { get; set; }
        public firstlanguage? firstlanguage { get; set; }
        public string? category { get; set; }
        public bool? isparentemployed { get; set; }
        public string? AcademicStageLevelName { get; set; }
        public string? SchoolStreamName { get; set; }

        public GetClassDTO Class { get; set; }
        public GetDivisionDTO Division { get; set; }

        public GetStudentClassTeacherDto classTeacher { get; set; }
        public List<GetStudentParentDto> Parents { get; set; }
        public List<AreaOfIntereset> cocurriculumactivities { get; set; }
        public List<studentlanguage> languagesknown { get; set; }
        public List<StudentsibilingDTO> studentsibilings { get; set; }

        //public DateTime CreatedDate { get; set; }
        public string Name { get; set; }
        public string AttendanceStatus { get; set; }
        public string MedicalStatus { get; set; } = "Healthy";

    }
    public class StudentsibilingDTO
    {
        public int Id { get; set; }
        public string sibilingname { get; set; }
        public int ClassId { get; set; }
        public string ClassName { get; set; }      // ✅ new
        public int DivisionId { get; set; }
        public string DivisionName { get; set; }   // ✅ new
    }


    public class StudentProfileCompletionDTO
    {
        public int StudentId { get; set; }
        public double CompletionPercentage { get; set; }
        public string Message { get; set; } = string.Empty;
        public List<string> MissingFields { get; set; } = new();
    }


}
