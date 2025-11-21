using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.ModelDTO.BusRouteDTO;
using SMSystem.Entity.Models;
using SMSystem.Entity.Models.Shared;
using SMSystem.Services.Interfaces;
using SMSystem.Services.Mappers;

namespace SMSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BusRouteController : ControllerBase
    {
        private readonly IBusRouteInterface _repository;
        private readonly ApplicationDbContext _context;

        public BusRouteController(IBusRouteInterface repository, ApplicationDbContext context)
        {
            _repository = repository;
            _context = context;
        }

        [HttpGet("get-all-routes/{schoolId}")]
        public async Task<ActionResult<IEnumerable<BusRouteGetDTO>>> GetAllBusRoutes(int schoolId)
        {
            try
            {
                var routes = await _repository.GetBusRoutesBySchoolIdAsync(schoolId);

                if (routes == null || !routes.Any())
                {
                    return NotFound(new { Message = $"No routes found for school ID {schoolId}." });
                }

                // Corrected: Loop through each route to convert them to DTOs
                var result = routes.Select(route => route.ToGetBusRouteDTO()).ToList();

                // Return the result as OK
                return Ok(result);
            }
            catch (Exception ex)
            {
                // Optionally log the exception here
                return StatusCode(500, new { message = ex.Message });
            }
        }

        [HttpGet("get-routes/{routeId}")]
        public async Task<IActionResult> GetBusRoute(int routeId)
        {
            try
            {
                var busRoute = await _repository.GetBusRouteByIdAsync(routeId);
                if (busRoute == null)
                {
                    return NotFound(new { Message = $"No bus route found with ID {routeId}." });
                }

                var busRouteDTO = busRoute.ToGetBusRouteDTO();
                return Ok(busRouteDTO);
            }
            catch (Exception ex)
            {
                // Log the exception details if needed (ex.Message or ex.StackTrace)
                return StatusCode(500, new { Message = ex.Message });
            }
        }

        [HttpPost("add-routes")]
        public async Task<ActionResult<BusRouteGetDTO>> CreateBusRoute([FromBody] BusRouteCreateDTO busRouteDTO)
        {
            if (busRouteDTO == null)
            {
                return BadRequest(new { Message = "Bus route data is required." });
            }

            try
            {
                // Convert DTO to entity model
                var busRoute = busRouteDTO.ToCreateBusRouteDTO();

                // Create bus route asynchronously
                var createdRoute = await _repository.CreateBusRouteAsync(busRoute);

                // Check if creation was successful
                if (createdRoute == null)
                {
                    return BadRequest(new { Message = "Creation failed; please check the input data." });
                }

                // Convert the created entity back to DTO
                var busRouteGetDTO = createdRoute.ToGetBusRouteDTO();

                // Return the created resource with a status of 201 Created
                return CreatedAtAction(nameof(GetBusRoute), new { routeId = createdRoute.RouteId }, busRouteGetDTO);
            }
            catch (Exception ex)
            {
                // Log the exception details (ex) here for debugging
                return StatusCode(500, new { message = ex.Message });
            }
        }

        [HttpPut("update-routes/{routeId:int}")]
        public async Task<ActionResult> UpdateBusRoute([FromRoute] int routeId, [FromBody] BusRouteCreateDTO busRouteDTO)
        {
            try
            {
                // No need to check routeId against RouteId in busRouteDTO

                var busRoute = busRouteDTO.ToUpdateBusRouteDTO(routeId);
                var updatedRoute = await _repository.UpdateBusRouteAsync(routeId, busRoute);

                if (updatedRoute == null)
                    return NotFound(new { Message = $"No bus route found with ID {routeId}." });

                var resultDTO = updatedRoute.ToGetBusRouteDTO();
                return Ok(resultDTO);
            }
            catch (KeyNotFoundException knfEx)
            {
                return NotFound(new { Message = knfEx.Message });
            }
            catch (DbUpdateException dbEx)
            {
                // Log dbEx if necessary
                return StatusCode(500, new { Message = "A database error occurred while updating the bus route.", Detail = dbEx.Message });
            }
            catch (Exception ex)
            {
                // Log ex if necessary
                return StatusCode(500, new { Message = "An unexpected error occurred while updating the bus route.", Detail = ex.Message });
            }
        }

        [HttpDelete("delete-route/{routeId:int}")]
        public async Task<ActionResult> DeleteBusRoute([FromRoute] int routeId)
        {
            try
            {
                var result = await _repository.DeleteBusRouteAsync(routeId);
                if (!result) return NotFound(new { Message = $"No bus route found with ID {routeId}." });

                return Ok(new { message = "Route deleted!" });
            }
            catch (Exception)
            {
                return StatusCode(500, new { Message = "An unexpected error occurred while deleting the bus route." });
            }
        }
        [HttpGet("search-routes")]
        public async Task<ActionResult<List<BusRouteGetDTO>>> SearchBusRoutesAsync(
            [FromQuery] int schoolId,
            [FromQuery] string driverId,
            [FromQuery] int busId,
            [FromQuery] int busRouteId,
            [FromQuery] string? routeName = null,  // make it optional
            [FromQuery] string? routeTimes = null,  // make it optional
            [FromQuery] bool ascending = true,
            [FromQuery] string sortBy = "RouteId")
        {
            // Validate input (optional but recommended)
                if (schoolId < 0)
            {
                return BadRequest("School ID must be non-negative.");
            }

            try
            {
                var busRoutes = await _repository.SearchBusRoutesAsync(
                    schoolId,
                    driverId,
                    busId,
                    busRouteId,
                    routeName,
                    routeTimes,
                    ascending,
                    sortBy);
                return Ok(busRoutes);
            }
            catch (System.Exception ex)
            {
                // Log the exception (e.g., using a logging framework)
                return StatusCode(500, "Internal server error: " + ex.Message);
            }
        }

        [HttpGet("Assignbusdetails/{busId}")]
        public async Task<IActionResult> GetBusFleetDetails(int busId)
        {
            var result = await _repository.GetBusFleetDetailsAsync(busId);
            if (result == null)
                return NotFound(new { message = "Bus details not found for the given ID" });

            return Ok(result);
        }

        [HttpGet("get-vehicle-with-assign-details/{schoolId:int}")]
        public async Task<IActionResult> GetVehiclesWithDriverAndCaretaker([FromRoute] int schoolId)
        {
            var result = await _repository.GetVehicleWithDriverAndCaretakerAsync(schoolId);

            // Fix: Check for an empty list instead of null
            if (result == null || !result.Any())
                return NotFound(new { message = "No vehicles found for the given school ID" });

            var response = result.Select(v => new
            {
                Id = v.Id,
                SchoolId = v.schoolId,
                VehicleCode = v.vehicleNumber,
                VehicleType = v.type,
                VehicleRegistrationNumber = v.registrationNumber,
                VehicleModel = v.VehicleModel ?? "N/A",
                VehicleMake = v.VehicleMake ?? "N/A",
                SeatCapacity = v.seatcapacity,
                Status = v.Status,
                DriverId = v.AssignBuses.FirstOrDefault()?.DriverId ,
                DriverName = $"{v.AssignBuses?.FirstOrDefault()?.Driver.FirstName ?? "N/A"} " +
                             $"{(string.IsNullOrEmpty(v.AssignBuses?.FirstOrDefault()?.Driver.MiddleName) ? "" : v.AssignBuses?.FirstOrDefault()?.Driver.MiddleName + " ")}" +
                             $"{v.AssignBuses?.FirstOrDefault()?.Driver.LastName ?? "N/A"}",
                CaretakerId = v.AssignBuses?.FirstOrDefault()?.Caretaker.Id,
                CaretakerName = $"{v.AssignBuses?.FirstOrDefault()?.Caretaker.FirstName ?? "N/A"} " +
                                $"{(string.IsNullOrEmpty(v.AssignBuses?.FirstOrDefault()?.Caretaker.FirstName) ? "" : v.AssignBuses?.FirstOrDefault()?.Caretaker.MiddleName + " ")}" +
                                $"{v.AssignBuses?.FirstOrDefault()?.Caretaker.LastName ?? "N/A"}",
            });

            return Ok(response);
        }

    }
}

