using SMSystem.Entity.ModelDTO.TransportationAdminDTO;
using SMSystem.Entity.Models.Shared;
using SMSystem.Entity.Models.TransportationModels;

namespace SMSystem.Services.Interfaces
{
    public interface ITransportAdmin
    {
        Task<int> TransportStudentAsync(int schoolId);
        Task<int> TransportStudentBoysAsync(int schoolId);
        Task<int> TransportStudentGirlsAsync(int schoolId);
        Task<int> TransportTodayPresentStudentsAsync(int schoolId);
        Task<int> TransportPresentDriversCountAsync(int schoolId);
        Task<int> TransportPresentActiveDriversCountAsync(int schoolId);
        Task<int> TransportPresentInActiveDriversCountAsync(int schoolId);
        Task<int> TransportPresentCaretakersCountAsync(int schoolId);
        Task<int> TransportPresentActiveCaretakersCountAsync(int schoolId);
        Task<int> TransportPresentInActiveCaretakersCountAsync(int schoolId);
        Task<int> TransportVehicleAsync(int schoolId);
        Task<int> TransportActiveVehicleAsync(int schoolId);
        Task<int> TransportInActiveVehicleAsync(int schoolId);
        Task<int> TransportDriversAsync(int schoolId);
        Task<int> TransportRouteAsync(int schoolId);
        Task<ApiResponse> TransportWeekDaysPresentStudentsAsync(int schoolId, int selectedTrip);
        Task<TransportAdmin> RegisterTransportationAdminAsync(RegisterTranspotationAdminDto modelDto);
        Task<ApiResponse> TransportRouteOccupancyAsync(int schoolId);
    }
}
