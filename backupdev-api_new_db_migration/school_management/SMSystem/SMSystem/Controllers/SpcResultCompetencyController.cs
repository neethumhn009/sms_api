using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SMSystem.Entity.ModelDTO.SpcResultCompetencyDTO;
using SMSystem.Services.Interfaces;
using SMSystem.Services.Mappers;

namespace SMSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SpcResultCompetencyController : ControllerBase
    {
        private readonly ISpcResultCompetencyInterface _service;
        private readonly ILogger<SpcResultCompetencyController> _logger;

        public SpcResultCompetencyController(ISpcResultCompetencyInterface service, ILogger<SpcResultCompetencyController> logger)
        {
            _service = service;
            _logger = logger;
        }

        [HttpPost("create")]
        public async Task<IActionResult> Create([FromBody] CreateSpcResultCompetencyDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var entity = SpcResultCompetencyMapper.ToEntity(dto);
                var exists = await _service.ExistsAsync(dto.StudentId, dto.AcademicYear);
                if (exists)

                    return Conflict(new { message = "Result already exists for this student and academic year." });

                var result = await _service.CreateResultAsync(entity);
                var response = SpcResultCompetencyMapper.ToDto(result);
                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to create student competency result.");
                return StatusCode(500, new { message = "Failed to save result." });
            }
        }

        [HttpGet("get/{studentId}")]
        public async Task<IActionResult> GetByStudentId(int studentId, int academicYearId)
        {
            try
            {
                var results = await _service.GetResultsAsync(studentId, academicYearId);

                if (results == null || !results.Any())
                    return NotFound(new List<GetSpcResultCompetencyDataDto>());

                var response = results.Select(SpcResultCompetencyMapper.ToGetSpcResultCompetencyDataDto);
                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching competency results for student ID {StudentId}", studentId);
                return StatusCode(500, new { message = "Internal server error occurred." });
            }
        }

        [HttpPut("update")]
        public async Task<IActionResult> Update([FromBody] UpdateSpcResultCompetencyDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var updated = await _service.UpdateResultAsync(dto);

                if (updated == null)
                    return NotFound(new { message = "Competency result not found for update." });

                var response = SpcResultCompetencyMapper.ToDto(updated);
                return Ok(response);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while updating competency result.");
                return StatusCode(500, new { message = "Internal server error occurred." });
            }
        }

        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var success = await _service.DeleteResultAsync(id);

                if (!success)
                    return NotFound(new { message = "Competency result not found." });

                return Ok(new { message = "Competency result deleted successfully." });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while deleting competency result.");
                return StatusCode(500, new { message = "Internal server error occurred." });
            }
        }
    }
}
