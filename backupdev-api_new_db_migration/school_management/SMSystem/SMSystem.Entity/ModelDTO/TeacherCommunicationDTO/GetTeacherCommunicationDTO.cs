using SMSystem.Entity.ModelDTO.ParentDTO;
using SMSystem.Entity.ModelDTO.TeacherDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.TeacherCommunicationDTO
{
    public class GetTeacherCommunicationDTO
    {
        public int CommunicationId { get; set; }
        public string Reply { get; set; }
        public string ParentId { get; set; }
        public string TeacherId { get; set; }
        public GetParentDTO? Parent { get; set; }
    }
}
