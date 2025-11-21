using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.AssignTeacherDTO
{
    public class GetAssignedTeachersDTO
    {
        public string TeacherName { get; set; } = string.Empty;
        public string TeacherEmail { get; set; } = string.Empty;
        public List<string> Subjects { get; set; } = new List<string>();
        public List<string> AssignedClasses { get; set; } = new List<string>();
        public string? CreatedDateTime { get; set; } = null;
        public List<string> ClassesTaken { get; set; } = new List<string>();
    }

   
}
