using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.SpcPerformanceLevelDTO
{
    public class GetSpcCognitivePerformanceLevelDto
    {
        public int LevelId { get; set; }
        public int TemplateId { get; set; }
        public string? LevelName { get; set; }
    }
}
