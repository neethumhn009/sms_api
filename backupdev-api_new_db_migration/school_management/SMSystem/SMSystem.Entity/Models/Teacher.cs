using SMSystem.Entity.Models.LibraryManagement;
using SMSystem.Entity.Models.Shared;
using SMSystem.Entity.Security;

namespace SMSystem.Entity.Models
{
    public class Teacher : Applicationuser
    {
        public string? Position { get; set; } = null!;
        public string? ExperienceCertificates { get; set; } = string.Empty;
        public string? TeacherCodePrefix { get; set; }
        public string? TeacherCodeNumber { get; set; }
        public string? PreviousWorkAddress { get; set; }
        public string? HighestQualification { get; set; }
        public string? QualificationCertificates { get; set; } = string.Empty;
        public MaritalStatus? MaritalStatus { get; set; }

        // Nvigation Property
        public ICollection<AssignTeacher> Assignteachers { get; set; }
        public ICollection<ClassTimetable> classtimetables { get; set; }
        public ICollection<TeacherIntrest> TeacherIntrests { get; set; }
        public ICollection<TeacherSkills> TeacherSkills { get; set; }
        public ICollection<BorrowerTransactions> BorrowerTransactions { get; set; } = null!;
        public ICollection<Homework> Homework { get; set; } = null!;
        public ICollection<HomeworkCorrection> HomeworkCorrection { get; set; } = null!;
        public ICollection<LiveClassTeacher> LiveClassTeacher { get; set; }
        public ICollection<TeacherCommunication> TeacherCommunication { get; set; } = null!;
        public ICollection<ParentCommunication> ParentCommunication { get; set; } = null!;
        public ICollection<LiveMeeting> LiveMeetings { get; set; } = null!;
        public ICollection<LeaveTeacher> LeaveTeacher { get; set; } = null!;
        public ICollection<TeacherCertificate> TeacherCertificates { get; set; }
        public ICollection<TeacherWorkexperience> TeacherWorkexperiences { get; set; }
        public ICollection<TeacherAllocation> TeacherAllocation { get; set; }
        public ICollection<WeeklyPlanner>? WeeklyPlanners { get; set; }
        public ICollection<TeacherSuggestion> SuggestionsOfTeacher { get; set; }
        public virtual ICollection<attendanceofteacher> Attendanceofteachers { get; set; }
        public ICollection<Result>? Results { get; set; }
        public virtual ICollection<Teacherdepartment> Teacherdepartments { get; set; }
        public virtual ICollection<Teacheracademicstage> Teacheracademicstage { get; set; }
        public virtual ICollection<TeacherDevice> TeacherDevice { get; set; }



    }
}
