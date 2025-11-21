using SMSystem.Entity.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Interfaces
{
    public interface PaymentTypeInterface
    {
        Task<List<PaymentType>> GetAllAsync(int schoolId);
        Task<PaymentType?> GetPaymentTypeByIdAsync(int id);

        Task<PaymentType> CreatePaymentTypeAsync(PaymentType paymenttype);

        Task<PaymentType?> UpdatePaymentTypetAsync(int id, PaymentType paymenttype);

        Task<PaymentType?> DeletePaymentTypeAsync(int id);
        Task<PaymentType> GetPaymentTypeByIdAndAcademicYearAsync(int feeTypeId, int academicYearId);

    }
}
