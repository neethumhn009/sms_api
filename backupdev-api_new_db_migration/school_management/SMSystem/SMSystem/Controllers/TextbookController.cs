using Microsoft.AspNetCore.Mvc;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.ModelDTO.TextbookDTO;
using SMSystem.Entity.Models;
using SMSystem.Services.Interfaces;
using SMSystem.Services.Mappers;
using SMSystem.Services.Service.FileServices;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace SMSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TextbookController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly TextbookInterface _textbookInterface;
        private readonly IFileService _fileService;
        public TextbookController(ApplicationDbContext context, TextbookInterface textbookInterface, IFileService fileInterface)
        {
            _context = context;
            _textbookInterface = textbookInterface;
            _fileService = fileInterface;

        }

        // GET: api/teacher
        [HttpGet("get-all-textbook/{schoolId:int}")]
        public async Task<IActionResult> GetTextbooks([FromRoute] int schoolId)
        {
            var textbook = await _textbookInterface.GetAllAsync(schoolId);
            var textbookDto = textbook.Select(s => s.ToGetTextbook());
            return Ok(textbookDto);
        }

        // GET: api/teacher/5
        [HttpGet("get-textbook-by-id/{id:int}")]
        public async Task<IActionResult> GetTextbook(int id)
        {
            /*
             * @ symbol before an identifier is used as an "identifier escape" to allow the use of keywords or other reserved identifiers as variable names, method names, etc.
             * This can be particularly useful when interacting with code or data that uses names that are otherwise reserved in C#
             */
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var txt = await _textbookInterface.GetTextbookByIdAsync(id);

            if (txt == null)
            {
                return NotFound(new { message = "No data found" });
            }

            var textbookDTO = txt.ToGetTextbook();
            return Ok(textbookDTO);
        }

        [HttpPost("create-textbook")]
        public async Task<IActionResult> CreateTextbook([FromForm] CreateTextbookDTO textbook)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (textbook.File?.Length > 25 * 1024 * 1024)
            {
                return StatusCode(StatusCodes.Status400BadRequest, "File size should not exceed 25 MB");
            }

            var existingTextbooks = await _textbookInterface.FindByNameAndAuthorAsync(textbook.TextbookName, textbook.Author,textbook.ClassId,textbook.DivisionId);
            if (existingTextbooks != null)
            {
                return Conflict(new { message = "A textbook with the same name and author already exists." });
            }

            var convertedtextbook = textbook.ToCreateTextbook();
            if (textbook.Thumbnail != null)
            {
                string[] allowedFileExtensions = { ".jpg", ".jpeg", ".png" };

                string imageFolderName = $"Thumbnail/{textbook.TextbookName}";
                try
                {
                    string createdImageName = await _fileService.SaveFileAsync(textbook.Thumbnail, allowedFileExtensions, imageFolderName);
                    if (createdImageName == null) return BadRequest(new { message = $"Only {string.Join(", ", allowedFileExtensions)} are allowed for thumnail" });
                    convertedtextbook.Thumbnail = $"/Uploads/{imageFolderName}/{createdImageName}";
                }
                catch (Exception e)
                {
                    return BadRequest(new { message = e.Message });
                }
            }
            if (textbook.File != null)
            {
                string[] allowedFile2Extentions = { ".pdf", ".doc", ".docx" };

                string imageFolderName = $"File/{textbook.TextbookName}";
                try
                {
                    string createdImageName = await _fileService.SaveFileAsync(textbook.File, allowedFile2Extentions, imageFolderName);
                    if (createdImageName == null) return BadRequest(new { message = $"Only {string.Join(", ", allowedFile2Extentions)} are allowed for Document image" });
                    convertedtextbook.File = $"/Uploads/{imageFolderName}/{createdImageName}";
                }
                catch (Exception e)
                {
                    return BadRequest(new { message = e.Message });
                }
            }
            var newtextbook = await _textbookInterface.CreateTextbookAsync(convertedtextbook);

            if (newtextbook is null) return NotFound(new { message = "Please check the fields are valid" });

            return Ok(newtextbook.ToGetTextbook());
        }
        [HttpPut("update-textbook/{Id:int}")]
        public async Task<IActionResult> UpdateTextbook([FromRoute] int Id, [FromForm] updatetextbookdto textbookDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            if (textbookDto.File?.Length > 25 * 1024 * 1024)
            {
                return StatusCode(StatusCodes.Status400BadRequest, "File size should not exceed 25 MB");
            }

            var textbookModel = textbookDto.ToupdateTextbook();
            if (textbookDto.Thumbnail != null)
            {
                string[] allowedFileExtentions = [".jpg", ".jpeg", ".png"];
                string imageFolderName = $"Thumbnail/{textbookDto.TextbookName}";
                string fileExtension = Path.GetExtension(textbookDto.Thumbnail.FileName)?.ToLower();
                if (!allowedFileExtentions.Contains(fileExtension))
                {
                    return BadRequest("Invalid thumbnail file format. Allowed formats: .jpg, .jpeg, .png");
                }
                string createdImageName = await _fileService.SaveFileAsync(textbookDto.Thumbnail, allowedFileExtentions, imageFolderName);
                textbookModel.Thumbnail = $"/Uploads/{imageFolderName}/{createdImageName}";
            }
            if (textbookDto.File != null)
            {
                string[] allowedFile2Extentions = [".pdf", ".doc", ".docx", ".txt"];
                string fileFolderName = $"File/{textbookDto.TextbookName}";
                string fileExtension = Path.GetExtension(textbookDto.File.FileName)?.ToLower();
                if (!allowedFile2Extentions.Contains(fileExtension))
                {
                    return BadRequest("Invalid File format. Allowed formats: .pdf, .doc, .docx,.txt");
                }
                string createdImage2Name = await _fileService.SaveFileAsync(textbookDto.File, allowedFile2Extentions, fileFolderName);
                textbookModel.File = $"/Uploads/{fileFolderName}/{createdImage2Name}";

            }
            var stu = await _textbookInterface.UpdateTextbookAsync(Id, textbookModel);

            
            if (stu == null)
                return Conflict(new { message = "A textbook with the same name, author, class, and division already exists." });
            return Ok(stu.ToGetTextbook());
        }
        // DELETE: api/teacher/5
        [HttpDelete("delete-textbook/{id:int}")]
        public async Task<IActionResult> DeleteTextbook(int id)
        {
            var cls = await _textbookInterface.DeleteTextbookAsync(id);
            if (cls is null) return NotFound(new { message = "No data found" });
            return Ok(new { message = "Data deleted" });
        }
        [HttpGet("get-reference-by-class-division/{classId:int}/{divisionId:int}/{schoolId:int}")]
        public async Task<IActionResult> GetReferenceByClassAndDivision(int classId, int divisionId, int schoolId)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var references = await _textbookInterface.GetAllByClassAndDivisionAsync(classId, divisionId, schoolId);

            if (references == null || !references.Any())
            {
                return NotFound(new { message = "No data found for the specified class and division." });
            }

            var referenceDto = references.Select(r => r.ToGetTextbook());
            return Ok(referenceDto);
        }
    }
}
