using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SMSystem.Entity.ModelDTO.stageDTO;
using SMSystem.Services.Interfaces;

namespace SMSystem.Controllers.Mobile
{
    [Route("api/[controller]")]
    [ApiController]
    public class AcademicstageController:ControllerBase
    {
        private readonly AcademicstageInterface _StageInterface;
        public AcademicstageController(AcademicstageInterface StageInterface)
        {
            _StageInterface = StageInterface;
        }
        [HttpPost("create-academic-stage")]
        public async Task<IActionResult> CreateStage([FromBody] CreatestageDTO dto)
        {
            try
            {
                if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _StageInterface.AddStageWithClassesAsync(dto);
            return Ok(result);
            }
            catch (KeyNotFoundException ex)
            {
                return BadRequest(new { errorMessage = ex.Message });
            }
        }
        [HttpGet("get-all-academic-stages")]
        public async Task<IActionResult> GetAllStagesWithClasses(int schoolId)
        {
            var result = await _StageInterface.GetAllStagesWithClassesAsync(schoolId);
            return Ok(result);
        }
        [HttpGet("get-academic-stage-by-Id")]
        public async Task<IActionResult>GetAcademicstagebyId(int Id)
        {
            var result = await _StageInterface.GetStageResponsebyId(Id);
            return Ok(result);
        }
        [HttpDelete("delete-stage/{stageId}")]
        public async Task<IActionResult> DeleteStage(int stageId)
        {

            try
            {
                var success = await _StageInterface.DeleteStageAsync(stageId);

                if (!success)
                    return NotFound(new { message = $"Stage with ID {stageId} not found." });

                return Ok(new { message = $"Stage  deleted successfully." });
            }
            catch (DbUpdateException ex)
            {
                // This usually means FK constraints prevented deletion
                return BadRequest(new
                {
                    message = "Unable to delete the stage because it is referenced in other records.",
                    //details = ex.InnerException?.Message ?? ex.Message
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "An unexpected error occurred while deleting the stage.",
                    details = ex.Message
                });
            }
        }
        [HttpPut("update-stage")]
        public async Task<IActionResult> UpdateStage(
    int schoolId,int Id,
    [FromBody] UpdateStageDTO dto)
        {
            try
            {
                var updatedStage = await _StageInterface.UpdateStageAsync(schoolId, Id, dto);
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
        [HttpGet("export-stage-excel/{schoolId}")]
        public async Task<IActionResult> ExportStageExcel(int schoolId)
        {
            var excelBytes = await _StageInterface.GenerateAcademicstageExcelAsync(schoolId);
            return File(excelBytes,
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                $"AcademicStageDetails_{schoolId}.xlsx");
        }
        [HttpGet("download-stage-import-template")]
        public async Task<IActionResult> DownloadStageImportTemplate(int schoolId)
        {
            var fileBytes = await _StageInterface.GenerateStageImportTemplateAsync(schoolId);
            return File(fileBytes,
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                "AcademicStageImportTemplate.xlsx");
        }

    }
}
