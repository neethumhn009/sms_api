using Microsoft.AspNetCore.Mvc;
using SMSystem.Entity.ModelDTO.RouteBoardingPoint;
using SMSystem.Services.Interfaces;

namespace SMSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RouteBoardingPointController : ControllerBase
    {
        private readonly IRouteBoardingPointService _routeBoardingPointService;

        public RouteBoardingPointController(IRouteBoardingPointService routeBoardingPointService)
        {
            _routeBoardingPointService = routeBoardingPointService;
        }

        // GET: api/RouteBoardingPoint
        [HttpGet("get-all-route-boarding-points/{routeId}")]
        public async Task<IActionResult> GetAllRouteBoardingPoints([FromRoute] int routeId)
        {
            var routeBoardingPoints = await _routeBoardingPointService.GetAllRouteBoardingPointsAsync(routeId);
            return Ok(routeBoardingPoints);
        }

        [HttpGet("get-route-boarding-points-by-boarding-point/{boardingPointId}")]
        public async Task<IActionResult> GetRouteBoardingPointsByBoardingPointId([FromRoute] int boardingPointId)
        {
            var result = await _routeBoardingPointService.GetRouteBoardingPointsByBoardingPointIdAsync(boardingPointId);
            return Ok(result);
        }

        // GET: api/RouteBoardingPoint/5
        [HttpGet("get-route-boardingpoint-details/{id}")]
        public async Task<IActionResult> GetRouteBoardingPoint(int id)
        {
            var routeBoardingPoint = await _routeBoardingPointService.GetRouteBoardingPointByIdAsync(id);
            if (routeBoardingPoint == null)
                return NotFound();

            return Ok(routeBoardingPoint);
        }

        [HttpPost("assign-boardingpoint-to-route")]
        public async Task<IActionResult> CreateRouteBoardingPoint([FromBody] CreateRouteBoardingPointDTO dto)
        {
            try
            {
                var createdRouteBoardingPoint = await _routeBoardingPointService.CreateRouteBoardingPointAsync(dto);
                return CreatedAtAction(nameof(GetRouteBoardingPoint), new { id = createdRouteBoardingPoint.Id }, createdRouteBoardingPoint);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception)
            {
                return StatusCode(500, new { message = "An error occurred while processing the request." });
            }
        }


        // PUT: api/RouteBoardingPoint/5
        // PUT: api/RouteBoardingPoint/update-route-boardingpoint/{id}
        [HttpPut("update-route-boardingpoint/{id}")]
        public async Task<IActionResult> UpdateRouteBoardingPoint(int id, [FromBody] CreateRouteBoardingPointDTO dto)
        {
            try
            {
                var updatedRouteBoardingPoint = await _routeBoardingPointService.UpdateRouteBoardingPointAsync(id, dto);

                if (updatedRouteBoardingPoint == null)
                    return NotFound(new { message = "RouteBoardingPoint not found or invalid Route/Boarding Point." });

                return Ok(updatedRouteBoardingPoint);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception)
            {
                return StatusCode(500, new { message = "An error occurred while processing the request." });
            }
        }



        // DELETE: api/RouteBoardingPoint/5
        [HttpDelete("delete-route-boardingpoint/{id}")]
        public async Task<IActionResult> DeleteRouteBoardingPoint(int id)
        {
            var deleted = await _routeBoardingPointService.DeleteRouteBoardingPointAsync(id);

            if (!deleted)
                return NotFound(new { message = "Route boarding point not found." });

            return Ok(new { message = "Route boarding point deleted successfully." });
        }

    }
}
