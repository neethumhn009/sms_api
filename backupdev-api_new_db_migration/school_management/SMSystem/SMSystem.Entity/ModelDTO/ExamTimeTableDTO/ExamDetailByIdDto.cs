using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SMSystem.Entity.Models;

namespace SMSystem.Entity.ModelDTO.ExamTimeTableDTO
{
    public class ExamDetailByIdDto
    {
        public int ExamId { get; set; }
        public string ExamName { get; set; }
        public int SchoolId { get; set; }
        public int academicyearId { get; set; }
        public string AcademicYear { get; set; }
        
        
        public List<ClassDetailsDTO> Classes { get; set; }
    }
    public class ClassDetailsDTO
    {
        public int ClassId { get; set; }
        public string ClassName { get; set; }
        public int ExamClassScheduleId { get; set; } 
        public int PublishExam { get; set; }
        public List<examSubjectDetailsDTO> Subjects { get; set; }
    }

    public class examSubjectDetailsDTO
    {
        public int rowId { get; set; }
        public int SubjectId { get; set; }
        public string SubjectName { get; set; }
        public DateOnly ExamDate { get; set; }
        public string ExamStartTime { get; set; }
        public string Duration { get; set; }
        public int ExamTotalMarks { get; set; }
       

    }

}
