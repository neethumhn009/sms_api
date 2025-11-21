using SMSystem.Entity.ModelDTO.SpcCompetencyGradeDTO;
using SMSystem.Entity.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Mappers
{
    public static class SpcCompetencyGradeMapper
    {
        public static List<SpcCompetencyGrade> ToCompetencyGradeEntities(CreateSpcCompetencyGradeDto dto)
        {
            return dto.GradeName
                      .Split(',', StringSplitOptions.RemoveEmptyEntries)
                      .Select(name => new SpcCompetencyGrade
                      {
                          GradeName = name.Trim(),
                          TemplateId = dto.TemplateId
                      }).ToList();
        }


        public static GetSpcCompetencyGradeDto ToGetCompetencyGradeDto(SpcCompetencyGrade entity)
        {
            return new GetSpcCompetencyGradeDto
            {
                GradeId = entity.GradeId,
                GradeName = entity.GradeName,
                TemplateId = entity.TemplateId
            };
        }

        public static GetSpcCompetencyGradeDataDto ToCompetencyGradeDataDto(SpcCompetencyGrade entity)
        {
            return new GetSpcCompetencyGradeDataDto
            {
                GradeId = entity.GradeId,
                GradeName = entity.GradeName,
                TemplateId = entity.TemplateId,
                TemplateTitle = entity.SpcTemplate.TemplateTitle
            };
        }

        public static void UpdateEntity(SpcCompetencyGrade entity, UpdateSpcCompetencyGradeDto dto)
        {
            entity.TemplateId = dto.TemplateId;
            entity.GradeName = dto.GradeName;
        }
    }
}
