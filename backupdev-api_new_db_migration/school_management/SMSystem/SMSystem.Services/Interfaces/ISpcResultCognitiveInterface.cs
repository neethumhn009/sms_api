using SMSystem.Entity.ModelDTO.SpcResultCognitiveDTO;
using SMSystem.Entity.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Interfaces
{
    public interface ISpcResultCognitiveInterface
    {
        Task<SpcStudentProgressResultCognitive> CreateResultAsync(SpcStudentProgressResultCognitive entity);
        Task<List<SpcStudentProgressResultCognitive>> GetResultsAsync(int studentId, int academicYearId);
        Task<SpcStudentProgressResultCognitive?> UpdateResultAsync(UpdateSpcResultCognitiveDto dto);
        Task<bool> DeleteResultAsync(int id);
        Task<bool> ExistsAsync(int studentId, int yearId);
    }
}
