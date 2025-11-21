using SMSystem.Entity.ModelDTO.ClassDTO;
using SMSystem.Entity.ModelDTO.DivisionDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.LiveClassDTO
{
    public class GetLiveClassDTO
    {
        public int LiveClassId { get; set; }
        public int ClassId { get; set; }
        public int DivisionId { get; set; }
        public DateOnly Date { get; set; }
        public TimeOnly MeetingTime { get; set; }
        public string MeetingLink { get; set; }
        public string Description { get; set; }
        public GetClassDTO Class { get; set; }
        public GetDivisionDTO Division { get; set; }

    }
}
