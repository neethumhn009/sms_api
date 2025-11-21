using SMSystem.Entity.ModelDTO.ExtraCurricularDTO;
using SMSystem.Entity.Models;

namespace SMSystem.Services.Mappers
{
    public static class ExtraCurricularMapper
    {
        
        public static GetExtraCurricularDTO ToGetExtraCurricularDTO(this ExtraCurricular extraCurricularModel)
        {
            return new GetExtraCurricularDTO
            {
                Id = extraCurricularModel.Id,
                Name = extraCurricularModel.Name,
            };
        }
        
        public static ExtraCurricular ToCreateExtraCurricularDTO(this CreateExtraCurricular extraCurricularModel)
        {
            return new ExtraCurricular
            {
                schoolId = extraCurricularModel.schoolId,
                Name = extraCurricularModel.Name,
            };
        }

    }
}
