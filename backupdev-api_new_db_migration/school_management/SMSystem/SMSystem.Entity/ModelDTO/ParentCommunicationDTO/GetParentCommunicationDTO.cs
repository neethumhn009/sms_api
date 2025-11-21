using SMSystem.Entity.ModelDTO.ClassDTO;
using SMSystem.Entity.ModelDTO.TeacherDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.ParentCommunicationDTO
{
    public class GetParentCommunicationDTO
    {
        public int CommunicationId { get; set; }
        public string Reply { get; set; }
        public string ParentId { get; set; }
        public string TeacherId { get; set; }
        public GetTeacherDTO Teacher { get; set; }

    }
}
