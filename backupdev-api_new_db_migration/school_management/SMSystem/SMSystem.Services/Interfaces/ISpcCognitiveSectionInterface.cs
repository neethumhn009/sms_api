using SMSystem.Entity.ModelDTO.SpcCognitiveSectionDTO;
using SMSystem.Entity.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Interfaces
{
    public interface ISpcCognitiveSectionInterface
    {
        Task<SpcCognitiveSection> CreateSectionAsync(SpcCognitiveSection entity);
        Task<SpcCognitiveSection> UpdateSectionAsync(UpdateSpcCognitiveSectionDto dto);
        Task<List<SpcCognitiveSection>> GetSectionsByTemplateIdAsync(int templateId);
        Task<bool> DeleteSectionAsync(int sectionId);

    }
}
