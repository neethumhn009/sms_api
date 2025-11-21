using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SMSystem.Entity.ModelDTO.SpcCompetencySectionDTO;
using SMSystem.Entity.ModelDTO.SpcCompetencySectionItemDTO;
using SMSystem.Services.Interfaces;
using SMSystem.Services.Mappers;

namespace SMSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SpcCompetencySectionItemController : ControllerBase
    {
        private readonly ISpcCompetencySectionItemInterface _service;
        private readonly ILogger<SpcCompetencySectionItemController> _logger;

        public SpcCompetencySectionItemController(ISpcCompetencySectionItemInterface service, ILogger<SpcCompetencySectionItemController> logger)
        {
            _service = service;
            _logger = logger;
        }

        [HttpPost("create")]
        public async Task<IActionResult> Create([FromBody] CreateSpcCompetencySectionItemDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var entity = SpcCompetencySectionItemMapper.ToCreateSpcCompetencySectionItemDto(dto);
                var result = await _service.CreateItemAsync(entity);
                var response = SpcCompetencySectionItemMapper.ToGetSpcCompetencySectionItemDto(result);
                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to create competency section item.");
                return StatusCode(500, new { message = "Failed to save item." });
            }
        }
        [HttpPut("update")]
        public async Task<IActionResult> Update([FromBody] UpdateSpcCompetencySectionItemDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var result = await _service.UpdateItemAsync(dto);
                var response = SpcCompetencySectionItemMapper.ToGetSpcCompetencySectionItemDto(result);
                return Ok(response);
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, "Item not found: {ItemId}", dto.ItemId);
                return NotFound(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to update competency section item.");
                return StatusCode(500, new { message = "Failed to update item." });
            }
        }

        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var deleted = await _service.DeleteItemAsync(id);
                if (!deleted)
                {
                    return NotFound(new { message = $"Item with ID {id} not found or already deleted." });
                }

                return Ok(new { message = "Skill deleted successfully." });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to delete competency section item with ID {ItemId}", id);
                return StatusCode(500, new { message = "Failed to delete item." });
            }
        }
    }
}
