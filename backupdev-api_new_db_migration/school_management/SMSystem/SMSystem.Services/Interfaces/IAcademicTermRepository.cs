using SMSystem.Entity.Models.FeeManagementModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Interfaces
{
    public interface IAcademicTermRepository
    {
        Task<AcademicTerm> AddAsync(AcademicTerm entity);
        Task<AcademicTerm> UpdateAsync(AcademicTerm entity);
        Task<bool> DeleteAsync(int id);
        Task<AcademicTerm> GetByIdAsync(int id);
        Task<AcademicTerm> GetByAcademicYearIdAsync(int id);
        Task<List<AcademicTerm>> GetAllAsync(int schoolId,int academicYearId);
        Task<bool> ExistsAsync(int schoolId, int academicYearId);
        Task<bool> ExistsAsync(int schoolId, int academicYearId, int? excludeId = null);
        Task<bool> ExistsByNameWithYearAsync(string termName, int schoolId, int academicYearId);
        Task<bool> ExistsByNameAsync(string termName, int schoolId, int academicYearId, int excludeId);
        Task<bool> ExistsOverlappingTermAsync(int schoolId, int academicYearId, DateOnly startDate, DateOnly endDate);
        Task<bool> HasTermsAsync(int academicYearId);

    }
}
