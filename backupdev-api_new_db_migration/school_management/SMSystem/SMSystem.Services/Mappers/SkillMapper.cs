using SMSystem.Entity.ModelDTO.SkillDTO;
using SMSystem.Entity.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Mappers
{
    public static class SkillMapper
    {
        public static GetSkillDTO ToGetSkillDTO(this Skill skillModel)
        {
            return new GetSkillDTO
            {
                Id = skillModel.Id,
                Name = skillModel.Name
            };
        }

        public static Skill ToCreateSkillDTO(this CreateSkillDTO skillModel)
        {
            return new Skill
            {
                SchoolId = skillModel.schoolId,
                Name = skillModel.Name,
            };

        }
    }
}
