using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.ClasstimetableDTO
{
    public class Teachersubjectsdto
    {
        public string TeacherId { get; set; }
        public string TeacherName { get; set; }

    }
    public class subjectsofteachers
    {

        public string SubjectName { get; set; }
        public List<Teachersubjectsdto> teachers { get; set; }=new List<Teachersubjectsdto>();

    }
}

