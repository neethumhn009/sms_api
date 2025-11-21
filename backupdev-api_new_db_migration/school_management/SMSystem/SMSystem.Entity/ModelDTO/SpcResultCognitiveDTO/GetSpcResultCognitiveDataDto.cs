using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.SpcResultCognitiveDTO
{
    public class GetSpcResultCognitiveDataDto
    {
        public int Id { get; set; }
        public int StudentId { get; set; }
        public string StudentName { get; set; } = string.Empty;
        public string TeacherId { get; set; } = null!;
        public string TeacherName { get; set; } = null!;
        public int ClassId { get; set; }
        public string ClassName { get; set; } = string.Empty;
        public int DivisionId { get; set; }
        public string DivisionName { get; set; } = string.Empty;
        public int AcademicYear { get; set; }

        public List<GetSpcResultCognitiveDataEntryDto> SpcResultCognitiveDataEntryDtos { get; set; } = new();
    }

    public class GetSpcResultCognitiveDataEntryDto
    {
        public int ItemId { get; set; }
        public string ItemName { get; set; } = string.Empty;
        public int LevelId { get; set; }
        public string LevelName { get; set; } = string.Empty;
        public int SectionId { get; set; }
        public string SectionName { get; set; } = string.Empty;

    }
}
