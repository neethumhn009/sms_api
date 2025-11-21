using SMSystem.Entity.ModelDTO.SpcCompetencyTermDTO;
using SMSystem.Entity.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Interfaces
{
    public interface ISpcCompetencyTermInterface
    {
        Task<SpcCompetencyTerm> CreateTermAsync(SpcCompetencyTerm entity);
        Task<List<SpcCompetencyTerm>> GetAllCompetencyTermsAsync(int? templateId);
        Task<SpcCompetencyTerm?> GetByIdAsync(int id);
        Task<SpcCompetencyTerm> UpdateTermAsync(UpdateSpcCompetencyTermDto dto);
        Task<bool> DeleteAsync(int id);

    }
}
