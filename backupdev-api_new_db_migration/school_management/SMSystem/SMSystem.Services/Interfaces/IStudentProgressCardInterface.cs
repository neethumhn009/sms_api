using SMSystem.Entity.ModelDTO.StudentProgressCardDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Interfaces
{
    public interface IStudentProgressCardInterface
    {
        Task<List<StudentProgressDto>> GetCombinedProgressBySchoolIdAsync(int schoolId, StudentProgressQueryDto query);
        Task<List<CognitiveProgressResponseDto>> GetSchoolCognitiveProgressAsync(int schoolId, int? classId = null);
        Task<List<CompetencyProgressResponseDto>> GetSchoolCompetencyProgressAsync(int schoolId, int? classId = null);




    }
}
