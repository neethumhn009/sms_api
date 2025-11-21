using SMSystem.Entity.ModelDTO.stageDTO;
using SMSystem.Entity.ModelDTO.StreamDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Interfaces
{
    public interface SchoolstreamInterface
    {
        Task<GetStreamDTO> AddstreamAsync(CreatestreamDTO dto);
        Task<List<GetStreamresponseDTO>> GetAllStreamsAsync(int schoolId);
        Task<GetStreamresponseDTO> GetStreambyId(int Id);
        Task<GetStreamDTO> UpdateStreamAsync(int schoolId, int Id, UpdateStreamDTO dto);
        Task<bool> DeleteStageAsync(int Id);
        Task<byte[]> GeneratestreamExcelAsync(int schoolId);
        Task<List<GetStreamresponseDTO>> GetStreamsByAcademicStageAsync(int academicStageId, int schoolId);
    }
}
