using SMSystem.Entity.ModelDTO.SpcPerformanceLevelDTO;
using SMSystem.Entity.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Interfaces
{
    public interface ISpcPerformanceLevelInterface
    {
        Task<List<SpcCognitivePerformanceLevel>> CreatePerformanceLevelsAsync(List<SpcCognitivePerformanceLevel> entities);
        Task<List<SpcCognitivePerformanceLevel>> GetAllPerformanceLevelsAsync(int? templateId);
        Task<SpcCognitivePerformanceLevel> UpdatePerformanceLevelAsync(UpdateSpcCognitivePerformanceLevelDto dto);
        Task<bool> DeleteAsync(int id);
        Task<SpcCognitivePerformanceLevel?> GetByIdAsync(int id);

    }
}
