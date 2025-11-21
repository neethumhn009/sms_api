using SMSystem.Entity.ModelDTO.TeacherSubjectDto;
using SMSystem.Entity.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Mappers
{
    public static class TeacherSubjectMapper
    {
        public static GetTeacherSubjectDto ToGetTeacherSubject(this TeacherSubject TSmodel)
        {
            return new GetTeacherSubjectDto
            {
                Id = TSmodel.Id,
                SubjectId = TSmodel.Subject?.SubjectId ?? 0,
                SubjectName = TSmodel.Subject?.Name ?? string.Empty
            };
        }
    }
}
