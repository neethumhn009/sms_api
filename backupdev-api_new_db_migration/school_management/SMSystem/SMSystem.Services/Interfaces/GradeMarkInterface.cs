using SMSystem.Entity.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Interfaces
{
    public interface GradeMarkInterface
    {
        Task<List<GradeMark>> GetAllAsync(int schoolId);
        Task<GradeMark?> GetGradeMarkByIdAsync(int id);

        Task<GradeMark> CreateGradeMarkAsync(GradeMark _grademark);

        Task<GradeMark?> UpdateGradeMarkAsync(int id, GradeMark _grademark);

        Task<GradeMark?> DeleteGradeMarkAsync(int id);
        Task<byte[]> GenerategrademarkExcelAsync(int schoolId);
    }
}
