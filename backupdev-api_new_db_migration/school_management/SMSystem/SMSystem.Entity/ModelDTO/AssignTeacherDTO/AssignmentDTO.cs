using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.AssignTeacherDTO
{
    public class AssignmentDTO
    {
        public int AssignTeacherId { get; set; }
        public int ClassId { get; set; }
        public string? ClassName { get; set; }
        public int DivisionId { get; set; }
        public string? DivisionName { get; set; }
    }
    public class GetAssignTeacherDTO
    {
        public int SchoolId { get; set; }
        public string TeacherId { get; set; } = string.Empty;
        public string? TeacherName { get; set; }
        public List<AssignmentDTO> Assignments { get; set; } = new List<AssignmentDTO>();
    }

}
