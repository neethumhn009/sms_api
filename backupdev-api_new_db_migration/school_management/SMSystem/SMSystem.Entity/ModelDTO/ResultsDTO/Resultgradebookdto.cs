using SMSystem.Entity.Models.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.ResultsDTO
{
    public class Resultgradebookdto
    {   public string SchoolName { get; set; }
        public string certificateName { get; set; }
        public string BodyText { get; set; }
        public string FooterText { get; set; }
        public string ClassName { get; set; }
        public string Section { get; set; }
        public string StudentName { get; set; }
        public int? RollNo { get; set; }
        public string ExamName { get; set; }
        public DateOnly PrintingDate { get; set; }
        public DateOnly ResultDate { get; set; }
        public string BackgroundImage { get; set; }
        public List<GradebookEntryDTO> Entries { get; set; }
        public int totalMarks { get; set; }  // Add total marks
    }
    public class GradebookEntryDTO
    {
        public string Subject { get; set; }
        public string Marks { get; set; }
        public string Grade { get; set; }
       
      
        public string ResultStatus { get; set; } // Pass/Fail Status
        public Teachercomment? Teachercomment { get; set; }
    }
}
