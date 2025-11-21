using Microsoft.AspNetCore.Mvc;
using SMSystem.Entity.ModelDTO.ChatUserAvailabilityDTO;
using SMSystem.Services.Interfaces;

namespace SMSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ChatUserAvailabilityController : ControllerBase
    {
        private readonly IChatUserAvailabilityService _availabilityService;

        public ChatUserAvailabilityController(IChatUserAvailabilityService availabilityService)
        {
            _availabilityService = availabilityService;
        }

        [HttpPost("add")]
        public async Task<IActionResult> AddAvailability([FromBody] ChatUserAvailabilityCreateDto dto)
        {
            if (dto.FromTime >= dto.ToTime)
                return BadRequest("FromTime must be less than ToTime.");

            try
            {
                var result = await _availabilityService.AddAvailabilityAsync(dto);
                return Ok(result);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }

        [HttpGet("user/{userId}")]
        public async Task<IActionResult> GetAvailabilityByUser(string userId)
        {
            var availabilities = await _availabilityService.GetAvailabilityByUserAsync(userId);
            return Ok(availabilities);
        }
        [HttpPut("update")]
        public async Task<IActionResult> UpdateAvailability([FromBody] ChatUserAvailabilityUpdateDto dto)
        {
            if (dto.FromTime >= dto.ToTime)
                return BadRequest("FromTime must be less than ToTime.");

            try
            {
                var updated = await _availabilityService.UpdateAvailabilityAsync(dto);
                return Ok(updated);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }

    }

}
