using SMSystem.Entity.ModelDTO.StudentFeeFineDTO;
using SMSystem.Entity.Models.FeeManagementModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Interfaces
{
    public interface IStudentFeeFineRepository
    {
        Task<StudentFeeFine> AddAsync(StudentFeeFine entity);
        Task<IEnumerable<StudentFeeFine>> GetAllAsync(StudentFeeFineFilterDto filter);
        Task<StudentFeeFine?> GetByIdAsync(int id);
        Task<bool> UpdateAsync(StudentFeeFine entity);
        Task<bool> DeleteAsync(int id);
        Task<IEnumerable<StudentFeeFine>> GetByAcademicYearAndIdsAsync(int academicYearId, List<int> fineIds);
        Task AddRangeAsync(IEnumerable<StudentFeeFine> entities);
    }
}
