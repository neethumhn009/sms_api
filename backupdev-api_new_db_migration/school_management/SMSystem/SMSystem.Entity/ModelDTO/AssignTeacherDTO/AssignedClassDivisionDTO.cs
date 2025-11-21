using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.AssignTeacherDTO
{
    public class AssignedClassDivisionDTO
    {
        public string ClassName { get; set; } = string.Empty;
        public string DivisionName { get; set; } = string.Empty;
        public int ClassId { get; set; }
        public int DivisionId { get; set; }
        public int StudentCount { get; set; }
        public string? TeacherProfileImage { get; set; }
    }
}
