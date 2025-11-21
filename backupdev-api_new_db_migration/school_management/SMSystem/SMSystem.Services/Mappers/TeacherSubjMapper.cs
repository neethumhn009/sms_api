using SMSystem.Entity.ModelDTO.TeacherSubjectDto;
using SMSystem.Entity.Models;
using SMSystem.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Mappers
{
    public class TeacherSubjMapper : ITeacherSubjectMapper
    {
       
        public GetTeacherSubjectDto Map(TeacherSubject teacherSubject)
        {
            return new GetTeacherSubjectDto
            {
                Id = teacherSubject.Id,
                SubjectId = teacherSubject.Subject?.SubjectId ?? 0,
                SubjectName = teacherSubject.Subject?.Name ?? string.Empty
            };
        }

       
    }
}
