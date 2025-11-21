using SMSystem.Entity.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Interfaces
{
    public interface ExtraFeeInterface
    {
        Task<List<ExtraFee>> GetAllAsync(int FeeTypeId);
        Task<ExtraFee?> GetExtraFeeByIdAsync(int id);
        Task<ExtraFee> CreateExtraFeeAsync(ExtraFee _ExtraFee);
        Task<ExtraFee?> UpdateExtraFeeAsync(int id, ExtraFee _ExtraFee);
        Task<string?> DeleteExtraFeeAsync(int id);
    }
}
