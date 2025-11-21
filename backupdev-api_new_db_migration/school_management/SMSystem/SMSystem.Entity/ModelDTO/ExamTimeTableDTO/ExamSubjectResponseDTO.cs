using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.ExamTimeTableDTO
{
    public class ExamSubjectResponseDTO
    {
        public int ExamId { get; set; } // Exam Identifier
        public List<ClassWithSubjectsDTO> Classes { get; set; } // List of Classes with Subjects
    }

    public class ClassWithSubjectsDTO
    {
        public int ClassId { get; set; } // Class Identifier
        public int ExamScheduleId { get; set; } // Added ExamScheduleId
        public bool IsPublished { get; set; }
        public List<SubjectDetailsDTO> Subjects { get; set; } // List of Subjects for the Class
    }

    public class SubjectDetailsDTO
    {
        public int SubjectId { get; set; }
        public DateOnly ExamDate { get; set; }
        public string ExamStartTime { get; set; }
     
        public string TotalDuration { get; set; }

        public int? ExamTotalMarks { get; set; }
        
    }
}
