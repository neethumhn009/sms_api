using SMSystem.Entity.ModelDTO.TeacherSkillDTO;
using SMSystem.Entity.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Mappers
{
    public static class TeacherSkillMapper
    {
        public static GetTeacherSkillsDto ToGetTeacherSkill(this TeacherSkills teacherModel)
        {
            return new GetTeacherSkillsDto
            {
                Id = teacherModel.Id,
                Title = teacherModel.Title
            };
        }
    }
}
