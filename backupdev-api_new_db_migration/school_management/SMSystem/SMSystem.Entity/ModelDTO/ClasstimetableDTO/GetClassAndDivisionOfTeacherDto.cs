using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.ClasstimetableDTO
{
    public class GetClassAndDivisionOfTeacherDto
    {
        public int ClassId { get; set; }
        public string ClassName { get; set; }
        public int DivisionId { get; set; }
        public string DivisionName { get; set; }

    }
}
