using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.stageDTO
{
   public class StageResponseDTO
    {  public int? schoolId { get; set; }
        public int StageId { get; set; }
        public string stageCode { get; set; }
        public string stageName { get; set; }
        public List<StageClassDTO> stageclasses { get; set; }
    }

    public class StageClassDTO
    {
        public int classId { get; set; }
        public string className { get; set; }
    }
    public class exportstageDTO
    {
        public string AcademicstageCode { get; set; }
        public string AcademicstageName { get; set; }
        public List<ExportClassDTO> Classes { get; set; } = new List<ExportClassDTO>();


    }
    public class ExportClassDTO
    {
        //public int ClassId { get; set; }
        public string ClassName { get; set; }
    }
}
