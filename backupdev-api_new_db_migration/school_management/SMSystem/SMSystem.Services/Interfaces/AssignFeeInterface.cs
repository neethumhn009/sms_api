using SMSystem.Entity.ModelDTO.AssignFeeDTO;
using SMSystem.Entity.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Interfaces
{
    public interface AssignFeeInterface
    {
        Task<List<AssignFee>> GetAllAsync(int schoolId);
        Task<AssignFee?> GetAssignFeeByIdAsync(int id);
        Task<AssignFee> CreateAssignFeeAsync(AssignFee _AssignFee);
        Task<AssignFee?> UpdateAssignFeeAsync(int id, AssignFee _AssignFee);
        Task<string?> DeleteAssignFeeAsync(int id);
        Task<IEnumerable<AssignFee>> GetFeeDetailsByStudentIdAsync(int studentId, DateTime? startDate, DateTime? endDate, int? academicYearId);
        Task<List<StudentFeeTransactionDTO>> GetStudentFeeTransactionsAsync(int? schoolId, int? academicYearId);
        Task<List<StudentFeeTransactionDTO>> GetStudentFeeTransactionsByStudentIdAsync(
      int studentId,
      int? academicYearId,
      DateOnly? startDate,
      DateOnly? endDate, int? feeTypeId);

        Task<List<SchoolEarningPendingDto>> GetMonthlyEarningsPendings(int schoolId, int year);
    }
}
