using SMSystem.Entity.Models.FeeManagementModels;
using System.ComponentModel.DataAnnotations;

namespace SMSystem.Entity.Models
{
    public class Class
    {
        [Key]
        public int ClassId { get; set; }

        [Required]
        [StringLength(50, ErrorMessage = "First name cannot be longer than 50 characters.")]
        public string Name { get; set; } = null!;
        public string? Stream { get; set; }
        
        public int SchoolId { get; set; }
        
        public virtual ICollection<Division>? Divisions { get; set; }
        public virtual ICollection<Student>? Students { get; set; }
        public virtual ICollection<AssignTeacher>? Assignteachers { get; set; }
        public virtual ICollection<Textbook>? Textbook { get; set; }
        public virtual ICollection<OtherReference>? OtherReference { get; set; }
        //publivirtual c ICollection<ExamTimeTable> examtimetables { get; set; }
        public virtual ICollection<ClassTimetable>? classtimetables { get; set; }
        public virtual ICollection<Result>? Results { get; set; }
        public virtual ICollection<Examsubjects>? examsubjects { get; set; }
        //public virtual ICollection<examclass>? Examclasses { get; set; }
        public virtual ICollection<ExamTimeTable>? ExamTimeTable { get; set; }
        public virtual School? School { get; set; }
        public virtual ICollection<Attendance>? Attendances { get; set; } 
        public virtual ICollection<Income>? Income { get; set; }
        public virtual ICollection<LiveClass>? LiveClass { get; set; }
        public virtual ICollection<Homework>? Homework { get; set; }
        public virtual ICollection<LiveClassTeacher>? LiveClassTeacher { get; set; }
        public virtual ICollection<LiveMeeting>? LiveMeetings { get; set; }
        public virtual ICollection<TransportAttendance>? TransportAttendance { get; set; }
        public virtual ICollection<ClassAndSubject>? ClassAndSubjects { get; set; }
        public virtual ICollection<TeacherClass>? TeacherClass { get; set; }
        public virtual ICollection<TimeSlot>? TimeSlot { get; set; }
        public virtual ICollection<TimeSlotClass> TimeSlotClasses { get; set; } = new List<TimeSlotClass>();
        public ICollection<AssignFee>? AssignFees { get; set; }
        public virtual ICollection<Attendancelog>? Attendancelogs { get; set; }
        public virtual ICollection<StudentResultPublish> studentresultpublish { get; set; }
        public virtual ICollection<StudentResultSubmission> StudentResultSubmission { get; set; }
       
        public virtual ICollection<SpcClassTemplate>? ClassTemplates { get; set; }
        public virtual ICollection<SpcStudentProgressResultRemark>? SpcStudentProgressResultRemarks { get; set; }
        public virtual ICollection<SpcStudentProgressResultCognitive>? SpcStudentProgressResultCognitives { get; set; }
        public virtual ICollection<SpcStudentProgressResultCompetency>? SpcStudentProgressResultCompetencies { get; set; }
        public virtual ICollection<Academicclass> Academicclasses { get; set; }
        public virtual ICollection<StudentFeeAssignmentRuleClass> StudentFeeAssignmentRuleClasses { get; set; }
= new List<StudentFeeAssignmentRuleClass>();
        public virtual ICollection<Applicants> Applicants { get; set; }




    }
}
