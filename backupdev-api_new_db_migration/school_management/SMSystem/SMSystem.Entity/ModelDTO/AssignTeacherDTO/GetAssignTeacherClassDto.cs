using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.AssignTeacherDTO
{
    public class GetAssignTeacherClassDto
    {
        public int ClassId { get; set; }
        public string? ClassName { get; set; }
        public int DivisionId { get; set; }
        public string? DivisionName { get; set; }

    }
}
