using SMSystem.Entity.ModelDTO.SMSPaymentLogDTO;
using SMSystem.Entity.Models;

namespace SMSystem.Services.Interfaces
{
    public interface ISMSPaymentLogRepository
    {
        Task<SMSPaymentLog> CreateAsync(SMSPaymentLog entity);
        Task<SMSPaymentLog?> GetByIdAsync(int id);
        Task<IEnumerable<SMSPaymentLog>> GetAllAsync(SMSPaymentLogFilterDTO? filter = null);
        Task<bool> UpdateAsync(int id, SMSPaymentLog entity);
        Task<bool> DeleteAsync(int id);
        Task<IEnumerable<SMSPaymentLog>> GetBySchoolIdAsync(int schoolId);
        Task<IEnumerable<SMSPaymentLog>> GetByAcademicYearIdAsync(int academicYearId);
        Task<decimal> GetTotalAmountBySchoolAsync(int schoolId, int? academicYearId = null);
        Task<int> GetTotalSMSQuantityBySchoolAsync(int schoolId, int? academicYearId = null);
    }
}