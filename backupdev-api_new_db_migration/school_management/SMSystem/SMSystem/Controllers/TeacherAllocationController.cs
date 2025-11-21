using DocumentFormat.OpenXml.InkML;
using Microsoft.AspNetCore.Mvc;
using NuGet.Protocol.Core.Types;
using OfficeOpenXml.Style;
using OfficeOpenXml;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.ModelDTO.AllocateTeacherDTO;
using SMSystem.Entity.Models;
using SMSystem.Services.Common.Exceptions;
using SMSystem.Services.Dtos.TeacherAllocation;
using SMSystem.Services.Interfaces;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace SMSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TeacherAllocationController : ControllerBase
    {

        private readonly IAllocateTeacher _teacherAllocation;
        private readonly ApplicationDbContext _context;

        public TeacherAllocationController(IAllocateTeacher teacherAllocation, ApplicationDbContext context)
        {
            _teacherAllocation = teacherAllocation;
            _context = context;

        }

        [HttpGet("get-all-teachers-allocation/{schoolId:int}")]
        public async Task<IActionResult> GetAllTeacherAllocation([FromRoute] int schoolId, [FromQuery] int? academicYearId)
        {
            var allocations = await _teacherAllocation.GetAllTeacherAllocationsAsync(schoolId, academicYearId);
            if (!allocations.Any()) return Ok(new { message = "No data found" });
            return Ok(allocations);
        }

        [HttpGet("get-teacher-allocation/{teacherId}/{schoolId:int}")]
        public async Task<IActionResult> GetTeacherAllocations([FromRoute] string teacherId, [FromRoute] int schoolId, [FromQuery] int? academicYearId)
        {
            var allocation = await _teacherAllocation.GetTeacherAllocationsAsync(teacherId, schoolId, academicYearId);
            if (!allocation.Any()) return Ok(new { message = "No data found" });
            return Ok(allocation);
        }

        [HttpGet("get-all-subject-teacher-allocation-flat/{schoolId:int}/{academicYearId:int}")]
        [ProducesResponseType(typeof(List<SubjectTeacherAllocationFlatViewDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAllTeacherAllocationsFlat([FromRoute] int schoolId,
            [FromRoute] int academicYearId)
        {
            var allocations = await _teacherAllocation.GetAllTeacherAllocationsFlatAsync(schoolId, academicYearId);
            return Ok(allocations);
        }

        [HttpPost("allocate-teachers-bulk/{schoolId}")]
        public async Task<IActionResult> AllocateTeachersBulk([FromBody] AllocateTeacherBulkPOSTDto bulkDto, [FromRoute] int schoolId)
        {
            try
            {
                var allocations = await _teacherAllocation.AllocateTeachersBulkAsync(bulkDto, schoolId);

                var response = allocations.Select(a => new
                {
                    AllocationId = a.AllocationId,
                    TeacherId = a.TeacherId,
                    ClassId = a.ClassId,
                    DivisionId = a.DivisionId,
                    SubjectId = a.SubjectId
                });

                return Ok(response);
            }
            catch (KeyNotFoundException ex)
            {

                return Conflict(new { message = ex.Message });

            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status409Conflict, new { message = ex.Message });
            }
        }



        [HttpPut("update-teacher-allocation/{allocationId:int}/{schoolId:int}")]
        public async Task<IActionResult> UpdateTeacherAllocationAsync([FromRoute] int allocationId, [FromRoute] int schoolId, AllocateTeacherPOSTDto allocateTeacherDto)
        {
            try
            {
                var updatedAllocation = await _teacherAllocation.UpdateTeacherAllocationsAsync(allocateTeacherDto, allocationId, schoolId);
                if (updatedAllocation == null) return Ok(new { message = "Allocation failed please try again" });

                var response = new
                {
                    TeacherId = updatedAllocation.TeacherId,
                    TeacherFirstName = updatedAllocation.Teacher?.FirstName,
                    TeacherLastName = updatedAllocation.Teacher?.LastName,
                    ClassId = updatedAllocation.ClassId,
                    ClassName = updatedAllocation.Class?.Name,
                    DivisionId = updatedAllocation.DivisionId,
                    DivisionName = updatedAllocation.Division?.Name,
                    SubjectId = updatedAllocation.SubjectId,
                    SubjectName = updatedAllocation.Subject?.Name,
                    AcademicYearId = updatedAllocation.AcademicYearId,
                };
                return Ok(response);
            }
            catch (AlreadyAssignedExistsException ex)
            {
                return Ok(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status400BadRequest, new { message = ex.Message });
            }

        }

        [HttpDelete("delete-allocation/{allocationId}")]
        public async Task<IActionResult> DeleteTeacherAllocation([FromRoute] int allocationId)
        {
            try
            {
                var allocation = await _context.TeacherAllocations.FindAsync(allocationId);
                if (allocation == null)
                    return NotFound(new { message = "Teacher allocation not found" });

                _context.TeacherAllocations.Remove(allocation);
                await _context.SaveChangesAsync();

                return Ok(new { message = "Teacher allocation deleted successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { message = ex.Message });
            }
        }
        [HttpGet("teacher-class-list")]
        public async Task<IActionResult> GetTeacherAllocations([FromQuery]
            string teacherId,
            [FromQuery] int academicYearId)
        {
            if (string.IsNullOrWhiteSpace(teacherId))
                return BadRequest("Invalid teacher ID");

            if (academicYearId <= 0)
                return BadRequest("Invalid academic year ID");

            var result = await _teacherAllocation.GetTeacherAllocationsWithClassTeacherFlagAsync(teacherId, academicYearId);
            return Ok(result);
        }
        [HttpGet("teacher-classes-subjects-count/{teacherId}/{academicyearId}")]
        public async Task<IActionResult> GetTeacherAllocationCount(string teacherId, int academicyearId)
        {
            var result = await _teacherAllocation.GetTeacherAllocationCountAsync(teacherId, academicyearId);
            return Ok(result);
        }
        [HttpGet("active-homeworks")]
        public async Task<IActionResult> GetActiveHomeworks([FromQuery] string teacherId, [FromQuery] int academicYearId)
        {
            var result = await _teacherAllocation.GetActiveHomeworkCountAsync(teacherId, academicYearId);
            return Ok(result);
        }

        [HttpGet("teacher-classsubject-student-count")]
        public async Task<IActionResult> GetClassSubjectStudentCount(string teacherId, int academicYearId)
        {
            var result = await _teacherAllocation.GetTeacherClassSubjectStudentCountAsync(teacherId, academicYearId);
            return Ok(result);
        }

        [HttpGet("teacher-class-student-count")]
        public async Task<IActionResult> GetClassStudentCount(string teacherId, int academicYearId)
        {
            var result = await _teacherAllocation.GetTeacherClassStudentCountAsync(teacherId, academicYearId);
            return Ok(result);
        }

        [HttpGet("download-teacher-allocation-template/{schoolId}")]
        public async Task<IActionResult> DownloadTeacherAllocationTemplate(int schoolId)
        {
            var fileContent = await _teacherAllocation.GenerateTeacherAllocationTemplateAsync(schoolId);
            var fileName = "Teacher_Allocation_Template.xlsx";
            var contentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
            return File(fileContent, contentType, fileName);
        }

        [HttpPost("upload-teacher-allocation/{schoolId}/{academicYearId}")]
        public async Task<IActionResult> importTeacherAllocation( IFormFile file, [FromRoute] int schoolId,
    [FromRoute] int academicYearId)
        {
            if (file == null || file.Length == 0)
                return BadRequest(new { message = "File is required" });
            try
            {
                var result = await _teacherAllocation.ImportTeacherAllocationsAsync(file, schoolId, academicYearId);
                if (result.SuccessCount > 0)
                {
                    return Ok(new
                    {
                        message = "Teacher allocation imported successfully.",
                        successCount = result.SuccessCount,
                        failedCount = result.FailedCount,
                        errors = result.Errors
                    });
                }
                else
                {
                    return BadRequest(new
                    {
                        message = "Import failed. No records were added.",
                        successCount = result.SuccessCount,
                        failedCount = result.FailedCount,
                        errors = result.Errors
                    });
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }


        [HttpGet("download-teacher-allocation-report")]
        public async Task<IActionResult> DownloadTeacherAllocationReport(int schoolId, int? academicYearId)
        {
            var allocations = await _teacherAllocation.GetAllTeacherAllocationsAsync(schoolId, academicYearId);

            if (allocations == null || !allocations.Any())
                return NotFound(new { message = "No teacher allocation data found." });

            var fileBytes = TeacherAllocationReportHelper.GenerateTeacherAllocationReport(allocations);
            var fileName = $"Teacher_Allocation_Report.xlsx";

            return File(fileBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
        }

        // DELETE api/<TeacherAllocationController>/5
        //[HttpDelete("{id}")]
        //public void Delete(int id)
        //{
        //}
    }
}
public static class TeacherAllocationReportHelper
{
    public static byte[] GenerateTeacherAllocationReport(List<AllocateTeacherGETDto> allocations)
    {
        ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
        using var package = new ExcelPackage();
        var ws = package.Workbook.Worksheets.Add("Teacher_Allocation_Report");

        // ---- Headers ----
        string[] headers = { "Subject", "Academic Stage", "Class", "Division", "Teacher" };

        for (int i = 0; i < headers.Length; i++)
        {
            var cell = ws.Cells[1, i + 1];
            cell.Value = headers[i];
            cell.Style.Font.Bold = true;
            cell.Style.Fill.PatternType = ExcelFillStyle.Solid;
            cell.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightGray);
            cell.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            ws.Column(i + 1).AutoFit();
        }

        // ---- Data Rows ----
        int row = 2;
        foreach (var allocation in allocations)
        {
            string teacherFullName = $"{allocation.TeacherFirstName} {allocation.TeacherMiddleName} {allocation.TeacherLastName}".Trim();

            foreach (var classAlloc in allocation.Allocations)
            {
                foreach (var subject in classAlloc.Subjects)
                {
                    ws.Cells[row, 1].Value = subject.SubjectName;                 // Subject
                    ws.Cells[row, 2].Value = classAlloc.AcademicStageName ?? "-"; // Academic Stage
                    ws.Cells[row, 3].Value = classAlloc.ClassName ?? "-";         // Class
                    ws.Cells[row, 4].Value = classAlloc.DivisionName ?? "-";      // Division
                    ws.Cells[row, 5].Value = teacherFullName;                     // Teacher
                    row++;
                }
            }
        }

        ws.Cells[ws.Dimension.Address].AutoFitColumns();
        ws.View.FreezePanes(2, 1); // Freeze header row
        return package.GetAsByteArray();
    }
}
