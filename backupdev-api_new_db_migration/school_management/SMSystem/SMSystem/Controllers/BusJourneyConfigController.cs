using Microsoft.AspNetCore.Mvc;
using SMSystem.Entity.ModelDTO.BusJourneyConfigDto;
using SMSystem.Services.Interfaces;
using SMSystem.Services.Mappers;
using SMSystem.Services.Repository;

namespace SMSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BusJourneyConfigController : ControllerBase
    {
        private readonly BusJourneyConfigInterface _repo;
        private readonly TransportAttendanceTrackerInterface _attendanceService;


        public BusJourneyConfigController(BusJourneyConfigInterface repo, TransportAttendanceTrackerInterface attendanceService)
        {
            _repo = repo;
            _attendanceService = attendanceService;
        }

        [HttpPost("add-bus-timings")]
        public async Task<IActionResult> Add([FromBody] BusJourneyConfigCreateDto dto)
        {
            var model = dto.ToModel();
            var saved = await _repo.AddAsync(model);
            return Ok(saved.ToDto());
        }

        [HttpGet("get-by-school/{schoolId:int}")]
        public async Task<IActionResult> Get(int schoolId)
        {
            var config = await _repo.GetBySchoolIdAsync(schoolId);
            if (config == null)
                return NotFound("Configuration not found");
            return Ok(config.ToDto());
        }

        [HttpGet("get-attendance/{rfid}/{date}")]
        public async Task<IActionResult> GetAttendanceStatus(string rfid, DateTime date)
        {
            var result = await _attendanceService.GetAttendanceStatusAsync(rfid, date);
            return Ok(result);
        }

        [HttpGet("get-attendance-by-date/{date}")]
        public async Task<IActionResult> GetAttendanceByDate(DateTime date)
        {
            var result = await _attendanceService.GetAllAttendanceStatusForDateAsync(date);
            return Ok(result);
        }

        [HttpGet("get-attendance-by-vehicle/{vehicleId:int}/{date}")]
        public async Task<IActionResult> GetAttendanceByVehicle(int vehicleId, DateTime date)
        {
            var result = await _attendanceService.GetAttendanceByVehicleAsync(vehicleId, date);
            return Ok(result);
        }

        [HttpGet("get-attendance-by-vehicle-month/{vehicleId:int}/{month:int}/{year:int}")]
        public async Task<IActionResult> GetAttendanceByVehicleMonth(int vehicleId, int month, int year)
        {
            var result = await _attendanceService.GetAttendanceByVehicleMonthAsync(vehicleId, month, year);
            return Ok(result);
        }

        [HttpGet("get-attendance-by-vehicle-month")]
        public async Task<IActionResult> GetAttendanceByVehicleMonthFiltered(
    [FromQuery] int vehicleId,
    [FromQuery] int? month,
    [FromQuery] int? year,
    [FromQuery] int? classId,
    [FromQuery] int? divisionId)
        {
            var result = await _attendanceService.GetFilteredAttendanceByVehicleMonthAsync(vehicleId, month, year, classId, divisionId);
            return Ok(result);
        }



    }

}
