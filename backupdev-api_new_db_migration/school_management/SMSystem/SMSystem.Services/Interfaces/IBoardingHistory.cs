using SMSystem.Entity.ModelDTO.BoardingHistoryDTO;
using SMSystem.Entity.Models.Shared;

namespace SMSystem.Services.Interfaces;

public interface IBoardingHistory
{

    Task<ApiResponse> GetAllBoardingHistoryAsync(int schoolId, int pageIndex, int pageSize);
    Task<ApiResponse?> GetStudentBoardingistoryAsync(int studentId, int schoolId, int pageIndex, int pageSize);
    Task<ApiResponse?> FilterStudentsBoardingHistoryAsync(string? name, string? className, string? DivisionName,
        DateTime? travelDate, TimeSpan? checkTime, TimeSpan? checkOutTime,
        string? boardingPoint1, string? boardingPoint2,
        string? routeCode, string? fleetCode, int schoolId, int pageIndex, int pageSize);


}

