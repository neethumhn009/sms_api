using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.ExamTimeTableDTO
{
    public class examclassdto
    {
        public List<SubjectDetailsDTOexam> Subjects { get; set; }
    }

    public class SubjectDetailsDTOexam
    {
        public DateOnly ExamDate { get; set; }
        public string ExamStartTime { get; set; }
        public string Duration { get; set; }
        public int? ExamTotalMarks { get; set; }
        
        public string SubjectName { get; set; }
       }

    public class UpdateExamSubjectsDTO
    {
        public List<UpdateSubjectDTO> UpdatedSubjects { get; set; }
    }

    public class UpdateSubjectDTO
    {
        public int SubjectId { get; set; }
        public DateOnly ExamDate { get; set; }
        public string ExamStartTime { get; set; }
        public string Duration { get; set; }
        public int ExamTotalMarks { get; set; }
          }

}

