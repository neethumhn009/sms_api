using SMSystem.Entity.ModelDTO.AssignTeacherDTO;
using SMSystem.Entity.ModelDTO.ClasstimetableDTO;
using SMSystem.Entity.ModelDTO.ParentSuggestionDTO;
using SMSystem.Entity.ModelDTO.TeacherIntrestDTO;
using SMSystem.Entity.ModelDTO.TeacherSkillDTO;
using SMSystem.Entity.ModelDTO.TeacherSubjectDto;
using SMSystem.Entity.Models.Shared;


namespace SMSystem.Entity.ModelDTO.TeacherDTO
{
    public class GetTeacherDTO
    {
        public string? Id { get; set; }
        public string? TeacherCodePrefix { get; set; }
        public string? TeacherCodeNumber { get; set; }
        public string? EmployeeId { get; set; }
        public string? FirstName { get; set; } = null!;
        public string? MiddleName { get; set; } = string.Empty;
        public string? LastName { get; set; } = null!;
        public string? Email { get; set; } = null!;
        public DateOnly? dob { get; set; }
        public DateOnly? DateofJoin { get; set; }
        public Gender? Gender { get; set; }
        public string? Role { get; set; }
        public JobType? JobType { get; set; }
        public string? WorkExperience { get; set; }
        public string? PreviousWorkAddress { get; set; }
        public List<GetTeacherWorkExperienceDto>? ExperienceCertificates { get; set; } 
        public string? HighestQualification { get; set; }
        public string? QualificationCertificates { get; set; }
        public MaritalStatus? MaritalStatus { get; set; }
        public string Position { get; set; } = null!;
        public string Address { get; set; } = string.Empty;
        public string State { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string? PinCode { get; set; }
        public string? PhoneNumber { get; set; }
        public string? AlternateMobile { get; set; } = string.Empty;
        public string? ProfileImage { get; set; }
        public string? Resume { get; set; }
        public string? TotalExperience { get; set; }
        public string Activeacademicyear { get; set; } // or use an object
        public int department { get; set; }
        public string departmentname { get; set; }
        public int academicstage { get; set; }
        public string academicstagename { get; set; }

        public List<GetTeacherSubjectDto>? Subjects { get; set; }
        public List<GetTeacherInterstDto>? Interests { get; set; }
        public List<GetTeacherSkillsDto>? Skills { get; set; }
        public List<ClassTeacherDTO>? TeacherClasses { get; set; }
        public List<ClassTeacherDTO>? AssignTeacherDto { get; set; }
        public List<teacherstudentfeedbackDto>? studentFeedbacks { get; set; }
    }
    public class TeacherNotificationDto
    {
        public int NotificationId { get; set; }
        public string Title { get; set; }
        public string Message { get; set; }
        public int? studentId { get; set; }
        public string StudentName { get; set; } // <-- Include student name
        public DateTime CreatedAt { get; set; }
        public bool IsRead { get; set; }
        public string? StudentImage { get; set; }  // NEW
        //public string? TeacherImage { get; set; }
        public string? SenderImage { get; set; }
    }
    public class SubjectDTO
    {
        public int SubjectId { get; set; }
        public string SubjectName { get; set; }
    }

    public class GroupedTeacherSubjectDTO
    {
        public string TeacherId { get; set; }
        public string TeacherName { get; set; }
        public List<SubjectDTO> Subjects { get; set; }
    }
    public class TeacherClassSubjectDTO
    {
        public int ClassId { get; set; }
        public string ClassName { get; set; }

        public int DivisionId { get; set; }
        public string DivisionName { get; set; }

        public int SubjectId { get; set; }
        public string SubjectName { get; set; }
        public string? SubjectTypeName { get; set; }
        public bool IsClassTeacher { get; set; } // True if in AssignTeacher
    }

    public class TeacherExportDTO
    {
        public string FullName { get; set; }
        public string? Email { get; set; }
        public string? Mobile { get; set; }
        public string? Gender { get; set; }
        public DateOnly? DateOfBirth { get; set; }
        public string? Address { get; set; }
        public string? City { get; set; }
        public string? State { get; set; }
        public string? Pincode { get; set; }
        public string? JobType { get; set; }

        public string? Position { get; set; }
        public string? HighestQualification { get; set; }
        public string? MaritalStatus { get; set; }

        public List<string> Subjects { get; set; } = new();
        public List<string> Skills { get; set; } = new();
        public List<string> Interests { get; set; } = new();
        public List<string> ClassTakings { get; set; } = new();
        public List<string> WorkExperience { get; set; } = new();
    }


}
