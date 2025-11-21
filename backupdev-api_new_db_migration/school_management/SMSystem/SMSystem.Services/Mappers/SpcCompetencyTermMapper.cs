using SMSystem.Entity.ModelDTO.SpcCompetencyTermDTO;
using SMSystem.Entity.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Mappers
{
    public static class SpcCompetencyTermMapper
    {
        public static SpcCompetencyTerm ToCreateSpcCompetencyTermDto(CreateSpcCompetencyTermDto dto)
        {
            return new SpcCompetencyTerm
            {
                TermName = dto.TermName,
                TemplateId = dto.TemplateId
            };
        }

        public static GetSpcCompetencyTermDto ToGetSpcCompetencyTermDto(SpcCompetencyTerm entity)
        {
            return new GetSpcCompetencyTermDto
            {
                TermId = entity.TermId,
                TermName = entity.TermName,
                TemplateId = entity.TemplateId
            };
        }

        public static GetSpcCompetencyTermDataDto ToGetSpcCompetencyTermDataDto(SpcCompetencyTerm entity)
        {
            return new GetSpcCompetencyTermDataDto
            {
                TermId = entity.TermId,
                TermName = entity.TermName,
                TemplateId = entity.TemplateId,
                TemplateTitle = entity.SpcTemplate.TemplateTitle
                
            };
        }
        public static void UpdateEntity(SpcCompetencyTerm entity, UpdateSpcCompetencyTermDto dto)
        {
            entity.TemplateId = dto.TemplateId;
            entity.TermName = dto.TermName;
        }
    }
}
