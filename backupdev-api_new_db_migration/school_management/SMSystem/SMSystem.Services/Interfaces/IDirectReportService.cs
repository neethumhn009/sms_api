using System;
using SMSystem.Entity.Common;
using SMSystem.Entity.ModelDTO.DirectReportDTO;

namespace SMSystem.Services.Interfaces
{
    public interface IDirectReportService
    {
        Task<ApiResult<IEnumerable<DirectReportDto>>> GetAllAsync();
        Task<ApiResult<IEnumerable<DirectReportDto>>> GetByAdminAsync(Guid adminId);
        Task<ApiResult<IEnumerable<DirectReportDto>>> GetByUserAsync(Guid userId);
        Task<ApiResult<IEnumerable<DirectReportDto>>> GetByManagerAsync(Guid managerId); // Add this method
        Task<ApiResult<DirectReportDto?>> GetByIdAsync(int id);

        Task<ApiResult<DirectReportDto>> CreateAsync(DirectReportCreateDto dto);
        Task<ApiResult<DirectReportDto?>> UpdateAsync(int id, DirectReportUpdateDto dto);
        Task<ApiResult<bool>> DeleteAsync(int id);
    }
}