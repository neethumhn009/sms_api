using Microsoft.EntityFrameworkCore.Storage;
using SMSystem.Entity.Models.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.StudentProgressCardDTO
{
    public class StudentProgressDto
    {
        public int StudentId { get; set; }
        public string StudentName { get; set; } = null!;
        public string? ProfilePic { get; set; }
        public string? Remark { get; set; }
        public int CognitiveResultId { get; set; }
        public int CompetencyResultId { get; set; }
        public int RemarkResultId { get; set; }
        public List<string> LoginIds { get; set; } = new();
        public int? ClassId { get; set; }
        public string? ClassName { get; set; }
        public int? DivisionId { get; set; }
        public string? DivisionName { get; set; }
        public int? AcademicYearId { get; set; }
        public double OverallProgress { get; set; }  // Combined cognitive + competency %
        public ProgressStatus ProgressStatus { get; set; }
        public string? Status { get; set; } // enum to string
        public bool IsPublished { get; set; }
    }
}
