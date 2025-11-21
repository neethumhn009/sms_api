using SMSystem.Entity.ModelDTO.SMSBalanceDTO;
using SMSystem.Entity.Models;

namespace SMSystem.Services.Interfaces
{
    public interface ISMSBalanceRepository
    {
        Task<SMSBalance?> GetBalanceBySchoolIdAsync(int schoolId);
        Task<SMSDebitResponseDTO> DebitSMSAsync(DebitSMSDTO dto);
        Task<bool> RechargeSMSAsync(int schoolId, int quantity);
        Task<IEnumerable<SMSUsageLog>> GetUsageHistoryAsync(int schoolId, DateTime? fromDate = null, DateTime? toDate = null);
        Task<int> GetAvailableBalanceAsync(int schoolId);
    }
}