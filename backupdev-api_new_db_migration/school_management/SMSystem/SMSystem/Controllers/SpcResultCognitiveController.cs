using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SMSystem.Entity.ModelDTO.SpcResultCognitiveDTO;
using SMSystem.Services.Interfaces;
using SMSystem.Services.Mappers;

namespace SMSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SpcResultCognitiveController : ControllerBase
    {
        private readonly ISpcResultCognitiveInterface _service;
        private readonly ILogger<SpcResultCognitiveController> _logger;

        public SpcResultCognitiveController(ISpcResultCognitiveInterface service,
            ILogger<SpcResultCognitiveController> logger)
        {
            _service = service;
            _logger = logger;
        }

        [HttpPost("create")]
        public async Task<IActionResult> Create([FromBody] CreateSpcResultCognitiveDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                var entity = SpcResultCognitiveMapper.ToCreateSpcResultCognitiveDto(dto);

                var exists = await _service.ExistsAsync(dto.StudentId, dto.AcademicYear);
                if (exists)

                   return Conflict(new { message = "Result already exists for this student and academic year." });
                
                var result = await _service.CreateResultAsync(entity);
                var response = SpcResultCognitiveMapper.ToGetSpcResultCognitiveDto(result);

                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating SpcStudentProgressResultCognitive");
                return StatusCode(500, new { message = "An error occurred while saving the cognitive result." });
            }
        }
        [HttpGet("get/{studentId}")]
        public async Task<IActionResult> GetByStudentId(int studentId , int academicYearId)
        {
            try
            {
                var results = await _service.GetResultsAsync(studentId,academicYearId);

                if (results == null || !results.Any())
                    return NotFound(new List<GetSpcResultCognitiveDataDto>());

                var response = results.Select(SpcResultCognitiveMapper.ToGetSpcResultCognitiveDataDto);
                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching cognitive results for student ID {StudentId}", studentId);
                return StatusCode(500, new { message = "Internal server error occurred." });
            }
        }

        [HttpPut("update")]
        public async Task<IActionResult> Update([FromBody] UpdateSpcResultCognitiveDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var updated = await _service.UpdateResultAsync(dto);

                if (updated == null)
                    return NotFound(new { message = "Cognitive result not found for update." });

                var response = SpcResultCognitiveMapper.ToGetSpcResultCognitiveDto(updated);
                return Ok(response);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while updating cognitive result.");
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
                    return NotFound(new { message = "Cognitive result not found." });

                return Ok(new { message = "Cognitive result deleted successfully." });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while deleting cognitive result.");
                return StatusCode(500, new { message = "Internal server error occurred." });
            }
        }
    }
}


