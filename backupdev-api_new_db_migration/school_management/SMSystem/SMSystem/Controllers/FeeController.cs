
using Microsoft.AspNetCore.Mvc;
using SMSystem.Services.Repository.Finance;
using SMSystem.Entity.ModelDTO.Fees;

namespace SMSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FeeController : ControllerBase
    {
        private readonly IFeeRepository _feeRepository;

        public FeeController(IFeeRepository feeRepository)
        {
            _feeRepository = feeRepository;
        }

        // Example: GET api/fee/monthly-status?schoolId=1&fromDate=2025-01-01&toDate=2025-06-30
        //[HttpGet("monthly-status")]
        //[ProducesResponseType(StatusCodes.Status200OK)]
        //[ProducesResponseType(StatusCodes.Status400BadRequest)]
        //public async Task<IActionResult> GetMonthlyFeeStatus([FromQuery] int schoolId, [FromQuery] DateTime fromDate, [FromQuery] DateTime toDate)
        //{
        //    if (schoolId <= 0) return BadRequest(new { message = "Invalid schoolId." });
        //    if (fromDate > toDate) return BadRequest(new { message = "FromDate cannot be greater than ToDate." });

        //    // Normalize dates if callers pass day values — we treat entire months inclusive
        //    var normalizedFrom = new DateTime(fromDate.Year, fromDate.Month, 1);
        //    var normalizedTo = new DateTime(toDate.Year, toDate.Month, 1).AddMonths(1).AddDays(-1);

        //    var chart = await _feeRepository.GetMonthlyFeeChartAsync(schoolId, normalizedFrom, normalizedTo);

        //    return Ok(chart);
        //}

        // Raw rows if needed by client
        [HttpGet("monthly-status/raw")]
        public async Task<IActionResult> GetMonthlyFeeStatusRaw([FromQuery] int schoolId, [FromQuery] DateTime fromDate, [FromQuery] DateTime toDate)
        {
            if (schoolId <= 0) return BadRequest(new { message = "Invalid schoolId." });
            if (fromDate > toDate) return BadRequest(new { message = "FromDate cannot be greater than ToDate." });

            var normalizedFrom = new DateTime(fromDate.Year, fromDate.Month, 1);
            var normalizedTo = new DateTime(toDate.Year, toDate.Month, 1).AddMonths(1).AddDays(-1);

            var rows = await _feeRepository.GetMonthlyFeeStatusAsync(schoolId, normalizedFrom, normalizedTo);

            return Ok(rows);
        }
    }
}