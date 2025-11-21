using SMSystem.Entity.Common;
using SMSystem.Entity.ModelDTO.ReportingManagerDTO;
using SMSystem.Entity.Models;
using SMSystem.Entity.Models.Shared;

namespace SMSystem.Services.Interfaces
{
    public interface IReportingManagerRepository
    {
        Task<ReportingManager> AddAsync(ReportingManager reportingManager, CancellationToken cancellationToken = default);
        // IReportingManagerRepository
        Task<ApiResult<IEnumerable<ReportingManagerDto>>> GetByEmployeeIdAsync(
            Guid employeeId, CancellationToken cancellationToken = default);
        Task<IEnumerable<ReportingManager>> GetByManagerIdAsync(Guid managerId, CancellationToken cancellationToken = default);
        Task<IEnumerable<ReportingManager>> GetDirectReportsAsync(Guid managerId, CancellationToken ct = default);

        Task<IReadOnlyList<ReportingManager>> AddBulkAsync(IEnumerable<ReportingManager> entities, CancellationToken ct = default); // NEW

        Task<ReportingManager?> UpdateAsync(int id, Guid newManagerId, ManagerType newManagerType, Guid adminId, CancellationToken ct = default);
        Task<ReportingManager?> UpdateByEmployeeIdAsync(Guid employeeId, Guid newManagerId, ManagerType newManagerType, Guid adminId, CancellationToken ct = default);

        Task<ApiResult<bool>> DeleteAsync(int id, CancellationToken cancellationToken = default);
    }
}