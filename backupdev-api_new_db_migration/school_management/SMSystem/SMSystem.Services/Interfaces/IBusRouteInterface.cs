using Microsoft.AspNetCore.Mvc;
using SMSystem.Entity.ModelDTO.BusRouteDTO;
using SMSystem.Entity.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Interfaces
{
    public interface IBusRouteInterface
    {
        Task<IEnumerable<BusRoutes>> GetBusRoutesBySchoolIdAsync(int schoolId);
        Task<BusRoutes?> GetBusRouteByIdAsync(int routeId);
        Task<BusRoutes?> CreateBusRouteAsync(BusRoutes busRoute);
        Task<BusRoutes> UpdateBusRouteAsync(int routeId, [FromBody] BusRoutes busRoute);
        Task<bool> DeleteBusRouteAsync(int routeId);
        Task<List<int>> GetVehicleIdsByBusIdAsync(int busId);
        Task<List<string>> GetVehicleNumbersByBusIdAsync(int busId);
        Task<List<BusRouteGetDTO>> SearchBusRoutesAsync(
      int schoolId,
      string driverId,
      int vehicleId,
      int busRouteId,
      string routeName = null,
      string routeTimes = null,
      bool ascending = true,
      string sortBy = "RouteId");
        Task<AssignFleetDetailsDTO?> GetBusFleetDetailsAsync(int busId);

        Task<List<VehicleManagement>?> GetVehicleWithDriverAndCaretakerAsync(int schoolId);

    }
}
