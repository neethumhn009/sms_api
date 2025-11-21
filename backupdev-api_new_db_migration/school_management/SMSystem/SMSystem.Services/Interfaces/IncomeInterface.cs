using SMSystem.Entity.Models;

namespace SMSystem.Services.Interfaces
{
    public interface IncomeInterface
    {
        Task<List<Income>> GetAllAsync();
        Task<Income?> GetIncomeByIdAsync(int Id);
        Task<Income> CreateIncomeAsync(Income income);

        Task<Income?> UpdateIncomeAsync(int Id, Income income);

        Task<Income?> DeleteIncomeAsync(int Id);
        Task<Income> GetIncomeByIdAndAcademicYearAsync(int IncomeId, int academicYearId);


    }
}
