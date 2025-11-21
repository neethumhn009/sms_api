using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SMSystem.Entity.ModelDTO.SpcPerformanceLevelDTO;
using SMSystem.Services.Interfaces;
using SMSystem.Services.Mappers;

namespace SMSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SpcPerformanceLevelController : ControllerBase
    {
        private readonly ISpcPerformanceLevelInterface _service;
        private readonly ILogger<SpcPerformanceLevelController> _logger;

        public SpcPerformanceLevelController(ISpcPerformanceLevelInterface service, ILogger<SpcPerformanceLevelController> logger)
        {
            _service = service;
            _logger = logger;
        }

        [HttpPost("create")]
        public async Task<IActionResult> Create([FromBody] CreateSpcCognitivePerformanceLevelDto dto)
        {
            if (!ModelState.IsValid)
            {
                _logger.LogWarning("Invalid model state for PerformanceLevelDto");
                return BadRequest(ModelState);
            }

            try
            {
                var entities = SpcPerformanceLevelMapper.ToPerformanceLevelEntities(dto);
                var createdLevels = await _service.CreatePerformanceLevelsAsync(entities);
                var response = createdLevels.Select(SpcPerformanceLevelMapper.ToGetSpcPerformanceLevelDto).ToList();

                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to create performance level(s).");
                return StatusCode(500, new { message = "An error occurred while saving performance level(s)." });
            }
        }


        [HttpGet("all")]
        public async Task<IActionResult> GetAll([FromQuery] int? templateId = null)
        {
            try
            {
                var levels = await _service.GetAllPerformanceLevelsAsync(templateId);

                var response = levels.Select(SpcPerformanceLevelMapper.ToGetSpcPerformanceLevelDto).ToList();

                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching cognitive performance levels");
                return StatusCode(500, new { message = "Failed to fetch performance levels" });
            }
        }

        [HttpPut("update")]
        public async Task<IActionResult> Update([FromBody] UpdateSpcCognitivePerformanceLevelDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var updated = await _service.UpdatePerformanceLevelAsync(dto);
                var response = SpcPerformanceLevelMapper.ToGetSpcPerformanceLevelDto(updated);
                return Ok(response);
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, "Performance level not found: {Id}", dto.Id);
                return NotFound(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating performance level with ID {Id}", dto.Id);
                return StatusCode(500, new { message = "Update failed" });
            }
        }



        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var success = await _service.DeleteAsync(id);
                if (!success)
                    return NotFound(new { message = "Performance level not found" });

                return Ok(new { message = "Deleted successfully" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting performance level with ID {LevelId}",id);
                return StatusCode(500, new { message = "Delete failed" });
            }
        }
    }
}
