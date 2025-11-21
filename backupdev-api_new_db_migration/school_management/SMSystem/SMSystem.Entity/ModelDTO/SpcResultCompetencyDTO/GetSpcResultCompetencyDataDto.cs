using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.SpcResultCompetencyDTO
{
    public class GetSpcResultCompetencyDataDto
    {
        public int Id { get; set; }
        public int StudentId { get; set; }
        public string StudentName { get; set; }

        public string TeacherId { get; set; }
        public string TeacherName { get; set; }

        public int ClassId { get; set; }
        public string ClassName { get; set; }

        public int DivisionId { get; set; }
        public string DivisionName { get; set; }

        public int AcademicYear { get; set; }

        public List<GetSpcResultCompetencyDataEntryDto> SpcResultsEntry { get; set; } = new();

    }

    public class GetSpcResultCompetencyDataEntryDto
    {
        public int Id { get; set; }
        public int ItemId { get; set; }
        public string ItemName { get; set; } = string.Empty;

        public int SubSectionId { get; set; }
        public string SubSectionName { get; set; } = string.Empty;

        public int SectionId { get; set; }
        public string SectionName { get; set; } = string.Empty;

        public List<TermGradeDataDto> TermGrades { get; set; } = new();
    }

    public class TermGradeDataDto
    {
        public int Id { get; set; }
        public int TermId { get; set; }
        public string TermName { get; set; } = string.Empty;

        public int GradeId { get; set; }
        public string GradeName { get; set; } = string.Empty;
    }
}
