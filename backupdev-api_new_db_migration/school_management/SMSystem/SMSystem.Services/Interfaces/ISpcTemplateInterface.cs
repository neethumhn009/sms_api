using SMSystem.Entity.ModelDTO.SpcTemplateDTO;
using SMSystem.Entity.Models;
using SMSystem.Entity.Models.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Interfaces
{
    public interface ISpcTemplateInterface
    {
        Task<SpcTemplate> CreateSpcTemplateAsync(SpcTemplate spcTemplate);

        Task<GetSpcTemplateDataDto> GetSpcTemplateByIdAsync(int templateId);

        Task<List<GetSpcTemplateDataDto>> GetTemplatesBySchoolIdAsync(int schoolId,int? classId, int? academicYearId , TemplateStatus? status);

        Task<SpcTemplate> UpdateTemplateAsync(UpdateSpcTemplateDto dto);

        Task<bool> DeleteTemplateAsync(int templateId);

        Task<string?> PublishTemplateAsync(int templateId);


    }
}
