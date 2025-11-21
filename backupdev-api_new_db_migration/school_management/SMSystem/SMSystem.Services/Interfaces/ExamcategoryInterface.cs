using SMSystem.Entity.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Interfaces
{
    public interface ExamcategoryInterface
    {
        Task<ExamCategory> CreateCategoryAsync(ExamCategory _category);
        Task<ExamCategory?> GetCategoryByIdAsync(int id);
        Task<List<ExamCategory>> GetAllAsync(int schoolId);
        Task<ExamCategory?> UpdateexamcategoryAsync(int id, ExamCategory _category);

        Task<ExamCategory?> DeleteCategoryAsync(int id);
    }
}
