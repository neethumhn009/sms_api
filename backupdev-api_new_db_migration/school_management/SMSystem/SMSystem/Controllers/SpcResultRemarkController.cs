using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SMSystem.Entity.ModelDTO.SpcResultRemarkDTO;
using SMSystem.Entity.Models;
using SMSystem.Services.Interfaces;
using SMSystem.Services.Mappers;

namespace SMSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SpcResultRemarkController : ControllerBase
    {
        private readonly ISpcTemplateInterface _spcTemplateInterface;
        private readonly ISpcResultRemarkInterface _resultRemarkInterface;
        private readonly ILogger<SpcResultRemarkController> _logger;

        public SpcResultRemarkController(ISpcTemplateInterface spcTemplateInterface,
            ISpcResultRemarkInterface resultRemarkInterface,
            ILogger<SpcResultRemarkController> logger)
        {
            _spcTemplateInterface = spcTemplateInterface;
            _resultRemarkInterface = resultRemarkInterface;
            _logger = logger;
        }

        [HttpPost("create")]
        public async Task<IActionResult> CreateRemark([FromBody] CreateSpcResultRemarkDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var template = await _spcTemplateInterface.GetSpcTemplateByIdAsync(dto.TemplateId);
                if (template == null || template.Remarks != true)
                {
                    return BadRequest(new { message = "Remarks section is not enabled in the selected template." });
                }

                var entity = SpcResultRemarkMapper.ToCreateSpcResultRemarkDto(dto);
                var exists = await _resultRemarkInterface.ExistsAsync(dto.StudentId, dto.AcademicYear);
                if (exists)

                    return Conflict(new { message = "Result already exists for this student and academic year." });

                var result = await _resultRemarkInterface.CreateRemarkAsync(entity);
                var response = SpcResultRemarkMapper.ToGetSpcResultRemarkDto(result);

                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while creating student progress remark.");
                return StatusCode(500, new { message = "Internal server error occurred." });
            }
        }

        [HttpGet("get/{studentId}")]
        public async Task<IActionResult> GetRemarksByStudent(int studentId, int academicYearId)
        {
            try
            {
                var remarks = await _resultRemarkInterface.GetRemarksAsync(studentId, academicYearId);

                if (remarks == null || !remarks.Any())
                {
                    return NotFound( new List<SpcStudentProgressResultRemark>());
                }

                var response = remarks.Select(SpcResultRemarkMapper.ToGetSpcResultRemarkDataDto);
                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while fetching remarks for student ID {StudentId}", studentId);
                return StatusCode(500, new { message = "Internal server error occurred." });
            }
        }

        [HttpPut("update")]
        public async Task<IActionResult> UpdateRemark([FromBody] UpdateSpcResultRemarkDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var updated = await _resultRemarkInterface.UpdateRemarkAsync(dto);

                if (updated == null)
                    return NotFound(new { message = "Remark not found for update." });

                var response = SpcResultRemarkMapper.ToGetSpcResultRemarkDto(updated);
                return Ok(response);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while updating student remark.");
                return StatusCode(500, new { message = "Internal server error occurred." });
            }
        }

        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> DeleteRemark(int id)
        {
            try
            {
                var success = await _resultRemarkInterface.DeleteRemarkAsync(id);

                if (!success)
                    return NotFound(new { message = "Remark not found." });

                return Ok(new { message = "Remark deleted successfully." });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while deleting remark.");
                return StatusCode(500, new { message = "Internal server error occurred." });
            }
        }
    }
}

