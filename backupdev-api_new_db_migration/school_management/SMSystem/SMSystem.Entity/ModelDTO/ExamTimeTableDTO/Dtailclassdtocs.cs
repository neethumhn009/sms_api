using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.ExamTimeTableDTO
{
    public class Dtailclassdtocs
    {

        public int ExamId { get; set; }
        public string ExamName { get; set; }
        public int SchoolId { get; set; }
        public int AcademicyearId { get; set; }
        public string AcademicYear { get; set; }
        public List<examClassDetailsDTO> Classes { get; set; }
    }

    public class examClassDetailsDTO
    {
        public int ClassId { get; set; }
        public string ClassName { get; set; }
        public List<ExamsSubjectDetailsDTO> Subjects { get; set; }
    }

    public class ExamsSubjectDetailsDTO
    {
        public int RowId { get; set; } // Row ID from Examsubjects
        public int SubjectId { get; set; }
        public string SubjectName { get; set; }
        public string ExamDate { get; set; }
        public string ExamStartTime { get; set; }
        public string Duration { get; set; }
        public int ExamTotalMarks { get; set; }
    }
}
