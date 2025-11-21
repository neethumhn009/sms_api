using SMSystem.Entity.Models.FeeManagementModels;
using SMSystem.Entity.Models.LibraryManagement;
using System.ComponentModel.DataAnnotations;

namespace SMSystem.Entity.Models
{
    public class Division
    {
        [Key]
        public int DivisionId { get; set; }
        public string? Name { get; set; }
        public string? Location { get; set; }
        public string? RoomNumber { get; set; }
        public int? Capacity { get; set; } = 0;
        public int ClassId { get; set; }

        public virtual ICollection<Student>? Students { get; set; }
        public virtual ICollection<AssignTeacher>? Assignteachers { get; set; }
        public virtual ICollection<Textbook>? Textbook { get; set; }
        public virtual ICollection<OtherReference>? OtherReference { get; set; }
        public virtual ICollection<ClassTimetable>? classtimetables { get; set; }
        public virtual ICollection<Examdivision>? examdivisions { get; set; }
        public virtual ICollection<Income>? Income { get; set; }
        public virtual ICollection<Homework>? Homework { get; set; }
        public virtual Class? Class { get; set; }
        public virtual ICollection<Attendancelog>? Attendancelog { get; set; }
        public virtual ICollection<Result>? Results { get; set; }
        public virtual ICollection<LiveClass>? LiveClass { get; set; }
        public virtual ICollection<LiveClassTeacher>? LiveClassTeacher { get; set; }
        public virtual ICollection<LiveMeeting>? LiveMeetings { get; set; }
        public virtual ICollection<TransportAttendance>? TransportAttendance { get; set; }
        public virtual ICollection<ClassAccessory>? ClassAccessories { get; set; }
        public virtual ICollection<Timetable>? TimeTables { get; set; }
        public ICollection<WeeklyPlanner>? WeeklyPlanners { get; set; }
        public ICollection<AssignFee>? AssignFees { get; set; }
        public virtual ICollection<StudentResultPublish> Studentresultpublish { get; set; }
        public virtual ICollection<StudentResultSubmission> StudentResultSubmission { get; set; }
        public virtual ICollection<SpcStudentProgressResultRemark>? SpcStudentProgressResultRemarks { get; set; }
        public virtual ICollection<SpcStudentProgressResultCognitive>? SpcStudentProgressResultCognitives { get; set; }
        public virtual ICollection<SpcStudentProgressResultCompetency>? SpcStudentProgressResultCompetencies { get; set; }


    }
}
