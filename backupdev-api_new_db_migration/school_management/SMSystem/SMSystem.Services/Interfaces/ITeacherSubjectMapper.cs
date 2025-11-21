using SMSystem.Entity.ModelDTO.TeacherSubjectDto;
using SMSystem.Entity.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Interfaces
{
    public interface ITeacherSubjectMapper
    {
        GetTeacherSubjectDto Map(TeacherSubject teacherSubject);
       
    }
}
