using SMSystem.Entity.ModelDTO.SpcCompetencySectionDTO;
using SMSystem.Entity.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Interfaces
{
    public interface ISpcCompetencySectionInterface
    {
        Task<SpcCompetencySection> CreateSectionAsync(SpcCompetencySection entity);
           Task<SpcCompetencySection> UpdateSectionAsync(UpdateSpcCompetencySectionDto entity);
           Task<List<SpcCompetencySection>> GetSectionsByTemplateIdAsync(int templateId);
           Task<bool> DeleteSectionAsync(int sectionId);
   
    }
}
