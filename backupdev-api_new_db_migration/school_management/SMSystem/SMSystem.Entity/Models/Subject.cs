using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SMSystem.Entity.Models.Shared;

namespace SMSystem.Entity.Models
{
    public class Subject
    {
        [Key]
        public int SubjectId { get; set; }

        [Required]
        [StringLength(50, ErrorMessage = "First name cannot be longer than 50 characters.")]
        public string Name { get; set; } = null!;
        public string? Subjectcode { get; set; }
        public SubjectTypeEnum? SubjectType { get; set; }
        public categorysubject? categorysubject { get; set; }
        public int? academicstageId { get; set; }
        public AcademicsStage AcademicsStage { get; set; }
        public int? depId { get; set; }
        public Department Department { get; set; }
        //public bool? IsTheory { get; set; }
        //public bool? IsPractical { get; set; }
        //public ICollection<Teacher> Teacher { get; set; }
        public ICollection<OtherReference> OtherReference { get; set; }
        //public ICollection<ExamTimeTable> examtimetables { get; set; }
        public ICollection<ClassTimetable> classtimetables { get; set; }
        public ICollection<TeacherSubject> TeacherSubjects { get; set; }

        public int SchoolId { get; set; }
        //Navigation Property
        public School School { get; set; }
        public ICollection<Result> Results { get; set; }
        public ICollection<Examsubjects> examsubjects { get; set; }

        public ICollection<Homework> Homework { get; set; }
        public ICollection<HomeworkCorrection> HomeworkCorrections { get; set; }
        public ICollection<LiveClassTeacher>? LiveClassTeacher { get; set; }
        public virtual ICollection<Subjectstream> Subjectstreams { get; set; }
        //public ICollection<WeeklyPlanner>? WeeklyPlanners { get; set; }

    }
}
