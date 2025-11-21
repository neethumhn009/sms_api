using Microsoft.AspNetCore.Mvc;
using SMSystem.Entity.ModelDTO.AttendanceTrackerDto;
using SMSystem.Services.Interfaces;

namespace SMSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AttendanceTrackerController : ControllerBase
    {
        private readonly IAttendanceTracker _attendanceTracker;

        public AttendanceTrackerController(IAttendanceTracker attendanceTracker)
        {
            _attendanceTracker = attendanceTracker;
        }

        [HttpPost("add-attendance")]
        public async Task<IActionResult> AddAttendance([FromBody] AttendanceTrackerDto attendance)
        {
            try
            {
                var response = await _attendanceTracker.AddAttendanceAsync(attendance);
                //if (!response.IsSuccess) return BadRequest(response);
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { message = ex.Message });
            }
        }

        [HttpGet("get-all-attendance")]
        public async Task<IActionResult> GetAllAttendance([FromQuery] int schoolId, [FromQuery] int academicYearId, [FromQuery] string monthAndYear)
        {
            try
            {
                var response = await _attendanceTracker.GetAllAttendanceAsync(schoolId, academicYearId, monthAndYear);
                //if (!response.IsSuccess) return NotFound(response);

                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { message = ex.Message });
            }
        }

        [HttpGet("get-attendance/{studentId}")]
        public async Task<IActionResult> GetAttendanceByStudent([FromRoute] int studentId, [FromQuery] DateTime date)
        {
            try
            {
                var response = await _attendanceTracker.GetAttendanceByStudentAsync(studentId, date);
                //if (!response.IsSuccess) return NotFound(response);

                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { message = ex.Message });
            }
        }

        [HttpGet("get-all-attendance-by-filter-search")]
        public async Task<IActionResult> GetAllAttendanceByFilterSearch([FromQuery] int schoolId, [FromQuery] int academicYearId, [FromQuery] string monthAndYear, [FromQuery] int? classId = null, [FromQuery] int? divisionId = null)
        {
            try
            {
                var response = await _attendanceTracker.GetAllAttendanceByFilterSearch(schoolId, academicYearId, monthAndYear, classId, divisionId);
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { message = ex.Message });
            }
        }

        [HttpGet("get-all-attendance-for-pagination-with-filters")]
        public async Task<IActionResult> GetAllAttendanceByPaginationWithFilter([FromQuery] int pageIndex, [FromQuery] int pageSize, [FromQuery] int schoolId, [FromQuery] int academicYearId, [FromQuery] string monthAndYear, [FromQuery] int? classId = null, [FromQuery] int? divisionId = null)
        {
            try
            {
                var response = await _attendanceTracker.GetAllAttendanceByPaginationWithFilter(pageIndex, pageSize, schoolId, academicYearId, monthAndYear, classId, divisionId);
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { message = ex.Message });
            }
        }
    }
}
