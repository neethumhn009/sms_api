using SMSystem.Entity.ModelDTO.ClassDTO;
using SMSystem.Entity.ModelDTO.DivisionDTO;
using SMSystem.Entity.ModelDTO.TeacherDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.AssignTeacherDTO
{
    public class GetAssignDTO
    {
        public int SchoolId { get; set; }
        public string TeacherId { get; set; }
        public string TeacherName { get; set; }
        public List<AssignClassDivisionDTO> Assignments { get; set; }
    }
    public class AssignClassDivisionDTO
    {
        public int AssignTeacherId { get; set; }
        public int ClassId { get; set; }
        public string ClassName { get; set; }
        public int DivisionId { get; set; }
        public string DivisionName { get; set; }
    }
}
