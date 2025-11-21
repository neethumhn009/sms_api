using SMSystem.Entity.ModelDTO.stageDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Interfaces
{
    public interface AcademicstageInterface
    {
        Task<StageResponseDTO> AddStageWithClassesAsync(CreatestageDTO dto);
        Task<List<GetStageDTO>> GetAllStagesWithClassesAsync(int schoolId);
        Task<StageResponseDTO> UpdateStageAsync(int schoolId, int Id, UpdateStageDTO dto);

        Task<bool> DeleteStageAsync(int stageId);
        Task<StageResponseDTO> GetStageResponsebyId(int Id);
        Task<byte[]> GenerateAcademicstageExcelAsync(int schoolId);
        Task<byte[]> GenerateStageImportTemplateAsync(int schoolId);
    }

}
