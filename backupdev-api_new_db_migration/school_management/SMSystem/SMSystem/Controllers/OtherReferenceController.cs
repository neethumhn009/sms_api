using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.ModelDTO.OtherReferenceDTO;
using SMSystem.Entity.Models;
using SMSystem.Services.Interfaces;
using SMSystem.Services.Service.FileServices;
using System.Text.RegularExpressions;

namespace SMSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OtherReferenceController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly OtherReferenceInterface _OtherReferenceInterface;
        private readonly IFileService _fileService;
        private bool IsValidText(string input)
        {
            // Updated validation: Must contain at least one letter, allows alphanumeric and common special characters
            // Prevents entries that are only numbers or only special characters
            return !string.IsNullOrWhiteSpace(input) && 
                   Regex.IsMatch(input, @"^(?=.*[A-Za-z])[A-Za-z0-9\s&\-\.,'()_]+$") &&
                   !Regex.IsMatch(input, @"^[0-9\s]+$") && // Not only numbers and spaces
                   !Regex.IsMatch(input, @"^[\W_\s]+$");   // Not only special characters and spaces
        }

        public OtherReferenceController(ApplicationDbContext context, OtherReferenceInterface otherReferenceInterface, IFileService fileInterface)
        {
            _context = context;
            _OtherReferenceInterface = otherReferenceInterface;
            _fileService = fileInterface;

        }

        // GET: api/teacher
        [HttpGet("get-all-reference/{schoolId:int}")]
        public async Task<IActionResult> GetAllOtherReference([FromRoute] int schoolId)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var reference = await _OtherReferenceInterface.GetAllAsync(schoolId);
            var referenceDto = reference.Select(s => s.ToGetOtherReference());
            return Ok(referenceDto);
        }

        // GET: api/teacher/5
        [HttpGet("get-reference-by-id/{id:int}")]
        public async Task<IActionResult> GetOtherReference(int id)
        {
            /*
             * @ symbol before an identifier is used as an "identifier escape" to allow the use of keywords or other reserved identifiers as variable names, method names, etc.
             * This can be particularly useful when interacting with code or data that uses names that are otherwise reserved in C#
             */
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var txt = await _OtherReferenceInterface.GetOtherReferenceByIdAsync(id);

            if (txt == null)
            {
                return NotFound(new { message = "No data found" });
            }

            var referencDto = txt.ToGetOtherReference();
            return Ok(referencDto);
        }

        [HttpPost("create-reference")]
        public async Task<IActionResult> CreateOtherReference([FromForm] CreateOtherReferenceDTO reference)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            if (!IsValidText(reference.ReferenceTitle))
            {
                return BadRequest(new { message = "Invalid Reference Title. Must include at least one alphabet and cannot consist only of numbers or special characters." });
            }

            if (!IsValidText(reference.Author))
            {
                return BadRequest(new { message = "Invalid Author Name. Must include at least one alphabet and cannot consist only of numbers or special characters." });
            }
            // Check if a reference with the same title already exists
            bool titleExists = await _context.OtherReference
    .AnyAsync(r => r.ReferenceTitle == reference.ReferenceTitle &&
                   r.SchoolId == reference.SchoolId &&
                   r.DivisionId == reference.DivisionId &&r.ClassId==reference.ClassId&&r.SubjectId==reference.SubjectId&&
                   r.Author == reference.Author); // Ensures same title with different author gets saved

            if (titleExists)
            {
                return Conflict(new { message = "A reference with this title already exists." });
            }

            if (reference.Thumbnail?.Length > 1 * 1024 * 1024)
            {
                return StatusCode(StatusCodes.Status400BadRequest, "File size should not exceed 1 MB");
            }
            if (reference.File?.Length > 100 * 1024 * 1024)
            {
                return StatusCode(StatusCodes.Status400BadRequest, "File size should not exceed 100 MB");
            }
            var convertedReference = reference.ToCreateOtherReference();

            if (reference.Thumbnail != null)
            {

                string[] allowedFileExtentions = { ".jpg", ".jpeg", ".png" };
                string fileExtension = Path.GetExtension(reference.Thumbnail.FileName).ToLower();

                if (!allowedFileExtentions.Contains(fileExtension))
                {
                    return BadRequest(new { message = "Invalid thumbnail file type. Only jpg, png, jpeg, and pdf are allowed." });
                }
                string imageFolderName = $"OtherReference/Thumbnail/{reference.ReferenceTitle}";
                string createdImageName = await _fileService.SaveFileAsync(reference.Thumbnail, allowedFileExtentions, imageFolderName);
                convertedReference.Thumbnail = $"Uploads/{imageFolderName}/{createdImageName}";
            }
            if (reference.File != null)
            {
                string[] allowedFile2Extentions = { ".pdf", ".doc", ".docx", ".txt", ".mp4", ".avi", ".mkv", ".mov", ".jpg", ".jpeg", ".png" };
                string fileFolderName = $"OtherReference/ReferenceFile/{reference.ReferenceTitle}";
                string createdImage2Name = await _fileService.SaveFileAsync(reference.File, allowedFile2Extentions, fileFolderName);
                convertedReference.File = $"Uploads/{fileFolderName}/{createdImage2Name}";
            }

            var newReference = await _OtherReferenceInterface.CreateOtherReferenceAsync(convertedReference);

            if (newReference is null)
                return NotFound(new { message = "Please check the fields are valid" });

            return Ok(newReference.ToGetOtherReference());
        }

        [HttpPut("update-reference/{Id:int}")]
        public async Task<IActionResult> UpdateOtherReference([FromRoute] int Id, [FromForm] CreateOtherReferenceDTO reference)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            if (!IsValidText(reference.ReferenceTitle))
            {
                return BadRequest(new { message = "Invalid Reference Title. Must include at least one alphabet and cannot consist only of numbers or special characters." });
            }

            if (!IsValidText(reference.Author))
            {
                return BadRequest(new { message = "Invalid Author Name. Must include at least one alphabet and cannot consist only of numbers or special characters." });
            }

            // Check if another reference with the same title exists
            bool titleExists = await _context.OtherReference
                                            .AnyAsync(r => r.ReferenceTitle == reference.ReferenceTitle && r.SchoolId == reference.SchoolId && r.ReferenceId != Id&&
                                            r.ClassId==reference.ClassId&&r.DivisionId==reference.DivisionId&&
                                            r.SubjectId==reference.SubjectId);

            if (titleExists)
            {
                return Conflict(new { message = "A reference with this title already exists." });
            }
            if (reference.File?.Length > 100 * 1024 * 1024)
            {
                return StatusCode(StatusCodes.Status400BadRequest, "File size should not exceed 100 MB");
            }
            var convertedReference = reference.ToCreateOtherReference();
            if (reference.Thumbnail != null)
            {

                string[] allowedFileExtentions = { ".jpg", ".jpeg", ".png" };
                string imageFolderName = $"Thubmnail/{reference.ReferenceTitle}";
                string createdImageName = await _fileService.SaveFileAsync(reference.Thumbnail, allowedFileExtentions, imageFolderName);
                convertedReference.Thumbnail = $"Uploads/{imageFolderName}/{createdImageName}";
            }
            if (reference.File != null)
            {
                string[] allowedFile2Extentions = { ".pdf", ".doc", ".docx", ".txt", ".mp4", ".avi", ".mkv", ".mov", ".jpg", ".jpeg", ".png" };
                string fileFolderName = $"ReferenceFile/{reference.ReferenceTitle}";
                string createdImage2Name = await _fileService.SaveFileAsync(reference.File, allowedFile2Extentions, fileFolderName);
                convertedReference.File = $"Uploads/{fileFolderName}/{createdImage2Name}";
            }
            
            var stu = await _OtherReferenceInterface.UpdateOtherReferenceAsync(Id, convertedReference);

            if (stu is null)
                return NotFound(new { message = "No data found" });

            return Ok(stu.ToGetOtherReference());
        }

        // DELETE: api/teacher/5
        [HttpDelete("delete-reference/{id:int}")]
        public async Task<IActionResult> DeleteOtherReference(int id)
        {
            var cls = await _OtherReferenceInterface.DeleteOtherReferenceAsync(id);
            if (cls is null) return NotFound(new { message = "No data found" });
            return Ok(new { message = "teacher Deleted" });
        }

        [HttpGet("get-reference-by-class-division/{classId:int}/{divisionId:int}/{schoolId:int}")]
        public async Task<IActionResult> GetReferenceByClassAndDivision(int classId, int divisionId, int schoolId)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var references = await _OtherReferenceInterface.GetByClassAndDivisionAsync(classId, divisionId, schoolId);

            if (references == null || !references.Any())
            {
                return NotFound(new { message = "No data found for the specified class and division." });
            }

            var referenceDto = references.Select(r => r.ToGetOtherReference());
            return Ok(referenceDto);
        }

    }

}
