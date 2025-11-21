using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.stageDTO
{
   public class GetStageDTO
    { 
        public int StageId { get; set; }
        public string Stagecode { get; set; }
        public string StageName { get; set; }
        public int ClassesCount { get; set; }
        public string ClassesRange { get; set; }
        public List<ClassDTO> Classes { get; set; }
    }
    public class ClassDTO
    {
        public int ClassId { get; set; }
        public string ClassName { get; set; }
    }
}
