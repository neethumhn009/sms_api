using Microsoft.AspNetCore.Mvc;
using SMSystem.Services.Interfaces;

namespace SMSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GPSController : ControllerBase
    {
        private readonly IGPS _gpsInterface;
        public GPSController(IGPS gpsInterface)
        {
            _gpsInterface = gpsInterface;
        }


        [HttpGet("get-bus-current-location-of-student/{studentId:int}")]
        public async Task<IActionResult> GetCurrentBusLocationByStudent([FromRoute] int studentId)
        {
            try
            {
                var result = await _gpsInterface.GetCurrentBusLocationByStudentAsync(studentId);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status400BadRequest, new { message = ex.Message });
            }
        }

        [HttpGet("get-latest-gps-data")]
        public async Task<IActionResult> GetLatestGps()
        {
            try
            {
                var result = await _gpsInterface.GetLatestGpsAsync();
                if (result == null)
                    return NotFound(new { message = "No data found" });

                var response = new
                {
                    deviceIMIENumber = result.DeviceIMIENumber,
                    rfidNumber = result.RFIDNumber,
                    isSwiped = result.IsSwiped,
                    latitude = result.Latitude,
                    longitude = result.Longitude,
                    activityStatus = result.ActivityStatus,
                    timestamp = result.Timestamp,
                    localTime = result.LocalTime,
                };
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status400BadRequest, new { message = ex.Message });
            }
        }

        [HttpGet("get-swiped-gps-data")]
        public async Task<IActionResult> GetSwipedData()
        {

            var result = await _gpsInterface.GetSwipedGpsDataAsync();
        
            return Ok(result);
        }
    }
}
