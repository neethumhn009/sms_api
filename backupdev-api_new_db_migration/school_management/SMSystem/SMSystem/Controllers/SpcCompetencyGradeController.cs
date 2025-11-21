using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SMSystem.Entity.ModelDTO.SpcCompetencyGradeDTO;
using SMSystem.Services.Interfaces;
using SMSystem.Services.Mappers;

namespace SMSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SpcCompetencyGradeController : ControllerBase
    {
        private readonly ISpcCompetencyGradeInterface _service;
        private readonly ILogger<SpcCompetencyGradeController> _logger;

        public SpcCompetencyGradeController(ISpcCompetencyGradeInterface service, ILogger<SpcCompetencyGradeController> logger)
        {
            _service = service;
            _logger = logger;
        }

        [HttpPost("create")]
        public async Task<IActionResult> Create([FromBody] CreateSpcCompetencyGradeDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var entities = SpcCompetencyGradeMapper.ToCompetencyGradeEntities(dto);
                var createdGrades = await _service.CreateGradesAsync(entities);
                var response = createdGrades.Select(SpcCompetencyGradeMapper.ToGetCompetencyGradeDto).ToList();

                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to create competency grade(s).");
                return StatusCode(500, new { message = "Failed to save grade(s)." });
            }
        }


        [HttpGet("all")]
        public async Task<IActionResult> GetAll([FromQuery] int? templateId = null)
        {
            try
            {
                var grades = await _service.GetAllGradesAsync(templateId);
                var response = grades.Select(SpcCompetencyGradeMapper.ToCompetencyGradeDataDto).ToList();
                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching competency grades");
                return StatusCode(500, new { message = "Failed to fetch competency grades" });
            }
        }

        [HttpPut("update")]
        public async Task<IActionResult> Update([FromBody] UpdateSpcCompetencyGradeDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var updated = await _service.UpdateGradeAsync(dto);
                var response = SpcCompetencyGradeMapper.ToGetCompetencyGradeDto(updated);
                return Ok(response);
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, "Grade not found: {Id}", dto.Id);
                return NotFound(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating competency grade with ID {Id}", dto.Id);
                return StatusCode(500, new { message = "Update failed." });
            }
        }

        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var success = await _service.DeleteGradeAsync(id);
                if (!success)
                    return NotFound(new { message = "Grade not found." });

                return Ok(new { message = "Deleted successfully." });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting competency grade with ID {Id}", id);
                return StatusCode(500, new { message = "Delete failed." });
            }
        }

    }
}
