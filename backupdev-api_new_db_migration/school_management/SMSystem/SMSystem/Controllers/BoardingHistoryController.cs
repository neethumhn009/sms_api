using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using SMSystem.Services.Interfaces;

namespace SMSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BoardingHistoryController : ControllerBase
    {
        private readonly IBoardingHistory _dropHistory;
        public BoardingHistoryController(IBoardingHistory dropHistory)
        {
            _dropHistory = dropHistory;
        }


        [HttpGet("get-students-boardinghistory/{schoolId}")]
        public async Task<IActionResult> GetAllStudentBoardingHistory([FromRoute] int schoolId, [FromQuery] int pageIndex, [FromQuery] int pageSize)
        {
            try
            {
                var result = await _dropHistory.GetAllBoardingHistoryAsync(schoolId, pageIndex, pageSize);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status400BadRequest, new { message = ex.Message });
            }
        }

        [HttpGet("get-student-boardinghistory/{schoolId:int}/{studentId:int}")]
        public async Task<IActionResult> GetStudentBoardingHistory([FromRoute] int schoolId, [FromRoute] int studentId, [FromQuery] int pageIndex, [FromQuery] int pageSize)
        {

            try
            {
                var result = await _dropHistory.GetStudentBoardingistoryAsync(studentId, schoolId, pageIndex, pageSize);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status400BadRequest, new { message = ex.Message });
            }
        }

        [HttpGet("filter/{schoolId:int}")]
        public async Task<IActionResult> GetFilteredBoardingPoints(
            [FromRoute] int schoolId,
            [FromQuery] string? name, [FromQuery] string? className, [FromQuery] string? divisionName,
        [FromQuery] DateTime? travelDate,
        [FromQuery] TimeSpan? checkTime,
        [FromQuery] TimeSpan? checkOutTime,
        [FromQuery] string? boardingPoint1,
        [FromQuery] string? boardingPoint2,
        [FromQuery] string? routeCode,
        [FromQuery] string? fleetCode,
        [FromQuery] int pageIndex,
        [FromQuery] int pageSize

        )
        {
            try
            {

                var filteredResults = await _dropHistory.FilterStudentsBoardingHistoryAsync(
                    name, className, divisionName, travelDate,
                    checkTime, checkOutTime, boardingPoint1,
                    boardingPoint2, routeCode, fleetCode,
                     schoolId, pageIndex, pageSize);

                return Ok(filteredResults);
            }
            catch (Exception ex)
            {
                return Ok(new { message = ex.Message });
            }
        }

    }
}
