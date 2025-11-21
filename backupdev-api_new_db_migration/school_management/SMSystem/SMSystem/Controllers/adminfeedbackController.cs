using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.DotNet.Scaffolding.Shared.Messaging;
using Microsoft.EntityFrameworkCore;
using NuGet.Protocol.Core.Types;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.ModelDTO.AdminsuggestionDto;
using SMSystem.Entity.ModelDTO.ParentSuggestionDTO;
using SMSystem.Entity.ModelDTO.TeacherSuggestionDTO;
using SMSystem.Entity.Models;
using SMSystem.Entity.Security;
using SMSystem.Services.Interfaces;
using SMSystem.Services.Mappers;
using SMSystem.Services.Service.FileServices;

namespace SMSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class adminfeedbackController : ControllerBase
    {
        private readonly UserManager<Applicationuser> _userManager;
        private readonly ApplicationDbContext _context;
        private readonly IFileService _fileService;
        private readonly SignInManager<Applicationuser> _signInManager;
        private readonly adminfeedbackInterface _adminfeedbackInterface;
        private readonly RoleManager<IdentityRole> _roleManager;

        public adminfeedbackController(UserManager<Applicationuser> userManager, ApplicationDbContext context, IFileService fileService, SignInManager<Applicationuser> signInManager, adminfeedbackInterface adminfeedbackInterface, RoleManager<IdentityRole> roleManager)
        {
            _userManager = userManager;
            _fileService = fileService;
            _context = context;
            _signInManager = signInManager;
            _adminfeedbackInterface = adminfeedbackInterface;
            _roleManager = roleManager;
        }
        //[HttpGet("suggestions/{schoolId:int}")]
        //public async Task<IActionResult> GetSuggestionsBySchool(int schoolId)
        //{
        //    try
        //    {
        //        var suggestions = await _adminfeedbackInterface.GetSuggestionsBySchoolIdAsync(schoolId);
        //        if (suggestions == null)
        //        {
        //            return NotFound(new { message = "No suggestions found for this school." });
        //        }

        //        return Ok(suggestions);
        //    }
        //    catch (Exception ex)
        //    {
        //        return StatusCode(StatusCodes.Status500InternalServerError, new { message = ex.Message });
        //    }
        //}
        [HttpGet("get-parent-suggestions-to-admins")]
        public async Task<IActionResult> GetSuggestionsToAdmins([FromQuery] int schoolId, [FromQuery] int academicyearId)
        {
            if (schoolId <= 0 || academicyearId <= 0)
            {
                return BadRequest(new { message = "Invalid SchoolId or AcademicYearId" });
            }

            var suggestions = await _adminfeedbackInterface.GetSuggestionsToAdminsAsync(schoolId, academicyearId);

            if (suggestions == null || !suggestions.Any())
            {
                return NotFound(new { message = "No suggestions found for admins." });
            }

            var result = suggestions.Select(s => s.ToGetParentSuggestionDTO()).ToList();

            return Ok(result);
        }
        [HttpGet("get-teacher-suggestions-to-admins")]
        public async Task<IActionResult> GetTeacherSuggestions([FromQuery] int schoolId, [FromQuery] int academicyearId)
        {
            if (schoolId <= 0 || academicyearId <= 0)
                return BadRequest(new { message = "SchoolId and AcademicYearId are required." });

            var suggestions = await _adminfeedbackInterface.GetSuggestionsForAdminAsync(schoolId, academicyearId);

            if (suggestions == null || !suggestions.Any())
                return NotFound(new { message = "No teacher suggestions found." });

            var result = suggestions.Select(s => s.ToGetTeacherSuggestionDTO()).ToList();

            return Ok(result);
        }
        [HttpPost("create-admin-suggestions")]
        public async Task<IActionResult> CreateAdminSuggestions([FromBody] CreateAdminSuggestionDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var created = await _adminfeedbackInterface.CreateAdminSuggestionsAsync(dto);
                var response = created.Select(s => new
                {
                    s.Id,
                    s.AdminId,
                    s.RecipientId,
                    s.Subject,
                    s.Message,
                    s.CreatedDate,
                    s.AcademicyearId,
                    s.SchoolId,
                    s.category
                });

                return Ok(response);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
        [HttpPost("save-reply")]
        public async Task<IActionResult> SaveReply([FromBody] CreateAdminReply dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var message = await _adminfeedbackInterface.replyadminsuggestions(dto);
                return Ok(new { message });
            }
            catch (ArgumentException ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }
        [HttpPost("mark-as-read")]
        public async Task<IActionResult> MarkAsRead([FromQuery] int suggestionId, [FromQuery] string senderId)
        {
            if (suggestionId <= 0 || string.IsNullOrWhiteSpace(senderId))
                return BadRequest(new { message = "Valid suggestionId and senderId are required." });

            // First, try finding a TeacherSuggestion that matches the given suggestionId and SenderId
            var teacherSuggestion = await _context.TeacherSuggestion
                .FirstOrDefaultAsync(s => s.Id == suggestionId && s.RecipientId == senderId);

            if (teacherSuggestion != null)
            {
                teacherSuggestion.IsRead = true;
                _context.TeacherSuggestion.Update(teacherSuggestion);
                await _context.SaveChangesAsync();
                return Ok(new { message = "Marked teacher suggestion as read." });
            }

            // Then try ParentSuggestion with matching suggestionId and SenderId
            var parentSuggestion = await _context.ParentSuggestion
                .FirstOrDefaultAsync(s => s.SuggestionId == suggestionId && s.ParentId == senderId);

            if (parentSuggestion != null)
            {
                parentSuggestion.IsRead = true;
                _context.ParentSuggestion.Update(parentSuggestion);
                await _context.SaveChangesAsync();
                return Ok(new { message = "Marked parent suggestion as read." });
            }

            return NotFound(new { message = "Suggestion not found for the given ID and sender." });
        }
        [HttpGet("get-teacherreply-to-admin")]
        public async Task<IActionResult> GetreplytoadminbyteacherAsync([FromQuery] string adminId)
        {
            if (string.IsNullOrWhiteSpace(adminId))
                return BadRequest(new { Message = "AdminId is required" });
            var result = await _adminfeedbackInterface.GetSuggestionsByAdminToTeachersAsync(adminId);
            if (!result.Any())
                return NotFound(new { Message = "No replies found for suggestions by admin" });
            return Ok(result);
        }
        [HttpGet("get-parentreply-to-admin")]
        public async Task<IActionResult> GetreplytoadminbyparentAsync([FromQuery] string adminId)
        {
            if (string.IsNullOrWhiteSpace(adminId))
                return BadRequest(new { Message = "AdminId is required" });
            var result = await _adminfeedbackInterface.GetsuggestionbyparenttoadminAsync(adminId);
            if (!result.Any())
                return NotFound(new { Message = "No replies found for suggestions by admin" });
            return Ok(result);
        }
    }



}

