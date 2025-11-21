using SMSystem.Entity.ModelDTO.SpcResultCompetencyDTO;
using SMSystem.Entity.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Interfaces
{
    public interface ISpcResultCompetencyInterface
    {
        Task<SpcStudentProgressResultCompetency> CreateResultAsync(SpcStudentProgressResultCompetency entity);
        Task<List<SpcStudentProgressResultCompetency>> GetResultsAsync(int studentId, int academicyearId);
        Task<SpcStudentProgressResultCompetency?> UpdateResultAsync(UpdateSpcResultCompetencyDto dto);
        Task<bool> DeleteResultAsync(int id);
        Task<bool> ExistsAsync(int studentId, int yearId);

    }
}
