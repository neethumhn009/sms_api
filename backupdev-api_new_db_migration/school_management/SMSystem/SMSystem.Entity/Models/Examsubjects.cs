using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.Models
{
    public class Examsubjects
    {
        [Key]
        public int Id { get; set; }
        //public int? classId { get; set; }
        //public int? academicyearId { get;set; }
        //public int? divisionId { get; set; }
        public DateOnly ExamDate { get; set; }
        public string? ExamStartTime { get; set; }
        
        public string? Duration { get; set; }

      
        public int? ExamTotalMarks { get; set; }
        public int? ExamMinimumMarks { get; set; }

        //public string? portions { get; set; }
        public int SubjectId { get; set; }
        public Subject subjects { get; set; }
        public int examId { get; set; }
        public ExamTimeTable examtimetable { get; set; }
        //public Class classes { get; set; }  
        //public AcademicYear academicyear { get; set; }
        //public int? ExamClassScheduleId { get; set; }  
        //public ExamClassSchedule ExamClassSchedule { get; set; }
    }
}
