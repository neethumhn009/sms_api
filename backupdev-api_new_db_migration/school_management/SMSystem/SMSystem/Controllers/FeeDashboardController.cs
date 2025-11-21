using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NuGet.Protocol.Core.Types;
using SMSystem.Entity.ModelDTO.FeeDashboardDTO;
using SMSystem.Services.Interfaces;

namespace SMSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FeeDashboardController : ControllerBase
    {
        private readonly IFeeDashboardRepository _feeDashboardRepository;
        private readonly ILogger<FeeDashboardController> _logger;

        public FeeDashboardController(IFeeDashboardRepository feeDashboardRepository,
            ILogger<FeeDashboardController> logger)
        {
            _feeDashboardRepository = feeDashboardRepository;
            _logger = logger;
        }

        [HttpGet("fee-collection-progress")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetCollectionProgress([FromQuery] GetFeeCollectionProgressRequest request)
        {
            var data = await _feeDashboardRepository.GetCollectionProgressAsync(request);

            if (data == null || !data.Any())
            {
                return StatusCode(StatusCodes.Status404NotFound, new
                {
                    statusCode = StatusCodes.Status404NotFound,
                    message = "No collection progress data found."
                });
            }

            return Ok(new
            {
                statusCode = StatusCodes.Status200OK,
                message = "Collection progress fetched successfully.",
                data
            });
        }

        [HttpGet("fee-collection-summary")]
        public async Task<ActionResult<IEnumerable<FeeCollectionSummary>>> GetFeeCollectionSummary(
            [FromQuery] int schoolId,
            [FromQuery] int academicYearId)
        {
            var summary = await _feeDashboardRepository.GetFeeCollectionSummaryAsync(schoolId, academicYearId);
            return Ok(summary);
        }


        [HttpGet("recent-payments")]
        public async Task<ActionResult<IEnumerable<RecentPaymentDto>>> GetRecentPayments([FromQuery] int schoolId, [FromQuery] int academicYearId)
        {

            var recentPayments = await _feeDashboardRepository.GetRecentPaymentsAsync(schoolId, academicYearId);

            if (!recentPayments.Any())
            {
                _logger.LogWarning("No recent payments found for SchoolId {SchoolId}, AcademicYearId {AcademicYearId}", schoolId, academicYearId);
                return NotFound("No recent payments found.");
            }

            return Ok(recentPayments);
        }
    }
}
