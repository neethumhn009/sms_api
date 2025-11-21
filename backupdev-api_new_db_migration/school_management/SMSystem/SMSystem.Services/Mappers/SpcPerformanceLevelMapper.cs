using SMSystem.Entity.ModelDTO.SpcPerformanceLevelDTO;
using SMSystem.Entity.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Mappers
{
    public static class SpcPerformanceLevelMapper
    {
        public static List<SpcCognitivePerformanceLevel> ToPerformanceLevelEntities(CreateSpcCognitivePerformanceLevelDto dto)
        {
            return dto.LevelName
                      .Split(',', StringSplitOptions.RemoveEmptyEntries)
                      .Select(name => new SpcCognitivePerformanceLevel
                      {
                          TemplateId = dto.TemplateId,
                          LevelName = name.Trim(),
                          IsDeleted = false
                      }).ToList();
        }

        public static GetSpcCognitivePerformanceLevelDto ToGetSpcPerformanceLevelDto(SpcCognitivePerformanceLevel entity)
        {
            return new GetSpcCognitivePerformanceLevelDto
            {
                LevelId = entity.LevelId,
                TemplateId = entity.TemplateId,
                LevelName = entity.LevelName
            };
        }

        public static void UpdateEntity(SpcCognitivePerformanceLevel entity, UpdateSpcCognitivePerformanceLevelDto dto)
        {
            entity.LevelName = dto.LevelName;
            entity.TemplateId = dto.TemplateId;
        }


    }
}
