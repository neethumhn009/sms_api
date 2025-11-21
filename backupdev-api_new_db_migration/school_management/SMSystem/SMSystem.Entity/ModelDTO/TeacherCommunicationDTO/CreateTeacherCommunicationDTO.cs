using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.TeacherCommunicationDTO
{
    public class CreateTeacherCommunicationDTO
    {
        public string Reply { get; set; }
        public string ParentId { get; set; }
        public string TeacherId { get; set; }
    }
}
