using SMSystem.Entity.Models;

namespace SMSystem.Services.Interfaces
{
    public interface IFeeManagement
    {
        Task<List<StudentFee>> GetStudentFeesAsync(int schoolId, int studentId);
        Task<StudentFee?> GetStudentFeeDetailsAsync(int studentFeeId, int studentId);

        //Payment History
        Task<PaymentHistory> AddPaymentHistoryAsync(int studentId, int studentFeeId, PaymentHistory paymentHistory);

    }
}
