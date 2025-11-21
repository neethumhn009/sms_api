using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.SpcResultCognitiveDTO
{
    public class UpdateSpcResultCognitiveDto
    {
        public int Id { get; set; }
        public int StudentId { get; set; }
        public string TeacherId { get; set; } = null!;
        public int ClassId { get; set; }
        public int DivisionId { get; set; }
        public int AcademicYear { get; set; }

        public List<UpdateSpcResultCognitiveEntryDto> CognitiveEntries { get; set; } = new();

    }

    public class UpdateSpcResultCognitiveEntryDto
    {
        public int Id { get; set; }
        public int ItemId { get; set; }
        public int LevelId { get; set; }

    }
}
