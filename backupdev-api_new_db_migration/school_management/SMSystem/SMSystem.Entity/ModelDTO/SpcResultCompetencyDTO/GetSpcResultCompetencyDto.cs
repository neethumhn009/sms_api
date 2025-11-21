using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.SpcResultCompetencyDTO
{
    public class GetSpcResultCompetencyDto
    {
        public int Id { get; set; }
        public int StudentId { get; set; }
        public string TeacherId { get; set; } = null!;
        public int ClassId { get; set; }
        public int DivisionId { get; set; }
        public int AcademicYear { get; set; }
        public List<GetSpcResultCompetencyEntryDto> SpcResultsEntry { get; set; } = new();
    }
    public class GetSpcResultCompetencyEntryDto
    {
        public int Id { get; set; }       
        public int ItemId { get; set; }

        public List<TermGradeDto> TermGrades { get; set; } = new();
    }

    public class GetSpcGradeDto
    {
        public int TermId { get; set; }
        public int GradeId { get; set; }
    }
}
