using Azure;
using Microsoft.AspNetCore.Mvc;
using SMSystem.Entity.ModelDTO.TransportationAdminDTO;
using SMSystem.Entity.Security;
using SMSystem.Services.Interfaces;
using SMSystem.Services.Service.TokenService;

namespace SMSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TransportAdminController : ControllerBase
    {
        private readonly ITransportAdmin _transportAdmin;
        private readonly ITokenService _tokenService;
        public TransportAdminController(ITransportAdmin transportAdmin, ITokenService tokenService)
        {
            _transportAdmin = transportAdmin;
            _tokenService = tokenService;
        }


        // Register Transportation Admin
        [HttpPost("register")]
        public async Task<IActionResult> RegisterTransportationAdmin([FromBody] RegisterTranspotationAdminDto modelDto)
        {


            if (!ModelState.IsValid)
            {
                return BadRequest(new { message = ModelState });
            }
            try
            {

                var result = await _transportAdmin.RegisterTransportationAdminAsync(modelDto);
                if (result == null) return BadRequest(new { message = "Something went wrong, try again" });

                return Ok(result);
            }
            catch (Exception ex)
            {

                return StatusCode(StatusCodes.Status400BadRequest, new { message = ex.Message });
            }
        }



        [HttpGet("get-transport-students/{schoolId:int}")]
        public async Task<IActionResult> GetTransportStudentAysnc([FromRoute] int schoolId)
        {
            var result = await _transportAdmin.TransportStudentAsync(schoolId);

            return Ok(new { studentcount = result });
        }

        [HttpGet("get-transport-vehicle/{schoolId:int}")]
        public async Task<IActionResult> GetTransportVehicleAysnc([FromRoute] int schoolId)
        {
            var result = await _transportAdmin.TransportVehicleAsync(schoolId);

            return Ok(new { vehiclecount = result });
        }

        [HttpGet("get-transport-active-vehicle/{schoolId:int}")]
        public async Task<IActionResult> GetTransportActiveVehicleAysnc([FromRoute] int schoolId)
        {
            var result = await _transportAdmin.TransportActiveVehicleAsync(schoolId);

            return Ok(new { vehiclecount = result });
        }

        [HttpGet("get-transport-inactive-vehicle/{schoolId:int}")]
        public async Task<IActionResult> GetTransportInActiveVehicleAysnc([FromRoute] int schoolId)
        {
            var result = await _transportAdmin.TransportInActiveVehicleAsync(schoolId);

            return Ok(new { vehiclecount = result });
        }

        [HttpGet("get-transport-drivers/{schoolId:int}")]
        public async Task<IActionResult> GetTransportDriversAysnc([FromRoute] int schoolId)
        {
            var result = await _transportAdmin.TransportDriversAsync(schoolId);

            return Ok(new { driverscount = result });
        }

        [HttpGet("get-transport-route/{schoolId:int}")]
        public async Task<IActionResult> GetTransportRouteAysnc([FromRoute] int schoolId)
        {
            var result = await _transportAdmin.TransportRouteAsync(schoolId);

            return Ok(new { routecount = result });
        }

        [HttpGet("get-transport-total-boys-count/{schoolId:int}")]
        public async Task<IActionResult> GetTransportTotalBoysCountAysnc([FromRoute] int schoolId)
        {
            var result = await _transportAdmin.TransportStudentBoysAsync(schoolId);

            return Ok(new { totalBoysCount = result });
        }

        [HttpGet("get-transport-total-girls-count/{schoolId:int}")]
        public async Task<IActionResult> GetTransportTotalGirlsCountAysnc([FromRoute] int schoolId)
        {
            var result = await _transportAdmin.TransportStudentGirlsAsync(schoolId);

            return Ok(new { totalGirlsCount = result });
        }

        [HttpGet("get-transport-caretakers-count/{schoolId:int}")]
        public async Task<IActionResult> GetTransportCaretakersCountAysnc([FromRoute] int schoolId)
        {
            var result = await _transportAdmin.TransportPresentCaretakersCountAsync(schoolId);

            return Ok(new { totalTransportCaretakersCount = result });
        }

        [HttpGet("get-transport-active-caretakers-count/{schoolId:int}")]
        public async Task<IActionResult> GetTransportActiveCaretakersCountAysnc([FromRoute] int schoolId)
        {
            var result = await _transportAdmin.TransportPresentActiveCaretakersCountAsync(schoolId);

            return Ok(new { totalTransportActiveCaretakersCount = result });
        }

        [HttpGet("get-transport-inactive-caretakers-count/{schoolId:int}")]
        public async Task<IActionResult> GetTransportInActiveCaretakersCountAysnc([FromRoute] int schoolId)
        {
            var result = await _transportAdmin.TransportPresentInActiveCaretakersCountAsync(schoolId);

            return Ok(new { totalTransportInActiveCaretakersCount = result });
        }

        [HttpGet("get-transport-drivers-count/{schoolId:int}")]
        public async Task<IActionResult> GetTransportDriversCountAysnc([FromRoute] int schoolId)
        {
            var result = await _transportAdmin.TransportPresentDriversCountAsync(schoolId);

            return Ok(new { totalTransportDriversCount = result });
        }

        [HttpGet("get-transport-active-drivers-count/{schoolId:int}")]
        public async Task<IActionResult> GetTransportActiveDriversCountAysnc([FromRoute] int schoolId)
        {
            var result = await _transportAdmin.TransportPresentActiveDriversCountAsync(schoolId);

            return Ok(new { totalTransportActiveDriversCount = result });
        }

        [HttpGet("get-transport-inactive-drivers-count/{schoolId:int}")]
        public async Task<IActionResult> GetTransportInActiveDriversCountAysnc([FromRoute] int schoolId)
        {
            var result = await _transportAdmin.TransportPresentInActiveDriversCountAsync(schoolId);

            return Ok(new { totalTransportInActiveDriversCount = result });
        }

        [HttpGet("get-transport-today-present-students-count/{schoolId:int}")]
        public async Task<IActionResult> GetTransportTodayPresentStudentsCountAysnc([FromRoute] int schoolId)
        {
            var result = await _transportAdmin.TransportTodayPresentStudentsAsync(schoolId);

            return Ok(new { todayPresentStudentsCount = result });

        }

        [HttpGet("get-transport-weekdays-present-students-count/{schoolId:int}/{selectedTrip:int}")]
        public async Task<IActionResult> GetTransportWeekDaysPresentStudentsCountAysnc([FromRoute] int schoolId, [FromRoute] int selectedTrip)
        {
            var result = await _transportAdmin.TransportWeekDaysPresentStudentsAsync(schoolId, selectedTrip);

            return Ok(result);

        }

        [HttpGet("get-transport-route-occupancy/{schoolId:int}")]
        public async Task<IActionResult> GetTransportRouteOccupancyAysnc([FromRoute] int schoolId)
        {
            var result = await _transportAdmin.TransportRouteOccupancyAsync(schoolId);

            return Ok(result);

        }

    }
}
