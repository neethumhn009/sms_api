//using SMSystem.Entity.Migrations;
using SMSystem.Entity.Models.Shared;
using SMSystem.Entity.Security;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SMSystem.Entity.Models
{
    public class ExamTimeTable
    {
        [Key]
        public int ExamID { get; set; }
        public string? ExamName { get; set; }

        public int schoolId { get; set; }
        public string? createdbyid { get; set; }
        public int? academicyearid { get; set; }
        public int? classid { get; set; }
        public DateOnly? fromdate { get; set; }
        public DateOnly? todate { get; set; }
        public bool ExamPublished { get; set; } = false;


        public School school { get; set; }
        public virtual Class? Class { get; set; }
        public virtual AcademicYear? academicYear { get; set; }

        public Applicationuser applicationuser { get; set; }

        public ICollection<Gradebook> Gradebook { get; set; }
        public ICollection<Examdivision> examdivisions { get; set; }
        public ICollection<GradeMark> GradeMark { get; set; }

        public ICollection<Result> Results { get; set; }
        public ICollection<Examsubjects> examsubjects { get; set; }
        //public ICollection<examclass> ExamClasses { get; set; }
       
        public ICollection<ExamClassSchedule> ExamClassSchedules { get; set; }

        [InverseProperty("exams")]
        public virtual ICollection<StudentResultPublish>? Studentresultpublish { get; set; }
        [InverseProperty("exams")]
        public virtual ICollection<StudentResultSubmission>? StudentResultSubmission { get; set; }


    }
}

   
