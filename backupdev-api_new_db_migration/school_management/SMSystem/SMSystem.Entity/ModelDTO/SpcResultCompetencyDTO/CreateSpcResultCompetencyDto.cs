using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.SpcResultCompetencyDTO
{
    public class CreateSpcResultCompetencyDto
    {
        public int StudentId { get; set; }
        public string TeacherId { get; set; } = null!;
        public int ClassId { get; set; }
        public int DivisionId { get; set; }
        public int AcademicYear { get; set; }

        public List<CompetencyItemDto> SpcResultsEntry { get; set; } = new();
    }

    public class CompetencyItemDto
    {
        public int ItemId { get; set; }
        public List<CompetencyTermGradeDto> TermGrades { get; set; } = new();
    }

    public class CompetencyTermGradeDto
    {
        public int TermId { get; set; }
        public int GradeId { get; set; }
    }
}

