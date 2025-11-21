using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.ResultsDTO
{
    public class UpdateStudentResultsDTO
    {
        public int SchoolId { get; set; }
        public int ClassId { get; set; }
        public int DivisionId { get; set; }
        public string TeacherId { get; set; }
        public int AcademicyearId { get; set; }
        public string SubjectName { get; set; } = null!;
        public int AcademicstageId { get; set; }

        public int ExamId { get; set; }
        public List<UpdateStudentResultDTO> StudentResults { get; set; }
    }

    public class UpdateStudentResultDTO
    {
        public int StudentId { get; set; }
        public string? WrittenMarks { get; set; }
        public string? PracticalMarks { get; set; }
        public string? InternalMarks { get; set; }
        public string? VivaMarks { get; set; }
    }

}
