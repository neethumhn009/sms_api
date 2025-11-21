using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SMSystem.Entity.ModelDTO.SpcCompetencySectionDTO;
using SMSystem.Services.Interfaces;
using SMSystem.Services.Mappers;

namespace SMSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SpcCompetencySectionController : ControllerBase
    {
        private readonly ISpcCompetencySectionInterface _service;
        private readonly ILogger<SpcCompetencySectionController> _logger;
        private readonly ISpcTemplateInterface _spcTemplateInterface;

        public SpcCompetencySectionController(ISpcCompetencySectionInterface service,
            ILogger<SpcCompetencySectionController> logger,
            ISpcTemplateInterface spcTemplateInterface)
        {
            _service = service;
            _logger = logger;
            _spcTemplateInterface = spcTemplateInterface;
        }

        [HttpPost("create")]
        public async Task<IActionResult> Create([FromBody] CreateSpcCompetencySectionDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var template = await _spcTemplateInterface.GetSpcTemplateByIdAsync(dto.TemplateId);
                if (template == null || template.Remarks != true)
                {
                    return BadRequest(new { message = "Competency section is not enabled in the selected template." });
                }

                var entity = SpcCompetencySectionMapper.ToCreateCompetencySectionDto(dto);
                var result = await _service.CreateSectionAsync(entity);
                var response = SpcCompetencySectionMapper.ToGetCompetencySectionDto(result);
                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to create competency section.");
                return StatusCode(500, new { message = "Failed to save section." });
            }
        }

        [HttpGet("template/{templateId}")]
        public async Task<IActionResult> GetByTemplateId(int templateId)
        {
            try
            {
                var sections = await _service.GetSectionsByTemplateIdAsync(templateId);

                if (sections == null || !sections.Any())
                    return NotFound(new List<GetSpcCompetencySectionDataDto>());

                var response = sections.Select(SpcCompetencySectionMapper.ToGetSpcCompetencySectionDataDto).ToList();
                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while fetching competency sections for Template ID {TemplateId}", templateId);
                return StatusCode(500, new { message = "Internal server error occurred." });
            }
        }

        [HttpPut("update")]
        public async Task<IActionResult> UpdateSection([FromBody] UpdateSpcCompetencySectionDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var updated = await _service.UpdateSectionAsync(dto);
                var response = SpcCompetencySectionMapper.ToGetCompetencySectionDto(updated);
                return Ok(response);
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, "Section not found for update: SectionId {SectionId}", dto.SectionId);
                return NotFound(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while updating competency section.");
                return StatusCode(500, new { message = "Internal server error occurred." });
            }
        }

        [HttpDelete("delete/{sectionId}")]
        public async Task<IActionResult> DeleteSection(int sectionId)
        {
            try
            {
                var deleted = await _service.DeleteSectionAsync(sectionId);

                if (!deleted)
                    return NotFound(new { message = "Section not found or already deleted." });

                return Ok(new { message = "Section deleted successfully." });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while deleting competency section.");
                return StatusCode(500, new { message = "Internal server error occurred." });
            }
        }
    }
}
