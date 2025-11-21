using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.AspNetCore.Mvc;
using OfficeOpenXml;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.ModelDTO.DepartmentDTO;
using SMSystem.Entity.ModelDTO.stageDTO;
using SMSystem.Entity.ModelDTO.StreamDTO;
using SMSystem.Entity.ModelDTO.SubjectDTO;
using SMSystem.Entity.Models;
using SMSystem.Entity.Models.Shared;
using SMSystem.Services.Interfaces;
using SMSystem.Services.Mappers;
using SMSystem.Services.Repository;


namespace SMSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SubjectController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly SubjectInterface _SubjectInterface;
        private readonly SchoolstreamInterface _streamInterface;
        private readonly AcademicstageInterface _StageInterface;
        private readonly Idepartment _dep;
        public SubjectController(ApplicationDbContext context, SubjectInterface SubjectInterface, SchoolstreamInterface streamInterface,
    AcademicstageInterface StageInterface,
    Idepartment dep)
        {
            _context = context;
            _SubjectInterface = SubjectInterface;
            _streamInterface = streamInterface;
            _StageInterface = StageInterface;
            _dep = dep;

        }

        // GET: api/Subjects
        [HttpGet("get-all-sub/{schoolId:int}")]
        public async Task<IActionResult> GetSubjects([FromRoute] int schoolId)
        {
            var Subject = await _SubjectInterface.GetAllAsync(schoolId);
            var SubjectDTO = Subject.Select(c => c.ToGetSubjectDTO());

            return Ok(SubjectDTO);
        }


        // GET: api/Subjects/5
        [HttpGet("get-sub-by-id/{id:int}")]
        public async Task<IActionResult> GetSubject(int id)
        {
            /*
             * @ symbol before an identifier is used as an "identifier escape" to allow the use of keywords or other reserved identifiers as variable names, method names, etc.
             * This can be particularly useful when interacting with code or data that uses names that are otherwise reserved in C#
             */
            var @Subject = await _SubjectInterface.GetSubjectByIdAsync(id);
            if (@Subject == null)
            {
                return NotFound(new { message = "No data found" });
            }
            var SubjectDTO = @Subject.ToGetSubjectDTO();

            return Ok(SubjectDTO);
        }

        // POST: api/Classes
        [HttpPost("create-sub")]
        public async Task<IActionResult> CreateSubject([FromBody] CreateSubjectDTO SubjectDto)
        {
            try
            {
                // Convering the response data into DTO for overposting or restricting the data for client
                // return tuype of the ToCreateClassesDTO Mapper is Class(Model)
                var subjectModel = SubjectDto.ToCreateSubjectDTO();

                await _SubjectInterface.CreateSubjectAsync(subjectModel, SubjectDto.streamadd); // Passing the converted model into ClassRepository

                return Ok(subjectModel.ToGetSubjectDTO()); //return the Created Object
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { errormessage = ex.Message });
            }
        }
        [HttpPut("update-sub/{id:int}")]
        public async Task<IActionResult> UpdateSubject(int id, [FromBody] UpdateSubjectDTO dto)
        {
            try
            {
                var updatedSubject = await _SubjectInterface.UpdateSubjectAsync(id, dto);

                if (updatedSubject == null)
                    return NotFound(new { message = "No data found" });

                return Ok(updatedSubject.ToGetSubjectDTO());
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { errormessage = ex.Message });
            }
        } //[HttpPut("update-practical-name")]
        //public async Task<IActionResult> UpdatePracticalName([FromBody] UpdatePracticalNameDTO dto)
        //{
        //    var result = await _SubjectInterface.UpdatePracticalNameAsync(dto.SubjectId, dto.SchoolId, dto.PracticalName);

        //    if (result != "success")
        //        return BadRequest(new { message = result });

        //    return Ok(new { message = "Practical name updated successfully." });
        //}

        // DELETE: api/Classes/5
        [HttpDelete("delete-sub/{id:int}")]
        public async Task<IActionResult> DeleteSubject(int id)
        {
            var cls = await _SubjectInterface.DeleteSubjectAsync(id);
            if (cls is null) return NotFound(new { message = "No data found" });
            return Ok(new { message = "Data deleted" });
        }

        [HttpPost("assign-subject-teacher/{subjectId:int}/{teacherId}")]
        public async Task<IActionResult> AssignSubjectToTeacher([FromRoute] int subjectId, [FromRoute] string teacherId)
        {
            try
            {
                var result = await _SubjectInterface.AssignSubjectToTeacherAsync(subjectId, teacherId);
                if (result is null) return NotFound(new { message = "No data found" });
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
        [HttpGet("get-subjects-by-academicstage/{academicStageId}")]
        public async Task<IActionResult> GetSubjectsByAcademicStage(int academicStageId)
        {
            var subjects = await _SubjectInterface.GetSubjectsByAcademicStageIdAsync(academicStageId);

            if (subjects == null || !subjects.Any())
                return NotFound(new { message = "No subjects found for the given Academic Stage." });

            return Ok(subjects);
        }
        [HttpGet("export-subject-excel/{schoolId}")]
        public async Task<IActionResult> ExportdepartmentExcel(int schoolId)
        {
            var excelBytes = await _SubjectInterface.GeneratesubjectExcelAsync(schoolId);
            return File(excelBytes,
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                $"SubjectDetails_{schoolId}.xlsx");
        }

        [HttpGet("download-subject-template/{schoolId}")]
        public async Task<IActionResult> DownloadSubjectTemplate(int schoolId)
        {
            var academicStages = await _StageInterface.GetAllStagesWithClassesAsync(schoolId);
            var departments = await _dep.GetDepartmentsBySchoolIdAsync(schoolId);
            var streams = await _streamInterface.GetAllStreamsAsync(schoolId);

            var subjectTypes = Enum.GetNames(typeof(SubjectTypeEnum)).ToList();
            var subjectCategories = Enum.GetNames(typeof(categorysubject)).ToList();

            var fileBytes = SubjectExcelTemplateHelper.GenerateSubjectTemplate(
                subjectTypes, subjectCategories, academicStages, departments, streams);

            return File(fileBytes,
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                $"Subject_Template_{schoolId}.xlsx");
        }


        [HttpPost("upload-subject-template")]
        public async Task<IActionResult> UploadSubjectTemplate(IFormFile file, [FromQuery] int schoolId)
        {
            if (file == null || file.Length == 0)
                return BadRequest(new { message = "No file uploaded." });

            var result = await _SubjectInterface.UploadSubjectTemplateAsync(file, schoolId);
            //return Ok(result);
            if (result.SuccessCount > 0)
            {
                return Ok(new
                {
                    message = "Subject data imported successfully.",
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

    }
}


public static class SubjectExcelTemplateHelper
{
    public static byte[] GenerateSubjectTemplate(
        List<string> subjectTypes,
        List<string> subjectCategories,
        List<GetStageDTO> academicStages,
        IEnumerable<GetDto> departments,
        List<GetStreamresponseDTO> streams)
    {
        ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

        using var package = new ExcelPackage();
        var ws = package.Workbook.Worksheets.Add("Subject_Template");

        // Headers
        string[] headers = {
            "Subject Code *", "Subject Name *", "Subject Type", "Subject Category",
            "Academic Stage *", "Department", "Stream"
        };

        for (int i = 0; i < headers.Length; i++)
        {
            //var cell = ws.Cells[1, i + 1]; // ✅ define cell first
            //cell.Value = headers[i];
            //cell.Style.Font.Bold = true;

            //// 🔴 Make required headers red
            //if (headers[i].Contains("*"))
            //    cell.Style.Font.Color.SetColor(System.Drawing.Color.Red);
            var headerText = headers[i];
            var cell = ws.Cells[1, i + 1];
            cell.Style.Font.Bold = true;

            if (headerText.Contains("*"))
            {
                var parts = headerText.Split('*');
                var rt = cell.RichText;

                // Normal text part
                rt.Add(parts[0].TrimEnd());

                // Red asterisk
                var redStar = rt.Add(" *");
                redStar.Color = System.Drawing.Color.Red;
            }
            else
            {
                cell.Value = headerText;
            }

            ws.Column(i + 1).AutoFit();
        }

        // Dropdown ranges
        var hidden = package.Workbook.Worksheets.Add("Lists");
        hidden.Hidden = eWorkSheetHidden.VeryHidden;

        // Fill dropdown data in hidden sheet
        AddList(hidden, "SubjectTypes", subjectTypes);
        AddList(hidden, "Categories", subjectCategories);
        AddList(hidden, "Stages", academicStages.Select(s => s.StageName));
        AddList(hidden, "Departments", departments.Select(d => d.DepartmentName));
        AddList(hidden, "Streams", streams.Select(s => s.StreamName));

        // Add Data Validation (dropdowns)
        AddDropdown(ws, 3, "Subject Type", "Lists!A2:A" + (subjectTypes.Count + 1));
        AddDropdown(ws, 4, "Subject Category", "Lists!B2:B" + (subjectCategories.Count + 1));
        AddDropdown(ws, 5, "Academic Stage", "Lists!C2:C" + (academicStages.Count + 1));
        AddDropdown(ws, 6, "Department", "Lists!D2:D" + (departments.Count() + 1));
        AddDropdown(ws, 7, "Stream", "Lists!E2:E" + (streams.Count + 1));

        ws.Cells[ws.Dimension.Address].AutoFitColumns();
        return package.GetAsByteArray();
    }

    private static void AddList(ExcelWorksheet sheet, string columnTitle, IEnumerable<string> values)
    {
        int col = sheet.Dimension?.Columns + 1 ?? 1;
        sheet.Cells[1, col].Value = columnTitle;
        int row = 2;
        foreach (var v in values)
        {
            sheet.Cells[row++, col].Value = v;
        }
    }

    private static void AddDropdown(ExcelWorksheet ws, int col, string header, string formula)
    {
        for (int row = 2; row <= 200; row++) // 200 rows default
        {
            var validation = ws.DataValidations.AddListValidation(ws.Cells[row, col].Address);
            validation.Formula.ExcelFormula = formula;
            validation.ShowErrorMessage = true;
            validation.ErrorTitle = "Invalid Value";
            validation.Error = $"Please select a valid {header}";
        }
    }
}
