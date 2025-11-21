using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.TeacherfilterDTO
{
    public class filterresponsedto
    {
        public string? Name { get; set; }
        public DateOnly? DateOfJoin { get; set; }
        public string? SubjectName { get; set; }
        public string? ClassTeacherOf { get; set; }


    }
}
