using SMSystem.Entity.ModelDTO.StudentTransportationDTO;
using SMSystem.Entity.Models;

namespace SMSystem.Services.Interfaces
{
    public interface IStudentTransportAllocation
    {
        Task<StudentTransportAllocation?> AssignStudentToBusAsync(int studentId, StudentTransportAllocation studentTransportAllocation, string rfidNumber, int schoolId);
        Task<StudentTransportAllocation?> GetStudentTransportDetails(int studentId, int allocationId);
        Task<StudentTransportAllocation?> UpdateStudentTransportAllocationAsync(int AllocationId, StudentTransportAllocation studentTransportAllocation, string rfidNumber, int schoolId);
        Task<StudentTransportAllocation?> GetStudentTransportDetailsByStudentId(int studentId);
        Task<string?> DeleteStudentTransportAllocationAsync(int AllocationId);
        Task<List<Student>> ListStudentNeedsTransportationAsync(int SchoolId);
        Task<IEnumerable<Student>> SearchAllocationsAsync(StudentTransportAllocationFilterDto searchDto);
        //Task<UpdateStudentTransportResponseDTO?> AssignedOrUpdatePickupPointAsync(UpdateStudentTransportDTO updateDto);
        Task<RouteDTO?> GetRouteByBoardingPointIdAsync(int boardingPointId);
        Task<PickDTO?> GetpickuppointIdAsync(int routeId);




    }
}
