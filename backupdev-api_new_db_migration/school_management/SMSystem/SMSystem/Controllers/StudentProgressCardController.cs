using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SMSystem.Entity.ModelDTO.StudentProgressCardDTO;
using SMSystem.Services.Interfaces;

namespace SMSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentProgressCardController : ControllerBase
    {
        private readonly IStudentProgressCardInterface _service;
        private readonly ILogger<StudentProgressCardController> _logger;

        public StudentProgressCardController(IStudentProgressCardInterface service, ILogger<StudentProgressCardController> logger)
        {
            _service = service;
            _logger = logger;
        }

        [HttpGet("school/{schoolId}")]
        public async Task<IActionResult> GetStudentProgress(int schoolId, [FromQuery] StudentProgressQueryDto query)
        {
            try
            {
                if (schoolId <= 0)
                    return BadRequest("Invalid school ID");

                var progress = await _service.GetCombinedProgressBySchoolIdAsync(schoolId, query);
                return Ok(progress);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting progress for school {SchoolId}", schoolId);
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpGet("cognitive/school/{schoolId}")]
        public async Task<IActionResult> GetSchoolCognitiveProgress(int schoolId, [FromQuery] int? classId)
        {
            if (schoolId <= 0)
                return BadRequest("Invalid school ID");

            try
            {
                var result = await _service.GetSchoolCognitiveProgressAsync(schoolId, classId);
                return Ok(result);
            }
            catch (Exception ex)
            {
                
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpGet("competency/school/{schoolId}")]
        public async Task<IActionResult> GetSchoolCompetencyProgress(int schoolId, [FromQuery] int? classId)
        {
            if (schoolId <= 0)
                return BadRequest("Invalid school ID");

            try
            {
                var result = await _service.GetSchoolCompetencyProgressAsync(schoolId, classId);
                return Ok(result);
            }
            catch (Exception ex)
            {
               
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

    }
}

