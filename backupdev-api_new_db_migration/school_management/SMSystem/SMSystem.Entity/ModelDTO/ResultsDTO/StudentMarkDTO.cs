using SMSystem.Entity.Models.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.ResultsDTO
{
    public class StudentMarkDTO
    {
        public int StudentId { get; set; }
        public string? AdmissionPrefix { get; set; }
        public string? AdmissionNumber { get; set; }
        public string StudentName { get; set; }
        public int? RollNo { get; set; }
        public string? WrittenMarks { get; set; }
        public string? PracticalMarks { get; set; }
        public string? InternalMarks { get; set; }
        public string? VivaMarks { get; set; }
        public string Grade { get; set; }
        public string SubjectName { get; set; }
        public bool IsSubmitted { get; set; }
        public bool? IsGradebookGenerated { get; set; }
        public Teachercomment? TeacherComment { get; set; }
    }
}
