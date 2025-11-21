using SMSystem.Entity.ModelDTO.TransportAttendanceDTO;
using SMSystem.Entity.Models;

namespace SMSystem.Services.Interfaces
{
    public interface TransportAttendanceInterface
    {
        Task<List<TransportAttendance>> GetTransportAttendanceAsync();
        Task<TransportAttendance?> GetTransportAttendanceByIdAsync(int attendanceId);
        Task<TransportAttendance> CreateTransportAttendanceAsync(TransportAttendance attendance);
        Task<TransportAttendance> UpdateTransportAttendanceAsync(int attendanceid, TransportAttendance attendance);
        Task<TransportAttendance?> DeleteTransportAttendanceAsync(int Id);
        Task<bool> IsDuplicateAttendanceAsync(DateOnly attendancedate, int studentid, int classid, int divisionid, int BusId, int RouteId, int PickupId, int currentId);
        Task<List<TransportAttendance>> GetFilteredAttendanceAsync(
    int? classId, int? divisionId, DateTime? date, string? vehicleNumber);
    }
}
