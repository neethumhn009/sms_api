using SMSystem.Entity.ModelDTO.SpcCompetencyGradeDTO;
using SMSystem.Entity.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Interfaces
{
    public interface ISpcCompetencyGradeInterface
    {
        Task<List<SpcCompetencyGrade>> CreateGradesAsync(List<SpcCompetencyGrade> entities);
        Task<List<SpcCompetencyGrade>> GetAllGradesAsync(int? templateId);
        Task<SpcCompetencyGrade?> GetByIdAsync(int id);
        Task<SpcCompetencyGrade> UpdateGradeAsync(UpdateSpcCompetencyGradeDto dto);
        Task<bool> DeleteGradeAsync(int id);


    }
}
