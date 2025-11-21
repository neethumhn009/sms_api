using SMSystem.Entity.ModelDTO.SpcCompetencySectionDTO;
using SMSystem.Entity.ModelDTO.SpcCompetencySectionItemDTO;
using SMSystem.Entity.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Interfaces
{
    public interface ISpcCompetencySectionItemInterface
    {
        Task<SpcCompetencySectionItem> CreateItemAsync(SpcCompetencySectionItem entity);
        Task<SpcCompetencySectionItem> UpdateItemAsync(UpdateSpcCompetencySectionItemDto dto);
        Task<bool> DeleteItemAsync(int id);

    }
}
