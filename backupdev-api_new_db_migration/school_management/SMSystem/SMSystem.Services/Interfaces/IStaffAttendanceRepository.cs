
using SMSystem.Entity.Common;
using SMSystem.Entity.ModelDTO.StaffAttendanceDTO;

namespace SMSystem.Services.Interfaces
{
    public interface IStaffAttendanceRepository
    {
        Task<ApiResult<List<StaffAttendanceResponse>>> GetAllStaffAttendanceAsync(
            int schoolId,
            StaffAttendanceQuery query,
            CancellationToken cancellationToken);

        Task<ApiResult<StaffAttendanceResponse>> GetStaffAttendanceByIdAsync(
            int schoolId,
            string userId,
            DateTime date,
            CancellationToken cancellationToken);

        Task<ApiResult<string>> BulkMarkStaffAttendanceAsync(
            int schoolId,
            List<CreateStaffAttendanceRequest> requests,
            CancellationToken cancellationToken);

        Task<ApiResult<string>> EditStaffAttendanceAsync(int schoolId, CreateStaffAttendanceRequest request, CancellationToken cancellationToken);
    }
}