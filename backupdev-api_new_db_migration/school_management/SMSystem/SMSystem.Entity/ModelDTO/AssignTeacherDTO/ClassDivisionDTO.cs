using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.AssignTeacherDTO
{
    public class ClassDivisionDTO
    {
        public int ClassId { get; set; }
        public string ClassName { get; set; } = string.Empty;
        public List<DivisionDTO> Divisions { get; set; } = new List<DivisionDTO>();
    }
    public class DivisionDTO
    {
        public int DivisionId { get; set; }
        public string DivisionName { get; set; } = string.Empty;
    }

}
