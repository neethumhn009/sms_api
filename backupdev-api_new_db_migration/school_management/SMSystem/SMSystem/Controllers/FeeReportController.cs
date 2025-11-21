using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SMSystem.Services.Interfaces;
using SMSystem.Services.Repository;

namespace SMSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FeeReportController : ControllerBase
    {
        private readonly IFeeReportRepository _feeReportRepository;

        public FeeReportController(IFeeReportRepository feeReportRepository)
        {
            _feeReportRepository = feeReportRepository;
        }

        [HttpGet("ReportTiles")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetSummary(int academicYearId, int schoolId)
        {
            var summary = await _feeReportRepository.GetSummaryAsync(academicYearId, schoolId);
            return Ok(summary);
        }


        [HttpGet("EarningsReport")]
        public async Task<IActionResult> GetEarningsReport(int academicYearId, int schoolId)
        {
            if (academicYearId <= 0 || schoolId <= 0)
                return BadRequest("Invalid Academic Year or School ID.");

            var result = await _feeReportRepository.GetEarningsReportAsync(academicYearId, schoolId);
            return Ok(result);
        }


        [HttpGet("ExpenseReport")]
        public async Task<IActionResult> GetExpenseReport(int schoolId, int academicYearId)
        {
            var report = await _feeReportRepository.GetExpenseReportAsync(schoolId , academicYearId);
            return Ok(report);
        }

    }
}
