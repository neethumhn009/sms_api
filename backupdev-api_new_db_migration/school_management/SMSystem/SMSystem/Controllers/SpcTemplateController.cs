using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NuGet.Protocol.Core.Types;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.ModelDTO.SpcTemplateDTO;
using SMSystem.Entity.Models;
using SMSystem.Entity.Models.Shared;
using SMSystem.Services.Interfaces;
using SMSystem.Services.Mappers;
using SMSystem.Services.Repository;
using SMSystem.Services.Service.FileServices;

namespace SMSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SpcTemplateController : ControllerBase
    {
        private readonly ISpcTemplateInterface _spcTemplateService;
        private readonly ILogger<SpcTemplateController> _logger;
        private readonly IFileService _fileService;
        private readonly ApplicationDbContext _context;

        public SpcTemplateController(ISpcTemplateInterface spcTemplateService,
            ILogger<SpcTemplateController> logger,
            IFileService fileService,
            ApplicationDbContext context)
        {
            _spcTemplateService = spcTemplateService;
            _logger = logger;
            _fileService = fileService;
            _context = context;
        }

        [HttpPost("create")]
        public async Task<IActionResult> Create([FromForm] CreateSpcTemplateDto dto) 
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                if (dto.ClassTemplates != null)
                {
                    foreach (var ct in dto.ClassTemplates)
                    {
                                
                        var classExists = await _context.Classes
                            .AnyAsync(c => c.ClassId == ct.ClassId && c.SchoolId == dto.SchoolId);

                        if (!classExists)
                        {
                            _logger.LogWarning("Invalid ClassId: {ClassId} for SchoolId: {SchoolId}", ct.ClassId, dto.SchoolId);
                            return BadRequest(new { message = $"Invalid ClassId: {ct.ClassId} for SchoolId: {dto.SchoolId}" });
                        }
                        var academicYearExists = await _context.AcademicYear
                            .AnyAsync(d => d.AcademicYearId == ct.AcademicYearId && d.SchoolId == dto.SchoolId);

                        if (!academicYearExists)
                        {
                            _logger.LogWarning("Invalid AcademicYearId: {AcademicYearId} for SchoolId: {SchoolId}", ct.AcademicYearId, dto.SchoolId);
                            return BadRequest(new { message = $"Invalid AcademicYearId: {ct.AcademicYearId} for SchoolId: {dto.SchoolId}" });
                        }
                    }
                }

                 
                var template = dto.ToCreateSpcTemplateDto(); 

                if (dto.AffLogos != null && dto.AffLogos.Any())
                {
                    var allowed = new[] { ".jpg", ".jpeg", ".png" };
                    string folder = $"template-logos/{dto.TemplateTitle}";

                    template.TemplateImages = new List<SpcTemplateImage>();

                    foreach (var file in dto.AffLogos)
                    {
                        string saved = await _fileService.SaveFileAsync(file, allowed, folder);
                        if (saved == null)
                        {
                            _logger.LogWarning("Invalid logo file format: {FileName}", file.FileName);
                            return BadRequest(new { message = "Invalid logo file format." });
                        }

                        template.TemplateImages.Add(new SpcTemplateImage
                        {
                            AffLogo = $"/Uploads/{folder}/{saved}"
                        });
                    }
                }

                var created = await _spcTemplateService.CreateSpcTemplateAsync(template);
                var response = created.ToGetSpcTemplateDto();

                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while creating template.");
                return StatusCode(500, "Internal server error occurred.");
            }
        }


        [HttpGet("{id}")]
        public async Task<IActionResult> GetTemplateById(int id)
        {
            try
            {
                var templateDto = await _spcTemplateService.GetSpcTemplateByIdAsync(id);
                return Ok(templateDto);
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex.Message);
                return NotFound(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while fetching template by ID.");
                return StatusCode(500, "Internal server error occurred.");
            }
        }


        [HttpGet("school/{schoolId}")]
        public async Task<IActionResult> GetTemplatesBySchoolId(int schoolId, [FromQuery] int? classId, [FromQuery] int? academicYearId, [FromQuery] TemplateStatus? status)
        {
            try
            {
                var templates = await _spcTemplateService.GetTemplatesBySchoolIdAsync(schoolId, classId, academicYearId, status);
                return Ok(templates);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while fetching templates for SchoolId: {SchoolId}, ClassId: {ClassId}, AcademicYearId: {AcademicYearId}",
                    schoolId, classId, academicYearId);
                return StatusCode(500, "Internal server error.");
            }
        }


        [HttpPut("update")]
        public async Task<IActionResult> UpdateTemplateWithFiles([FromForm] UpdateSpcTemplateDto dto)
        {
            if (dto == null || dto.TemplateId <= 0)
                return BadRequest(new { message = "Invalid template data" });

            try
            {
                var updated = await _spcTemplateService.UpdateTemplateAsync(dto);
                return Ok(new { message = "Template updated", templateId = updated.TemplateId });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error updating template", error = ex.Message });
            }
        }

        [HttpDelete("{templateId}")]
        public async Task<IActionResult> DeleteTemplate(int templateId)
        {
            try
            {
                var deleted = await _spcTemplateService.DeleteTemplateAsync(templateId);
                if (!deleted)
                    return NotFound(new { message = $"Template with ID {templateId} not found." });

                return Ok(new { message = "Template deleted successfully." });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while deleting template.");
                return StatusCode(500, new { message = "Internal server error occurred." });
            }
        }

        [HttpPut("publish/{id}")]
        public async Task<IActionResult> PublishTemplate(int id)
        {
            var result = await _spcTemplateService.PublishTemplateAsync(id);

            if (result == null)
                return NotFound(new { Message = "Template not found or deleted." });

            if (result == "Already Published")
                return Conflict(new { Message = "Template is already published." });


            return Ok(new { Message = "Template published successfully." });
        }

        [HttpGet("template-image-base64")]
        public async Task<IActionResult> GetTemplateImageBase64([FromQuery] string imageUrl)
        {
            if (string.IsNullOrWhiteSpace(imageUrl))
                return BadRequest(new { message = "Image URL is required." });

            // Remove domain if full URL
            if (imageUrl.StartsWith("http", StringComparison.OrdinalIgnoreCase))
            {
                var uri = new Uri(imageUrl);
                imageUrl = uri.AbsolutePath; // /Uploads/ExpenseReceipts/image%20102.jpg
            }

            imageUrl = Uri.UnescapeDataString(imageUrl); // Decode %20
            imageUrl = imageUrl.TrimStart('/');          // Uploads/ExpenseReceipts/image 102.jpg

            string path = Path.Combine(Directory.GetCurrentDirectory(), imageUrl);

            if (!System.IO.File.Exists(path))
                return NotFound(new { message = "Image not found.", resolvedPath = path });

            byte[] bytes = await System.IO.File.ReadAllBytesAsync(path);
            string base64 = Convert.ToBase64String(bytes);

            return Ok(new { base64Image = base64 });
        }


    }
}

