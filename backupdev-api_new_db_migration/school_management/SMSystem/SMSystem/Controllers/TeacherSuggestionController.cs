using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SMSystem.Entity.DatabaseContext;
using Microsoft.EntityFrameworkCore;
using SMSystem.Entity.ModelDTO.ParentSuggestionDTO;
using SMSystem.Entity.Models;
using SMSystem.Entity.Security;
using SMSystem.Services.Interfaces;
using SMSystem.Services.Mappers;
using SMSystem.Services.Service.FileServices;
using SMSystem.Entity.ModelDTO.TeacherSuggestionDTO;
using Humanizer;
using SMSystem.Entity.Models.Shared;
using Microsoft.DotNet.Scaffolding.Shared.Messaging;
using NuGet.Protocol.Core.Types;
using SMSystem.Services.Repository;

namespace SMSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TeacherSuggestionController : ControllerBase
    {
        private readonly UserManager<Applicationuser> _userManager;
        private readonly ApplicationDbContext _context;
        private readonly IFileService _fileService;
        private readonly SignInManager<Applicationuser> _signInManager;
        private readonly ITeacherSuggestion _teacherSuggestionInterface;
        private readonly RoleManager<IdentityRole> _roleManager;


        public TeacherSuggestionController(UserManager<Applicationuser> userManager, ApplicationDbContext context, IFileService fileService, SignInManager<Applicationuser> signInManager, ITeacherSuggestion teacherSuggestionInterface, RoleManager<IdentityRole> roleManager)
        {
            _userManager = userManager;
            _fileService = fileService;
            _context = context;
            _signInManager = signInManager;
            _teacherSuggestionInterface = teacherSuggestionInterface;
            _roleManager = roleManager;
        }

        [HttpPost("create-TeacherSuggestion")]
        public async Task<IActionResult> CreateTeacherSuggestion([FromForm] CreateTeacherSuggestionDTO dto)
        {
            try
            {
                if (dto.RecipientIds == null || !dto.RecipientIds.Any())
                    return BadRequest(new { message = "At least one RecipientId is required." });

                if (dto.RecipientIds.Contains(dto.TeacherId))
                    return BadRequest(new { message = "RecipientId and TeacherId must be different." });

                //  Validate School
                var schoolExists = await _context.Schools.AnyAsync(s => s.Id == dto.schoolId);
                if (!schoolExists)
                    return BadRequest(new { message = "Invalid SchoolId." });

                //  Validate Academic Year belongs to School
                var academicYearValid = await _context.AcademicYear
                    .AnyAsync(a => a.AcademicYearId == dto.academicyearId && a.SchoolId == dto.schoolId);

                if (!academicYearValid)
                    return BadRequest(new { message = "AcademicYear does not belong to the provided SchoolId." });

                //  Validate Teacher
                var teacher = await _context.Teacher
                    .Include(t => t.School)
                    .FirstOrDefaultAsync(t => t.Id == dto.TeacherId);

                if (teacher == null)
                    return BadRequest(new { message = "TeacherId does not exist." });

                if (teacher.SchoolId != dto.schoolId)
                    return BadRequest(new { message = "Teacher does not belong to the specified SchoolId." });

                //  Validate recipients (users and roles)
                var validUserIds = new List<string>();

                foreach (var recipientId in dto.RecipientIds)
                {
                    // Check if it's a user
                    var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == recipientId);
                    if (user != null)
                    {
                        if (user.SchoolId != dto.schoolId)
                        {
                            return BadRequest(new { message = $"Recipient '{user.UserName}' does not belong to SchoolId {dto.schoolId}." });
                        }
                        validUserIds.Add(user.Id);
                        continue;
                    }

                    // If it's a role ID or name
                    var roleName = await _context.Roles
                        .Where(r => r.Id == recipientId || r.Name == recipientId)
                        .Select(r => r.Name)
                        .FirstOrDefaultAsync();

                    if (roleName == null)
                        return BadRequest(new { message = $"Role '{recipientId}' does not exist." });

                    var usersInRole = await _userManager.GetUsersInRoleAsync(roleName);
                    foreach (var roleUser in usersInRole)
                    {
                        if (roleUser.SchoolId != dto.schoolId)
                        {
                            return BadRequest(new { message = $"User '{roleUser.UserName}' in role '{roleName}' does not belong to SchoolId {dto.schoolId}." });
                        }
                        validUserIds.Add(roleUser.Id);
                    }
                }

                //  Remove duplicates and teacherId
                validUserIds = validUserIds.Distinct().Where(id => id != dto.TeacherId).ToList();

                var createdSuggestions = new List<TeacherSuggestion>();

                foreach (var userId in validUserIds)
                {
                    var recipientUser = await _context.Users.FindAsync(userId);
                    if (recipientUser == null)
                        continue;

                    var roles = await _userManager.GetRolesAsync(recipientUser);

                    //  Case 1: If Parent → StudentId is REQUIRED
                    if (roles.Contains("Parent"))
                    {
                        if (dto.studentId == null)
                            return BadRequest(new { message = $"StudentId is required when sending suggestion to parent '{recipientUser.UserName}'." });

                        var isLinked = await _context.ParentStudents
                            .AnyAsync(ps => ps.StudentId == dto.studentId && ps.ParentId == userId);

                        if (!isLinked)
                            return BadRequest(new { message = $"StudentId {dto.studentId} is not linked to parent '{recipientUser.UserName}'." });
                    }
                    else
                    {
                        //  Case 2: Not a parent → StudentId should NOT be present
                        if (dto.studentId != null)
                            return BadRequest(new { message = $"StudentId should not be provided when recipient '{recipientUser.UserName}' is not a parent." });
                    }

                    //  Create and Save Suggestion
                    var suggestion = dto.ToTeacherSuggestionModel(userId);
                    suggestion.studentId = roles.Contains("Parent") ? dto.studentId : null;

                    await _teacherSuggestionInterface.CreateTeacherSuggestionAsync(suggestion);
                    createdSuggestions.Add(suggestion);

                    //  Create Notification
                    if (roles.Contains("Parent"))
                    {
                        string studentName = "your child";

                        if (dto.studentId.HasValue)
                        {
                            var student = await _context.Students
                                .FirstOrDefaultAsync(s => s.StudentId == dto.studentId.Value);

                            if (student != null)
                            {
                                studentName = student.FirstName;

                                if (!string.IsNullOrWhiteSpace(student.MiddelName))
                                    studentName += $" {student.MiddelName}";

                                if (!string.IsNullOrWhiteSpace(student.LastName))
                                    studentName += $" {student.LastName}";
                            }
                        }
                        var notification = new Notification
                        {
                            Title = $"New Suggestion from Teacher for {studentName}",

                            Message = $"You have received a new suggestion from teacher regarding {dto.Subject}",
                            CreatedAt = DateTime.UtcNow,
                            IsRead = false,
                            ParentId = userId,
                            Sender = dto.TeacherId,

                        };

                        await _context.Notifications.AddAsync(notification);
                    }
                    
                }



                //  Prepare RecipientName and TeacherName mapping
                var recipientIds = createdSuggestions.Select(s => s.RecipientId).Distinct().ToList();

                var userMap = await _context.Users
                    .Where(u => recipientIds.Contains(u.Id))
                    .ToDictionaryAsync(u => u.Id, u =>
                        string.Join(" ", new[] { u.FirstName, u.MiddleName, u.LastName }
                            .Where(p => !string.IsNullOrWhiteSpace(p)))
                    );

                var teacherName = string.Join(" ", new[] {
        teacher.FirstName,
        teacher.MiddleName,
        teacher.LastName
    }.Where(p => !string.IsNullOrWhiteSpace(p)));

                //  Return  response
                var response = createdSuggestions.Select(s => new
                {
                    s.Id,
                    s.RecipientId,
                    RecipientName = userMap.ContainsKey(s.RecipientId) ? userMap[s.RecipientId] : "",
                    s.TeacherId,
                    TeacherName = teacherName,
                    s.Subject,
                    s.Message,
                    s.CreatedDate,
                    s.category,
                    s.AcademicyearId,
                    s.SchoolId
                });
                await _context.SaveChangesAsync();

                return Ok(response);

            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "Internal Server Error",
                    detail = ex.Message
                });

            }
        }

[HttpGet("get-parent-suggestions-for-teacher")]
        public async Task<IActionResult> GetSuggestionsForTeacher([FromQuery] int academicYearId, [FromQuery] string teacherId)
        {
            if (string.IsNullOrWhiteSpace(teacherId) || academicYearId <= 0)
                return BadRequest(new { message = "TeacherId and AcademicYearId are required." });

            var suggestions = await _teacherSuggestionInterface.GetSuggestionsForTeacherAsync(academicYearId, teacherId);

            if (!suggestions.Any())
                return NotFound(new { message = "No suggestions found for this teacher." });

            var result = suggestions.Select(s => s.ToGetParentSuggestionDTO()).ToList();

            return Ok(result);
        }
        [HttpGet("Get-admin-suggestions-to-teacher")]
        public async Task<IActionResult> GetAdminSuggestionsToTeacher([FromQuery] string teacherId, [FromQuery] int academicYearId)
        {
            if (string.IsNullOrEmpty(teacherId) || academicYearId <= 0)
                return BadRequest(new { message = "Both teacherId and academicYearId are required." });

            var suggestions = await _teacherSuggestionInterface.GetAdminSuggestionsForTeacherAsync(teacherId, academicYearId);

            if (!suggestions.Any())
                return NotFound(new { message = "No suggestions found for the specified teacher and academic year." });
            var adminIds = suggestions.Select(s => s.AdminId).Distinct().ToList();

            // Fetch admin names from Applicationuser table
            var admins = await _context.Users
                .Where(u => adminIds.Contains(u.Id))
                .ToDictionaryAsync(
                    u => u.Id,
                    u => $"{u.FirstName} {(string.IsNullOrWhiteSpace(u.MiddleName) ? "" : u.MiddleName + " ")}{u.LastName}"
                );


            var result = suggestions.Select(s => new
            {
                s.Id,
                s.Subject,
                s.Message,
                s.AdminId,
                s.CreatedDate,
                s.IsRead,
                s.category,
                s.AcademicyearId,
                RecipientName = s.Recipient != null
                    ? $"{s.Recipient.FirstName} {(!string.IsNullOrWhiteSpace(s.Recipient.MiddleName) ? s.Recipient.MiddleName + " " : "")}{s.Recipient.LastName}"
                    : "",
                AdminName = admins.ContainsKey(s.AdminId) ? admins[s.AdminId] : "null",
                ReplyStatus = (s.AdminSuggestionReplies != null && s.AdminSuggestionReplies.Any())
            ? "true"
            : "false",
            Replymessage=s.AdminSuggestionReplies!=null&&s.AdminSuggestionReplies.Any()?s.AdminSuggestionReplies.First().Reply:null,
           ReplyDate=s.AdminSuggestionReplies!=null&&s.AdminSuggestionReplies.Any()?s.AdminSuggestionReplies.First().CreatedDate : (DateTime?)null,
            });
           
            return Ok(result);
        }
        [HttpPost("mark-as-read")]
        public async Task<IActionResult> MarkAsRead([FromQuery] int suggestionId, [FromQuery] string senderId)
        {
            if (suggestionId <= 0 || string.IsNullOrWhiteSpace(senderId))
                return BadRequest(new { message = "Valid suggestionId and senderId are required." });

            // Check in Adminsuggestions where AdminId is the sender
            var adminSuggestion = await _context.Adminsuggestions
                .FirstOrDefaultAsync(s => s.Id == suggestionId && s.AdminId == senderId);

            if (adminSuggestion != null)
            {
                adminSuggestion.IsRead = true;
                _context.Adminsuggestions.Update(adminSuggestion);
                await _context.SaveChangesAsync();
                return Ok(new { message = "Marked Admin suggestion as read." });
            }

            // Check in ParentSuggestion where RecipientId is the sender
            var parentSuggestion = await _context.ParentSuggestion
                .FirstOrDefaultAsync(s => s.SuggestionId == suggestionId && s.ParentId == senderId);

            if (parentSuggestion != null)
            {
                parentSuggestion.IsRead = true;
                _context.ParentSuggestion.Update(parentSuggestion);
                await _context.SaveChangesAsync();
                return Ok(new { message = "Marked parent suggestion as read." });
            }

            return NotFound(new { message = "Suggestion ID not found for the provided sender in Admin or parent suggestions." });
        }
        [HttpPost("save-reply")]
        public async Task<IActionResult> SaveReply([FromBody] SaveSuggestionReplyDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var message = await _teacherSuggestionInterface.SaveReplyBySuggestionIdAsync(dto);
                return Ok(new { message });
            }
            catch (ArgumentException ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }
        [HttpGet("get-parent-details")]
        public async Task<IActionResult> GetParentDetails(int classId, int divisionId, int studentId)
        {
            var parentDetails = await _teacherSuggestionInterface.GetParentDetailsAsync(classId, divisionId, studentId);

            if (parentDetails == null)
                return NotFound("Parent details not found for the given student.");

            return Ok(parentDetails);
        }
        [HttpGet("getteacher-by-subject")]
        public async Task<IActionResult> GetTeachersBySubject(int subjectId)
        {
            var result = await _teacherSuggestionInterface.GetTeachersBySubjectAsync(subjectId);

            if (result == null || !result.Any())
                return NotFound("No teachers found for the given subject.");

            return Ok(result);
        }
        [HttpGet("get-adminreply-to-teacher")]
        public async Task<IActionResult> GetreplytoteacherbyadminAsync([FromQuery] string teacherId)
        {
            if (string.IsNullOrWhiteSpace(teacherId))
                return BadRequest(new { Message = "teacherId is required" });
            var result = await _teacherSuggestionInterface.GetreplyByAdminToTeachersAsync(teacherId);
            if (!result.Any())
                return NotFound(new { Message = "No replies found for suggestions by teacher" });
            return Ok(result);
        }
        [HttpGet("get-parentreply-to-teacher")]
        public async Task<IActionResult> GetreplytoteacherbyparentAsync([FromQuery] string teacherId)
        {
            if (string.IsNullOrWhiteSpace(teacherId))
                return BadRequest(new { Message = "teacherId is required" });
            var result = await _teacherSuggestionInterface.GetreplybyparenttoadminAsync(teacherId);
            if (!result.Any())
                return NotFound(new { Message = "No replies found for suggestions by teacher" });
            return Ok(result);
        }
    }
}
