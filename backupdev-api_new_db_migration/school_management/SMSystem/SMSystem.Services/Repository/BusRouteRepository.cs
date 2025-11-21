using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.ModelDTO.BusRouteDTO;
using SMSystem.Entity.Models;
using SMSystem.Services.Interfaces;

namespace SMSystem.Services.Repository
{
    public class BusRouteRepository : IBusRouteInterface
    {
        private readonly ApplicationDbContext _context;
        private readonly VehiclesInterface _vehiclesInterface;
        private readonly DriverManagementInterface _driverInterface;
        private readonly ISchool _schoolinerface;

        public BusRouteRepository(ApplicationDbContext context, VehiclesInterface vehiclesInterface, DriverManagementInterface driverInterface, ISchool schoolinerface)
        {
            _context = context;
            _vehiclesInterface = vehiclesInterface;
            _driverInterface = driverInterface;
            _schoolinerface = schoolinerface;

        }


        public async Task<IEnumerable<BusRoutes>> GetBusRoutesBySchoolIdAsync(int schoolId)
        {
            return await _context.BusRoutes
                .Include(br => br.Driver)
                .Include(br => br.Caretaker)
                .Include(br => br.VehicleManagement) // Assuming this is a collection; remove ThenInclude unless needed for a specific navigation.
                .Include(br => br.School)
                .Where(br => br.schoolId == schoolId) // Corrected property name to PascalCase
                .ToListAsync();
        }


        public async Task<BusRoutes?> GetBusRouteByIdAsync(int routeId)
        {

            return await _context.BusRoutes
                .Include(route => route.Driver)
                .Include(br => br.Caretaker)
                .Include(route => route.VehicleManagement) // Ensure this includes the necessary vehicles
                .Include(route => route.School)
                .FirstOrDefaultAsync(route => route.RouteId == routeId);
        }


        public async Task<List<int>> GetVehicleIdsByBusIdAsync(int busId)
        {
            // Fetch the vehicle by BusId
            var vehicle = await _vehiclesInterface.GetVehicleByIdAsync(busId);

            // Check if the fetched vehicle is null
            if (vehicle == null)
            {
                return new List<int>();
            }

            // If you can access vehicleId directly from the VehicleManagement instance:
            int vehicleId = vehicle.Id; // Assuming Id is the unique identifier for the vehicle
            return vehicleId != 0 ? new List<int> { vehicleId } : new List<int>();
        }

        public async Task<List<string>> GetVehicleNumbersByBusIdAsync(int busId)
        {
            // Fetch the vehicle by BusId
            var vehicle = await _vehiclesInterface.GetVehicleByIdAsync(busId);
            // Check if the fetched vehicle is null
            if (vehicle == null)
            {
                return new List<string>();
            }
            // If you can access vehicleNumber directly from the VehicleManagement instance:
            var vehicleNumber = vehicle.vehicleNumber;
            return vehicleNumber != null ? new List<string> { vehicleNumber } : new List<string>();
        }




        public async Task<BusRoutes?> CreateBusRouteAsync(BusRoutes busRoute)
        {

            var school = await _schoolinerface.GetSchoolDetails(busRoute.schoolId);
            if (school == null)
            {
                throw new Exception("school details not found");
            }

            // Check if the route number already exists
            if (await RouteNumberExistsAsync(busRoute.RouteNo))
            {
                throw new Exception($"Route number {busRoute.RouteNo} already exists.");
            }

            // Validate the vehicle ID
            var vehicle = await _vehiclesInterface.GetVehicleByIdAsync(busRoute.VehicleId);
            if (vehicle == null)
            {
                throw new Exception($"vehicle details not found");
            }


            // Validate the driver ID
            var driver = await _driverInterface.GetDriverManagementByIdAsync(busRoute.DriverId);
            if (driver == null)
            {
                throw new Exception($"driver details not found");
            }
            bool isVehicleAssigned = await _context.BusRoutes.AnyAsync(br => br.VehicleId == busRoute.VehicleId);
            if (isVehicleAssigned)
            {
                throw new KeyNotFoundException($"The bus is already assigned to another route. A bus can only be assigned to one route.");
            }


            // Check how many times the driver has been assigned to routes
            int driverAssignmentCount = await _context.BusRoutes.CountAsync(br => br.DriverId == busRoute.DriverId);
            if (driverAssignmentCount >= 2)
            {
                var assignedRoutes = await _context.BusRoutes
                    .Where(br => br.DriverId == busRoute.DriverId)
                    .Select(br => new { br.RouteNo, br.RouteName, br.VehicleId })
                    .ToListAsync();

                // Create a detailed message about the driver's assignments
                var routeDetails = string.Join(", ", assignedRoutes.Select(r => $"Route No: {r.RouteNo} (Vehicle ID: {r.VehicleId}, Route Name: {r.RouteName})"));

                throw new InvalidOperationException(
                    $"Alert: DriverId {busRoute.DriverId} has already been assigned to {driverAssignmentCount} Routes. " +
                    $"Current busId: {busRoute.VehicleId}, Vehicle Number: {vehicle.vehicleNumber}. " +
                    $"Cannot assign more than 2 routes. Assigned routes: {routeDetails}."
                );
            }

            var caretaker = await _context.Users.FindAsync(busRoute.CaretakerId);
            if (caretaker == null)
            {
                throw new Exception($"caretaker details not found");
            }

            // Set default values for new fields
            busRoute.TotalAssignedStudents = busRoute.TotalAssignedStudents; // Initially, no students are assigned
            busRoute.RemainingCapacity = busRoute.RemainingCapacity;
            // Add the bus route to the context and save changes
            await _context.BusRoutes.AddAsync(busRoute);
            await _context.SaveChangesAsync();

            // Return the saved busRoute object with all relevant data
            return await _context.BusRoutes
                .Include(route => route.Driver)
                .Include(br => br.Caretaker)
                .Include(route => route.VehicleManagement)
                .Include(route => route.School)
                .FirstOrDefaultAsync(route => route.RouteId == busRoute.RouteId);
        }


        public async Task<bool> RouteNumberExistsAsync(string routeNo)
        {
            return await _context.BusRoutes.AnyAsync(br => br.RouteNo == routeNo);
        }


        public async Task<BusRoutes> UpdateBusRouteAsync(int routeId, BusRoutes busRoute)
        {
            if (busRoute == null)
            {
                throw new ArgumentNullException(nameof(busRoute), "Bus route data cannot be null.");
            }

            // Retrieve the existing bus route with all necessary related data
            var existingRoute = await _context.BusRoutes
                .Include(br => br.VehicleManagement)
                .Include(br => br.Caretaker)
                .Include(br => br.Driver)
                .Include(br => br.School)
                .FirstOrDefaultAsync(br => br.RouteId == routeId);

            // Validate that the route exists
            if (existingRoute == null)
            {
                throw new KeyNotFoundException($"Bus route with ID {routeId} not found.");
            }

            // Ensure the new RouteNo is unique for other routes
            bool routeNoExists = await _context.BusRoutes
                .AnyAsync(br => br.RouteNo == busRoute.RouteNo && br.RouteId != routeId);
            if (routeNoExists)
            {
                throw new InvalidOperationException($"The RouteNo '{busRoute.RouteNo}' already exists for another bus route.");
            }

            // Validate vehicle and driver existence and assignments
            var vehicle = await _vehiclesInterface.GetVehicleByIdAsync(busRoute.VehicleId);
            if (vehicle == null)
            {
                throw new ArgumentException($"Invalid VehicleId: No vehicle found for VehicleId: {busRoute.VehicleId}.", nameof(busRoute.VehicleId));
            }

            var driver = await _driverInterface.GetDriverManagementByIdAsync(busRoute.DriverId);
            if (driver == null)
            {
                throw new ArgumentException($"Invalid DriverId: No driver found for DriverId: {busRoute.DriverId}.", nameof(busRoute.DriverId));
            }

            // Ensure the driver is not over-assigned
            int driverAssignmentCount = await _context.BusRoutes
                .CountAsync(br => br.DriverId == busRoute.DriverId && br.RouteId != routeId);
            if (driverAssignmentCount >= 2)
            {
                throw new InvalidOperationException(
                    $"DriverId {busRoute.DriverId} has already been assigned to {driverAssignmentCount} routes. " +
                    "A driver cannot be assigned to more than 2 routes."
                );
            }

            // Validate school existence
            var school = await _schoolinerface.GetSchoolDetails(busRoute.schoolId);
            if (school == null)
            {
                throw new ArgumentException($"Invalid SchoolId: No school found for SchoolId: {busRoute.schoolId}.", nameof(busRoute.schoolId));
            }

            // Update existing route properties
            existingRoute.RouteNo = busRoute.RouteNo;
            existingRoute.RouteName = busRoute.RouteName;
            existingRoute.DriverId = busRoute.DriverId;
            existingRoute.VehicleId = busRoute.VehicleId;
            existingRoute.CaretakerId = busRoute.CaretakerId;
            existingRoute.RouteTimings = busRoute.RouteTimings;
            existingRoute.schoolId = busRoute.schoolId;
            existingRoute.TotalAssignedStudents = busRoute.TotalAssignedStudents;
            existingRoute.RemainingCapacity = busRoute.RemainingCapacity;

            // Additional updates
            existingRoute.DriverName = $"{driver.FirstName} {driver.LastName}".Trim() ?? "Unknown Driver";
            existingRoute.BusNo = vehicle.vehicleNumber ?? "Unknown Bus No";

            try
            {
                // Save changes to the database
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException ex)
            {
                throw new DbUpdateException("An error occurred while updating the bus route.", ex);
            }

            return existingRoute; // Return the updated route
        }



        public async Task<bool> DeleteBusRouteAsync([FromRoute] int routeId)
        {
            var busRoute = await GetBusRouteByIdAsync(routeId);
            if (busRoute == null) return false;

            _context.BusRoutes.Remove(busRoute);
            await _context.SaveChangesAsync();
            return true;
        }



        public async Task<List<BusRouteGetDTO>> SearchBusRoutesAsync(
            int schoolId,
            string driverId,
            int vehicleId,
            int busRouteId,
            string? routeName = null,
            string? routeTimes = null,
            bool ascending = true,
            string sortBy = "RouteId")
        {
            var busRoutesQuery = _context.BusRoutes
                .Include(route => route.Driver)
                .Include(route => route.School)
                .Include(route => route.VehicleManagement)
                .AsQueryable();
            var busRouteDTOs = new List<BusRouteGetDTO>();

            // Apply filters based on input parameters
            if (schoolId > 0)
            {
                busRoutesQuery = busRoutesQuery.Where(route => route.schoolId == schoolId);
            }

            if (!string.IsNullOrEmpty(driverId))
            {
                busRoutesQuery = busRoutesQuery.Where(route => route.DriverId == driverId);
            }

            if (vehicleId > 0)
            {
                busRoutesQuery = busRoutesQuery.Where(route => route.VehicleManagement != null && route.VehicleManagement.Id == vehicleId);
            }

            if (busRouteId > 0)
            {
                busRoutesQuery = busRoutesQuery.Where(route => route.RouteId == busRouteId);
            }

            if (!string.IsNullOrEmpty(routeName))
            {
                busRoutesQuery = busRoutesQuery.Where(route => route.RouteName == routeName);
            }

            if (!string.IsNullOrEmpty(routeTimes))
            {
                busRoutesQuery = busRoutesQuery.Where(route => route.RouteTimings == routeTimes);
            }

            // Order by specified column
            busRoutesQuery = ascending
                ? busRoutesQuery.OrderBy(route => EF.Property<object>(route, sortBy))
                : busRoutesQuery.OrderByDescending(route => EF.Property<object>(route, sortBy));

            // Retrieve the list of bus routes
            var busRoutes = await busRoutesQuery.ToListAsync();

            // Map to DTOs
            foreach (var route in busRoutes)
            {
                var currentVehicleId = route.VehicleManagement != null ? route.VehicleManagement.Id : 0;

                var vehicleIds = await GetVehicleIdsByBusIdAsync(currentVehicleId);
                var vehicleno = await GetVehicleNumbersByBusIdAsync(currentVehicleId);

                busRouteDTOs.Add(new BusRouteGetDTO
                {
                    RouteId = route.RouteId,
                    RouteNo = route.RouteNo,
                    RouteName = route.RouteName,
                    DriverId = route.DriverId,
                    CaretakerId = route.CaretakerId,
                    CaretakerName = $"{route.Caretaker?.FirstName} {route.Caretaker?.LastName}".Trim() ?? "Unknown",
                    VehicleId = route.VehicleId,
                    DriverName = $"{route.Driver?.FirstName} {route.Driver?.LastName}".Trim() ?? "Unknown",
                    BusNo = vehicleno.FirstOrDefault(),
                    RouteTimings = route.RouteTimings,
                    SchoolId = route.schoolId,
                    SchoolName = route.School?.SchoolName
                });
            }

            return busRouteDTOs;
        }
        public async Task<AssignFleetDetailsDTO?> GetBusFleetDetailsAsync(int busId)
        {
            // Get assigned fleet details (Driver and Caretaker) for the given bus
            var assignFleet = await _context.AssignFleet
                .Include(a => a.Driver)
                .Include(ab => ab.Caretaker)
                .FirstOrDefaultAsync(a => a.BusId == busId);

            // Get bus route details (to find assigned students and capacity)
            var busRoute = await _context.BusRoutes
                .Include(r => r.VehicleManagement)
                .FirstOrDefaultAsync(r => r.VehicleId == busId);

            // Fetch total capacity from VehicleManagement whether or not a route is assigned
            int totalCapacity = busRoute?.VehicleManagement?.seatcapacity ?? 0;

            // If no bus route is assigned, set totalCapacity to the bus's seat capacity directly
            if (busRoute == null)
            {
                totalCapacity = await _context.vehicles
                    .Where(v => v.Id == busId)
                    .Select(v => v.seatcapacity)
                    .FirstOrDefaultAsync();
            }

            // Get total assigned students (ensure it returns 0 if none are assigned)
            int totalAssignedStudents = busRoute != null
                ? await _context.StudentTransportAllocations
                    .Where(s => s.BusRouteId == busRoute.RouteId && s.IsActive)
                    .CountAsync()
                : 0;

            // If no students assigned, remaining capacity should be equal to total capacity
            int remainingCapacity = totalAssignedStudents == 0
                ? totalCapacity  // If no students, the remaining capacity equals total capacity
                : totalCapacity - totalAssignedStudents;

            // If no assigned fleet data (driver/caretaker), return null values
            string? driverName = assignFleet?.Driver != null
                ? $"{assignFleet.Driver.FirstName} {assignFleet.Driver.MiddleName ?? ""} {assignFleet.Driver.LastName ?? ""}".Trim()
                : null;
            string? caretakerName = assignFleet?.Caretaker != null
                ? $"{assignFleet.Driver.FirstName}   {assignFleet.Driver.MiddleName ?? ""} {assignFleet.Driver.LastName ?? ""}".Trim()
                : null;

            // Return the response with all the details (or null where applicable)
            return new AssignFleetDetailsDTO
            {
                BusId = busId,
                DriverId = assignFleet?.DriverId,
                DriverName = driverName,
                CaretakerId = assignFleet?.CaretakerId,
                CaretakerName = caretakerName,
                TotalAssignedStudents = totalAssignedStudents,
                RemainingCapacity = totalAssignedStudents == 0 ? totalCapacity : Math.Max(remainingCapacity, 0)
            };
        }

        public async Task<List<VehicleManagement>> GetVehicleWithDriverAndCaretakerAsync(int schoolId)
        {
            var result = await _context.vehicles
                .Include(v => v.School)
                .Include(v => v.AssignBuses)
                    .ThenInclude(ab => ab.Driver)
                    .Include(v => v.AssignBuses)
                                    .ThenInclude(f => f.Caretaker)
                .Include(v => v.AssignBuses)
                .Where(v => v.schoolId == schoolId
                            && v.Status.ToLower() == "active"
                            && v.AssignBuses.Any(ab => ab.BusId == v.Id && ab.DriverId != null && ab.CaretakerId != null))
                .ToListAsync();

             return result;
        }


    }
}