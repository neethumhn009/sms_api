using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SMSystem.Entity.ModelDTO.SpcCompetencyTermDTO;
using SMSystem.Services.Interfaces;
using SMSystem.Services.Mappers;

namespace SMSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SpcCompetencyTermController : ControllerBase
    {
        private readonly ISpcCompetencyTermInterface _service;
        private readonly ILogger<SpcCompetencyTermController> _logger;

        public SpcCompetencyTermController(ISpcCompetencyTermInterface service, ILogger<SpcCompetencyTermController> logger)
        {
            _service = service;
            _logger = logger;
        }

        [HttpPost("create")]
        public async Task<IActionResult> Create([FromBody] CreateSpcCompetencyTermDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var entity = SpcCompetencyTermMapper.ToCreateSpcCompetencyTermDto(dto);
                var result = await _service.CreateTermAsync(entity);
                var response = SpcCompetencyTermMapper.ToGetSpcCompetencyTermDto(result);
                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to create competency term.");
                return StatusCode(500, new { message = "Failed to save term." });
            }
        }

        [HttpGet("all")]
        public async Task<IActionResult> GetAll([FromQuery] int? templateId = null)
        {
            try
            {
                var levels = await _service.GetAllCompetencyTermsAsync(templateId);

                var response = levels.Select(SpcCompetencyTermMapper.ToGetSpcCompetencyTermDataDto).ToList();

                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching cognitive performance levels");
                return StatusCode(500, new { message = "Failed to fetch performance levels" });
            }
        }

        [HttpPut("update")]
        public async Task<IActionResult> Update([FromBody] UpdateSpcCompetencyTermDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var updated = await _service.UpdateTermAsync(dto);
                var response = SpcCompetencyTermMapper.ToGetSpcCompetencyTermDto(updated);
                return Ok(response);
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, "Competency term not found: {Id}", dto.Id);
                return NotFound(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating competency term with ID {Id}", dto.Id);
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
                    return NotFound(new { message = "Competency term not found" });

                return Ok(new { message = "Deleted successfully" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting competency term with ID {Id}", id);
                return StatusCode(500, new { message = "Delete failed" });
            }
        }
    }
}
