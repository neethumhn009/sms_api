using SMSystem.Entity.ModelDTO.BusJourneyConfigDto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Interfaces
{
    public interface TransportAttendanceTrackerInterface
    {
        Task<AttendanceStatusResponseDto> GetAttendanceStatusAsync(string rfid, DateTime date);
        Task<List<BulkAttendanceStatusDto>> GetAllAttendanceStatusForDateAsync(DateTime date);
        Task<List<AttendanceResponseDto>> GetAttendanceByVehicleAsync(int vehicleId, DateTime date);
        Task<List<AttendanceStatusResponseDto>> GetAttendanceByVehicleMonthAsync(int vehicleId, int month, int year);
        Task<List<AttendanceStatusResponseDto>> GetFilteredAttendanceByVehicleMonthAsync(
    int vehicleId, int? month, int? year, int? classId, int? divisionId);
    }
}
