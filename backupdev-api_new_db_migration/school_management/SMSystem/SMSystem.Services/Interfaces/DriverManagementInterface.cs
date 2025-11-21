using SMSystem.Entity.ModelDTO.BusRouteDTO;
using SMSystem.Entity.ModelDTO.DriverManagementDTO;
using SMSystem.Entity.Models;
using SMSystem.Entity.Models.TransportationModels;
using SMSystem.Entity.Security;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Interfaces
{
    public interface DriverManagementInterface
    {
        Task<List<Applicationuser>> GetAllAsync(int schoolId);
        Task<List<Applicationuser>?> GetdriversbyStatusSchoolId(int schoolId);
        Task<Applicationuser?> GetDriverManagementByIdAsync(string id);
        Task<(Applicationuser driver, string password)> CreateDriverManagementAsync(Applicationuser driverManagement);
        Task<(bool success, string message)> SendWelcomeEmailAsync(Applicationuser driver, School school, string password);
        Task<Applicationuser?> UpdateDriverManagementAsync(string id, Applicationuser updatedDriver);
        Task<Applicationuser?> DeleteDriverManagementAsync(string id);
        Task<List<GetDriverManagementDTO>> SearchDriverAsync(int schoolId, string? Name, string? DriverCode);
        Task<List<DriverBusRouteGetDTO>> GetBusRoutesByDriverIdAsync(string driverId);
        Task<List<StudentDetailsByDriverResponseDto>> GetStudentDetailsByDriverIdAsync(string driverId);
        Task<(bool success, string message)> ResetDriverPasswordAsync(DriverResetPasswordDto dto);
        Task<BusRoutes?> GetRouteByDriverIdAsync(string driverId);
        Task<List<Parent>> GetParentsByRouteIdAsync(int routeId);
        Task AddBusDelayAsync(Busdelay delay);
    }
}