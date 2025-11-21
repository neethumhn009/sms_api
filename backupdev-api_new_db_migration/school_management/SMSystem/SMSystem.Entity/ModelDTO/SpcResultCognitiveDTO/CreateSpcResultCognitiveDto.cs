using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.SpcResultCognitiveDTO
{
    public class CreateSpcResultCognitiveDto
    {
        public int StudentId { get; set; }
        public string TeacherId { get; set; } = null!;
        public int ClassId { get; set; }
        public int DivisionId { get; set; }
        public int AcademicYear { get; set; }

        public List<CreateSpcResultCognitiveEntryDto> SpcResultsEntry { get; set; } = new();

    }
    public class CreateSpcResultCognitiveEntryDto
    {
        public int ItemId { get; set; }
        public int LevelId { get; set; }
       
    }
}
