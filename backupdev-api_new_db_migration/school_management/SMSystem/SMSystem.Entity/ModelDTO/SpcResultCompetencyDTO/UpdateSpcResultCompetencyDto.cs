using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.SpcResultCompetencyDTO
{
    public class UpdateSpcResultCompetencyDto
    {
        public int Id { get; set; }
        public int StudentId { get; set; }
        public string TeacherId { get; set; }
        public int ClassId { get; set; }
        public int DivisionId { get; set; }
        public int AcademicYear { get; set; }
        public List<UpdateCompetencyItemDto> CompetencyEntries { get; set; } = new();
    }

    public class UpdateCompetencyItemDto
    {
        public int Id { get; set; } 
        public int ItemId { get; set; }
        public List<TermGradeDto> TermGrades { get; set; } = new();
    }

    public class TermGradeDto
    {
        public int Id { get; set; } 
        public int TermId { get; set; }
        public int GradeId { get; set; }
    }
}
