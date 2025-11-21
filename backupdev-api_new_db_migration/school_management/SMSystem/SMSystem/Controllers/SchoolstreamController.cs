using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SMSystem.Entity.ModelDTO.stageDTO;
using SMSystem.Entity.ModelDTO.StreamDTO;
using SMSystem.Services.Interfaces;

namespace SMSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SchoolstreamController:ControllerBase
    {
        private readonly SchoolstreamInterface _streamInterface;
        public SchoolstreamController(SchoolstreamInterface streamInterface)
        {
            _streamInterface = streamInterface;
        }
        [HttpPost("create-stream")]
        public async Task<IActionResult> CreateStage([FromBody] CreatestreamDTO dto)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var result = await _streamInterface.AddstreamAsync(dto);
                return Ok(result);
            }
            catch (KeyNotFoundException ex)
            {
                return BadRequest(new { errorMessage = ex.Message });
            }
        }
        [HttpGet("get-stream-by-schoolId")]
        public async Task<IActionResult>Getallstreamschool(int schoolId)
        {   
            var result = await _streamInterface.GetAllStreamsAsync(schoolId);
            if (result == null || !result.Any())
            {
                return NotFound(new { message = $"No streams found for school." });
            }
            return Ok(result);
        }
        [HttpGet("get-stream-by-Id")]
        public async Task<IActionResult>Getbyidstream(int Id)
        {
            var result = await _streamInterface.GetStreambyId(Id);
            if (result == null)
            {
                return NotFound(new { message = $"No stream found for school." });
            }
            return Ok(result);
        }
        [HttpDelete("delete-stream/{id:int}")]
        public async Task<IActionResult> DeleteStage(int id)
        {
            try
            {
                var success = await _streamInterface.DeleteStageAsync(id);
                if (!success)
                    return NotFound(new { message = $"Stream with ID {id} not found." });

                return Ok(new { message = "Stream deleted successfully." });
            }
            // SQL Server FK violation = 547
            catch (DbUpdateException ex) when (ex.InnerException is Microsoft.Data.SqlClient.SqlException { Number: 547 })
            {
                return Conflict(new
                {
                    message = "You can’t delete this stream because students are assigned to it. Reassign or remove those students, then try again."
                });
            }
            catch
            {
                return StatusCode(500, new { message = "We couldn’t delete the stream right now. Please try again." });
            }
        }

        [HttpPut("update-stream")]
        public async Task<IActionResult> UpdateStream(
    int schoolId, int Id,
    [FromBody] UpdateStreamDTO dto)
        {
            try
            {
                var updatedStage = await _streamInterface.UpdateStreamAsync(schoolId, Id, dto);
                return Ok(updatedStage);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
        [HttpGet("export-stream-excel/{schoolId}")]
        public async Task<IActionResult> ExportdepartmentExcel(int schoolId)
        {
            var excelBytes = await _streamInterface.GeneratestreamExcelAsync(schoolId);
            return File(excelBytes,
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                $"StreamDetails_{schoolId}.xlsx");
        }

        [HttpGet("get-streams-by-academicstage")]
        public async Task<IActionResult> GetStreamsByAcademicStage(int academicStageId, int schoolId)
        {
            var result = await _streamInterface.GetStreamsByAcademicStageAsync(academicStageId, schoolId);

            if (result == null || !result.Any())
            {
                return NotFound(new { message = "No streams found for the selected academic stage." });
            }

            return Ok(result);
        }

    }
}
