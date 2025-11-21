using Microsoft.AspNetCore.Mvc;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.ModelDTO.GradebookDTO;
using SMSystem.Entity.Models;
using SMSystem.Services.Interfaces;
using SMSystem.Services.Mappers;
using SMSystem.Services.Service.FileServices;

namespace SMSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GradebookController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly GradebookInterface _GradebookInterface;
        private readonly IFileService _fileService;
        public GradebookController(ApplicationDbContext context, GradebookInterface GradebookInterface, IFileService fileInterface)
        {
            _context = context;
            _GradebookInterface = GradebookInterface;
            _fileService = fileInterface;

        }

        // GET: api/teacher
        [HttpGet("get-all-Gradebook/{schoolId}")]
        public async Task<IActionResult> GetAllGradebook([FromRoute] int schoolId)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var textbook = await _GradebookInterface.GetAllAsync(schoolId);
            var textbookDto = textbook.Select(s => s.ToGetGradebook());
            return Ok(textbookDto);
        }

        // GET: api/teacher/5
        [HttpGet("get-gradebook-by-id/{id:int}")]
        public async Task<IActionResult> GetGradebook(int id)
        {
            /*
             * @ symbol before an identifier is used as an "identifier escape" to allow the use of keywords or other reserved identifiers as variable names, method names, etc.
             * This can be particularly useful when interacting with code or data that uses names that are otherwise reserved in C#
             */
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var txt = await _GradebookInterface.GetGradebookByIdAsync(id);

            if (txt == null)
            {
                return NotFound(new { message = "No data found" });
            }

            var textbookDTO = txt.ToGetGradebook();
            return Ok(textbookDTO);
        }

        [HttpPost("create-gradebook")]
        public async Task<IActionResult> CreateGradebook([FromForm] CreateGradebookDTO gradebook)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var convertedGradebook = gradebook.ToCreateGradebook();

            if (gradebook.BackgroundImage != null)
            {
                string[] allowedFileExtensions = [".jpg", ".jpeg", ".png"];
                string imageFolderName = $"Gradebook/{gradebook.CertificateName}";
                string createdImageName = await _fileService.SaveFileAsync(gradebook.BackgroundImage, allowedFileExtensions, imageFolderName);
                convertedGradebook.BackgroundImage = $"Uploads/{imageFolderName}/{createdImageName}";
            }

            try
            {
                var newGradebook = await _GradebookInterface.CreateGradebookAsync(convertedGradebook);
                return Ok(newGradebook.ToGetGradebook());
            }
            catch (Exception ex)
            {
                return Conflict(new { message = ex.Message });
            }
        }

        [HttpPut("update-gradebook/{Id:int}")]
        public async Task<IActionResult> UpdateGradebook([FromRoute] int Id, [FromForm] CreateGradebookDTO gradeBook)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var convertedGradebook = gradeBook.ToCreateGradebook();

            if (gradeBook.BackgroundImage != null)
            {
                string[] allowedFileExtensions = [".jpg", ".jpeg", ".png"];
                string imageFolderName = $"Gradebook/{gradeBook.CertificateName}";
                string createdImageName = await _fileService.SaveFileAsync(gradeBook.BackgroundImage, allowedFileExtensions, imageFolderName);
                convertedGradebook.BackgroundImage = $"Uploads/{imageFolderName}/{createdImageName}";
            }

            try
            {
                var updatedGradebook = await _GradebookInterface.UpdateGradebookAsync(Id, convertedGradebook);
                if (updatedGradebook is null) return NotFound(new { message = "No data found" });

                return Ok(updatedGradebook.ToGetGradebook());
            }
            catch (Exception ex)
            {
                return Conflict(new { message = ex.Message });
            }
        }

        // DELETE: api/teacher/5
        [HttpDelete("delete-Gradebook/{id:int}")]
        public async Task<IActionResult> DeleteGradebook(int id)
        {
            var cls = await _GradebookInterface.DeleteGradebookAsync(id);
            if (cls is null) return NotFound(new { message = "No data found" });
            return Ok(new { message = "teacher Deleted" });
        }
        [HttpGet("get-gradebook-by-examid/{examid:int}")]
        public async Task<IActionResult> GetGradebookbyexam(int examid)
        {
            /*
             * @ symbol before an identifier is used as an "identifier escape" to allow the use of keywords or other reserved identifiers as variable names, method names, etc.
             * This can be particularly useful when interacting with code or data that uses names that are otherwise reserved in C#
             */
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var txt = await _GradebookInterface.GetGradebookbyexamidAsync(examid);

            if (txt == null)
            {
                return NotFound(new { message = "gradebook for this examid" });
            }

            var textbookDTO = txt.ToGetGradebook();
            return Ok(textbookDTO);
        }

        [HttpPut("update-gradebook-status/{gradebookId}")]
        public async Task<IActionResult> UpdatePublishStatus(int gradebookId, [FromBody] PublishStatusDto publishStatusDto)
        {
            try
            {
                var status = (Gradebook.PublishGradebook)Enum.Parse(typeof(Gradebook.PublishGradebook), publishStatusDto.PublishGradebook, true);

                var updated = await _GradebookInterface.UpdatePublishGradebookAsync(gradebookId, status);

                if (!updated)
                {
                    return NotFound(new { message = "Gradebook not found." });
                }

                return Ok(new { message = $"Publish status updated to {status} successfully." });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }

        [HttpGet("get-student-gradebook/{studentId}/{examId}")]
        public async Task<IActionResult> GetStudentGradeBook([FromRoute] int studentId, [FromRoute] int examId)
        {
            var result = await _GradebookInterface.GetStudentGradeBook(studentId, examId);
            if (result == null) return NotFound(new { message = "No data found" });
            return Ok(result);
        }

        [HttpGet("get-students-with-exam-details/{gradebookId:int}")]
        public async Task<IActionResult> GetStudentsWithExamDetails(int gradebookId)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var studentsWithExamDetails = await _GradebookInterface.GetStudentsWithExamDetailsAsync(gradebookId);

            if (studentsWithExamDetails == null || !studentsWithExamDetails.Any())
            {
                return NotFound(new { message = "No students found for the given gradebook." });
            }

            return Ok(studentsWithExamDetails);
        }

        [HttpGet("parent-gradebook/{studentId}")]
        public async Task<IActionResult> GetParentGradebook(int studentId)
        {
            var gradebook = await _GradebookInterface.GetParentGradebookViewAsync(studentId);

            if (gradebook == null)
            {
                return NotFound(new { message = "No data found for the student." });
            }

            return Ok(gradebook);
        }


        [HttpGet("get-gradebook-by-studentId/{studentId:int}")]
        public async Task<IActionResult> GetGradebookbyStudentId(int studentId)
        {

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var txt = await _GradebookInterface.GetGradebookByStudentIdAsync(studentId);

            if (txt == null)
            {
                return NotFound(new { message = "No data found" });
            }

            var textbookDTO = txt.ToGetGradebook();
            return Ok(textbookDTO);
        }


    }
}
