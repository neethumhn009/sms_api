using SMSystem.Entity.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Interfaces
{
    public interface IExtraCurricular
    {
        Task<List<ExtraCurricular>> GetAllAsync(int schoolId);
        Task<ExtraCurricular?> GetExtraCurricularByIdAsync(int Id);
        Task<ExtraCurricular> CreateExtraCurricular(ExtraCurricular extraCurricular);
        Task<ExtraCurricular?> UpdateExtraCurricularAsync(int Id, ExtraCurricular extraCurricular);
        Task<ExtraCurricular?> DeleteExtraCurricularByIdAsync(int Id);

    }
}
