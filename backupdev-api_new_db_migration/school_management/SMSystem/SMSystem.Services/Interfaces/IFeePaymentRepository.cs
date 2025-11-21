using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.ModelDTO.FeePaymentDTO;
using SMSystem.Entity.ModelDTO.OrderDetailsDTO;
using SMSystem.Entity.Models.FeeManagementModels;
using SMSystem.Entity.Models.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Interfaces
{
    public interface IFeePaymentRepository
    {

        Task<FeeStatsResponse> GetFeeStatsAsync(int schoolId, int academicYearId);
        Task<string> CreateFeeOrderAsync(CreateFeePaymentDto paymentDto);
        Task<bool> VerifyFeePaymentAsync(string orderId);
        Task<List<FeePayment?>> GetPaymentDetailsAsync(string orderId);
        Task<StudentFeeTransactionHeader?> GetByIdWithDetailsAsync(int id);
        Task<IEnumerable<StudentFeeTransactionHeader>> GetAllWithDetailsAsync(FeePaymentGetFilter filter);
        Task<UpdateStatusResult> UpdateIsActiveStatusAsync(List<int> ids, bool isActive);

        // Batch Job
        Task SoftDeleteAdjustmentTransactionsAsync(DateTime now, CancellationToken cancellationToken);
        Task SoftDeleteFineTransactionsAsync(DateTime now, CancellationToken cancellationToken);
    }
}
