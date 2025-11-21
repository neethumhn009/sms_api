using Microsoft.AspNetCore.Mvc;
using SMSystem.Services.Interfaces;

namespace SMSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RouteSummaryController : ControllerBase
    {
        private readonly IRouteSummaryInterface _routeSummaryService;

        public RouteSummaryController(IRouteSummaryInterface routeSummaryService)
        {
            _routeSummaryService = routeSummaryService;
        }

        [HttpGet("get-route-summary/{routeId}")]
        public async Task<IActionResult> GetRouteSummary(int routeId)
        {
            var summary = await _routeSummaryService.GetRouteSummaryAsync(routeId);
            if (summary == null)
                return NotFound(new { message = "Route not found" });
            return Ok(summary);
        }
    }
}
