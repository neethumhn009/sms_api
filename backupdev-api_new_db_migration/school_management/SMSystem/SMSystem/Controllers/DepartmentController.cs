using Microsoft.AspNetCore.Mvc;
using SMSystem.Services.Interfaces;
using SMSystem.Entity.Models;
using SMSystem.Entity.ModelDTO.DepartmentDTO;
using SMSystem.Services.Repository;
using Microsoft.EntityFrameworkCore;

namespace SMSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DepartmentController:ControllerBase
    {
        private readonly Idepartment _dep;
        public DepartmentController(Idepartment dep)
        {
            _dep = dep;
        }
        [HttpPost("Add-department")]
        public async Task<IActionResult> AddDepartment(CreateDTO dto)
        {
            try
            {
                if (dto == null)
                    return BadRequest();

                var result = await _dep.AddDepartmentAsync(dto);
                return Ok(result);
            }
            catch (KeyNotFoundException ex)
            {
                return BadRequest(new { errorMessage = ex.Message });
            }        }
        [HttpGet("get-departments-of-school/{schoolId}")]
        public async Task<ActionResult<IEnumerable<GetDto>>> GetDepartmentsBySchoolId(int schoolId)
        {
            var departments = await _dep.GetDepartmentsBySchoolIdAsync(schoolId);

            if (!departments.Any())
                return NotFound($"No departments found for schoolId = {schoolId}");

            return Ok(departments);
        }
    

[HttpGet("get-departments-by-Id")]
public async Task<ActionResult<GetDto>> GetDepartmentsById(int Id)
{
    var departments = await _dep.GetDepartmentbyId(Id);

   
    return Ok(departments);
}
[HttpPut("update-department")]
        public async Task<ActionResult<GetDto>> UpdateDepartmentName(
    [FromQuery] int schoolId,
    [FromQuery] int departmentId,
    [FromBody] UpdateDepartmentNameDTO dto)
        {
            try
            {
                var updated = await _dep.UpdatedepartmentAsync(schoolId, departmentId, dto);
                return Ok(updated);
            }
            catch (KeyNotFoundException ex)
            {
                return BadRequest(new { errorMessage = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("{departmentId}")]
        public async Task<IActionResult> DeleteDepartment(int departmentId)
        {
            try
            {
                var success = await _dep.DeleteDepartmentAsync(departmentId);

                if (!success)
                    return NotFound(new { message = $"Department with ID {departmentId} not found." });

                return Ok(new { message = $"Department deleted successfully." });
            }
            catch (DbUpdateException ex)
            {
                // Likely a foreign key constraint violation
                return BadRequest(new
                {
                    message = "Unable to delete the department because it is referenced in other records.",
                    //details = ex.InnerException?.Message ?? ex.Message
                });
            }
            catch (Exception ex)
            {
                // Generic error handling
                return StatusCode(500, new
                {
                    message = "An unexpected error occurred while deleting the department.",
                    details = ex.Message
                });
            }
        }
        [HttpGet("export-department-excel/{schoolId}")]
        public async Task<IActionResult> ExportdepartmentExcel(int schoolId)
        {
            var excelBytes = await _dep.GenerateDepartmentExcelAsync(schoolId);
            return File(excelBytes,
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                $"DepartmentDetails_{schoolId}.xlsx");
        }

    }
}
