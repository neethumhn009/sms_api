using SMSystem.Entity.ModelDTO.SpcCognitiveSectionItemDTO;
using SMSystem.Entity.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Interfaces
{
    public interface ISpcCognitiveSectionItemInterface
    {
        Task<SpcCognitiveSectionItem> CreateItemAsync(SpcCognitiveSectionItem entity);
        Task<bool> DeleteItemAsync(int id);
        Task<SpcCognitiveSectionItem> UpdateItemAsync(UpdateSpcCognitiveSectionItemDto dto);


    }
}
