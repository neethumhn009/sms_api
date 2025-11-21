using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SMSystem.Entity.Common;
using SMSystem.Entity.ModelDTO.LiveTrackingDTO;
using SMSystem.Services.Interfaces;

namespace SMSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LiveTrackingController : ControllerBase
    {
        private readonly ILiveTracking _liveTracking;
        public LiveTrackingController(ILiveTracking liveTracking)
        {
            _liveTracking = liveTracking;
        }

        // [HttpGet("get-vehicles-locations/{schoolId:int}")]
        // public async Task<IActionResult> GetVehiclesLocations([FromRoute] int schoolId)
        // {
        //     var result = await _liveTracking.GetAllVehicleLocations(schoolId);
        //     return Ok(result);
        // }

        // [HttpGet("get-selected-vehicles-location/{vehicleId:int}/{schoolId:int}")]
        // public async Task<IActionResult> GetSelectedVehiclesLocation([FromRoute] int vehicleId, [FromRoute] int schoolId)
        // {
        //     try
        //     {
        //         var result = await _liveTracking.GetSelectedVehicleDetailAsync(schoolId, vehicleId);
        //         return Ok(result);
        //     }
        //     catch (Exception ex)
        //     {
        //         return StatusCode(StatusCodes.Status400BadRequest, new { message = ex.Message });
        //     }
        //     finally
        //     {
        //         Ok(new { message = "request failed, try again" });
        //     }
        // }


        [HttpGet("get-vehicles/{schoolId:int}")]
        public async Task<IActionResult> GetVehicles([FromRoute] int schoolId)
        {
            var result = await _liveTracking.GetVehiclesDetailsAsync(schoolId);
            return Ok(result);
        }

        [HttpGet("get-vehicles-with-locations/{schoolId:int}")]
        public async Task<IActionResult> GetVehiclesWithLocation([FromRoute] int schoolId)
        {

            var result = await _liveTracking.GetVehiclesWithLocation(schoolId);
            return Ok(result);
        }

        // [Authorize]
        [HttpGet("get-vehicle-current-location/{busId:int}")]
        public async Task<IActionResult> GetVehicleCurrentLocation([FromRoute] int busId)
        {
            try
            {
                var result = await _liveTracking.GetSelectedVehicleCurrentLocationAsync(busId);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status400BadRequest, new { message = ex.Message });
            }
            finally
            {
                Ok(new { message = "request failed, try again" });
            }
        }

        [HttpGet("get-vehicle-current-location/v2/{busId:int}")]
        [ProducesResponseType(typeof(GetVehicleCurrentLocationResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResult<>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResult<>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResult<>), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetVehicleCurrentLocationV2([FromRoute] int busId, CancellationToken cancellationToken)
        {
            var result = await _liveTracking.GetSelectedVehicleCurrentLocationV2Async(busId, cancellationToken);
            return StatusCode(int.Parse(result.StatusCode), result);
        }

        [HttpGet("get-students-in-vehicle/{busId:int}")]
        public async Task<IActionResult> GetStudentsInVehicle([FromRoute] int busId)
        {
            try
            {
                var result = await _liveTracking.GetStudentsInVehicleAsync(busId);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status400BadRequest, new
                {
                    message = ex.Message
                });
            }
        }

        /// <summary>
        /// Gets students assigned to a vehicle with real-time RFID swipe data from SocketPushEvents
        /// Optimized version with proper error handling, logging, and ApiResult response pattern
        /// </summary>
        /// <param name="busId">Vehicle/Bus ID to get students for</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>List of students with swipe data and current location</returns>
        [HttpGet("get-students-in-vehicle/v2/{busId:int}")]
        [ProducesResponseType(typeof(ApiResult<List<StudentInVehicleDto>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResult<List<StudentInVehicleDto>>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResult<List<StudentInVehicleDto>>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResult<List<StudentInVehicleDto>>), StatusCodes.Status499ClientClosedRequest)]
        [ProducesResponseType(typeof(ApiResult<List<StudentInVehicleDto>>), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetStudentsInVehicleV2Async([FromRoute] int busId, CancellationToken cancellationToken)
        {
            var result = await _liveTracking.GetStudentsInVehicleV2Async(busId, cancellationToken);
            return StatusCode(int.Parse(result.StatusCode), result);
        }

        /// <summary>
        /// Gets current location of a vehicle with optimized caching and real-time GPS data
        /// Uses SocketPushEvents for real-time tracking data with comprehensive error handling
        /// </summary>
        /// <param name="vehicleId">Vehicle ID to get location for</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>Vehicle current location with GPS coordinates and timestamp</returns>
        [HttpGet("get-vehicle-location/v2/{vehicleId:int}")]
        [ProducesResponseType(typeof(ApiResult<GetVehicleCurrentLocationResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResult<GetVehicleCurrentLocationResponse>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResult<GetVehicleCurrentLocationResponse>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResult<GetVehicleCurrentLocationResponse>), StatusCodes.Status422UnprocessableEntity)]
        [ProducesResponseType(typeof(ApiResult<GetVehicleCurrentLocationResponse>), StatusCodes.Status499ClientClosedRequest)]
        [ProducesResponseType(typeof(ApiResult<GetVehicleCurrentLocationResponse>), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetVehicleLocationV2Async([FromRoute] int vehicleId, CancellationToken cancellationToken)
        {
            var result = await _liveTracking.GetSelectedVehicleCurrentLocationV2Async(vehicleId, cancellationToken);
            return StatusCode(int.Parse(result.StatusCode), result);
        }

        [HttpGet("get-vehicle-route-summary/{busId:int}")]
        public async Task<IActionResult> GetVehicleRouteSummary([FromRoute] int busId)
        {
            try
            {
                var result = await _liveTracking.GetVehicleRoutesAsync(busId);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status400BadRequest, new
                {
                    message = ex.Message
                });
            }
        }

        [HttpGet("get-vehicle-staff-info/{busId:int}")]
        public async Task<IActionResult> GetVehicleStaffInfo([FromRoute] int busId)
        {
            try
            {
                var result = await _liveTracking.GetVehicleStaffAsync(busId);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status400BadRequest, new
                {
                    message = ex.Message
                });
            }
        }
    }
}
