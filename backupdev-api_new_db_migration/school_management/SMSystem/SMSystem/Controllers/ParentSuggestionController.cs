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
using NuGet.Protocol.Core.Types;

namespace SMSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ParentSuggestionController : ControllerBase
    {
        private readonly UserManager<Applicationuser> _userManager;
        private readonly ApplicationDbContext _context;
        private readonly IFileService _fileService;
        private readonly SignInManager<Applicationuser> _signInManager;
        private readonly ParentSuggestionInterface _ParentSuggestionInterface;
        private readonly RoleManager<IdentityRole> _roleManager;


        public ParentSuggestionController(UserManager<Applicationuser> userManager, ApplicationDbContext context, IFileService fileService, SignInManager<Applicationuser> signInManager, ParentSuggestionInterface parentSuggestionInterface, RoleManager<IdentityRole> roleManager)
        {
            _userManager = userManager;
            _fileService = fileService;
            _context = context;
            _signInManager = signInManager;
            _ParentSuggestionInterface = parentSuggestionInterface;
            _roleManager = roleManager;
        }

        //[HttpGet("get-all-ParentSuggestion/{schoolId}")]
        //public async Task<IActionResult> GetAllParentSuggestion([FromRoute] int schoolId)
        //{
        //    if (!ModelState.IsValid)
        //    {
        //        return BadRequest(ModelState);
        //    }

        //    var suggestions = await _ParentSuggestionInterface.GetAllAsync(schoolId);

        //    var roleIds = suggestions
        //        .SelectMany(n => n.Recipient.Split(','))
        //        .Distinct()
        //        .ToList();

        //    var roles = await _roleManager.Roles
        //        .Where(r => roleIds.Contains(r.Id))
        //        .ToListAsync();

        //    var roleDictionary = roles.ToDictionary(r => r.Id, r => r.Name);

        //    var suggestionDtoList = suggestions.Select(suggestion =>
        //    {
        //        var suggestionDto = suggestion.ToGetParentSuggestion();

        //        var recipientNames = suggestion.Recipient
        //            .Split(',')
        //            .Select(roleId => roleDictionary.TryGetValue(roleId, out var roleName) ? roleName : null)
        //            .Where(name => name != null)
        //            .ToList();

        //        suggestionDto.RecipientName = string.Join(", ", recipientNames);

        //        // Map SuggestionReply to DTO if exists
        //        suggestionDto.SuggestionReplies = suggestion.SuggestionReply
        //            .Select(reply => new SuggestionReplyDTO
        //            {
        //                ReplyId = reply.ReplyId,
        //                Reply = reply.Reply,
        //                CreatedDate = reply.CreatedDate
        //            })
        //            .ToList();
        //        suggestionDto.TeacherReplies = suggestion.TeacherReply
        //        .Select(reply => new TeacherReplyDTO
        //        {
        //            ReplyId = reply.ReplyId,
        //            Reply = reply.Reply,
        //            CreatedDate = reply.CreatedDate
        //        })
        //        .ToList();

        //        return suggestionDto;
        //    }).ToList();

        //    return Ok(suggestionDtoList);
        //}


        //[HttpGet("get-ParentSuggestion-by-id/{id}")]
        //public async Task<IActionResult> GetParentSuggestion([FromRoute] int id)
        //{
        //    if (!ModelState.IsValid)
        //    {
        //        return BadRequest(ModelState);
        //    }

        //    var suggestion = await _ParentSuggestionInterface.GetParentSuggestionByIdAsync(id);
        //    if (suggestion == null)
        //    {
        //        return NotFound(new { message = "suggestion not found" });
        //    }

        //    var teacherIds = suggestion.Recipient.Split(',').Distinct().ToList();

        //    // ❗ Fetch teachers instead of roles
        //    var teachers = await _context.Teacher
        //        .Where(t => teacherIds.Contains(t.Id))
        //        .ToListAsync();

        //    var teacherDictionary = teachers.ToDictionary(t => t.Id, t => t.FirstName + " " + (t.LastName ?? ""));

        //    // ❗ Set the RecipientName here (Teacher Names)
        //    var recipientNames = suggestion.Recipient
        //        .Split(',')
        //        .Select(teacherId => teacherDictionary.TryGetValue(teacherId, out var teacherName) ? teacherName : null)
        //        .Where(name => name != null)
        //        .ToList();

        //    suggestion.RecipientName = string.Join(", ", recipientNames); // Now you have teacher names

        //    var suggestionModel = suggestion.ToGetParentSuggestion();

        //    // Map SuggestionReply to DTO if exists
        //    suggestionModel.SuggestionReplies = suggestion.SuggestionReply
        //        .Select(reply => new SuggestionReplyDTO
        //        {
        //            ReplyId = reply.ReplyId,
        //            Reply = reply.Reply,
        //            CreatedDate = reply.CreatedDate
        //        })
        //        .ToList();

        //    suggestionModel.TeacherReplies = suggestion.TeacherReply
        //        .Select(reply => new TeacherReplyDTO
        //        {
        //            ReplyId = reply.ReplyId,
        //            Reply = reply.Reply,
        //            CreatedDate = reply.CreatedDate
        //        })
        //        .ToList();

        //    return Ok(suggestionModel);
        //}
        [HttpPost("create-ParentSuggestion")]
        public async Task<IActionResult> CreateParentSuggestion([FromForm] CreateParentSuggestionDTO ParentSuggestionDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var recipientExists = await _context.Users
        .AnyAsync(u => u.Id == ParentSuggestionDto.RecipientId);

            if (!recipientExists)
            {
                return BadRequest(new { message = "Recipient not found. Please provide a valid teacher or admin ID." });
            }
            // Fetch parent with linked students through the link table
            var parent = await _context.Parents
                .Include(p => p.ParentStudents)
                    .ThenInclude(ps => ps.Student)
                        .ThenInclude(s => s.Class)
                            .ThenInclude(c => c.School)
                .FirstOrDefaultAsync(p => p.Id == ParentSuggestionDto.ParentId);

            if (parent == null)
            {
                return NotFound(new { message = "Parent not found" });
            }
            var students = await _context.Students.FirstOrDefaultAsync(s => s.StudentId == ParentSuggestionDto.studentId);
            if (students == null)
            {
                return NotFound(new { message = "student not found" });
            }
            
            var schoolId = parent.ParentStudents
                .Select(ps => ps.Student?.Class?.School?.Id)
                .FirstOrDefault(id => id.HasValue);

            if (schoolId == null)
            {
                return BadRequest(new { message = "No valid school found for the parent" });
            }

            // Validate academic year belongs to this school
            var academicYearExists = await _context.AcademicYear
                .AnyAsync(a => a.AcademicYearId == ParentSuggestionDto.academicyearid && a.SchoolId == schoolId);

            if (!academicYearExists)
            {
                return BadRequest(new { message = "Invalid academic year for the selected school" });
            }


            var ParentSuggestion = ParentSuggestionDto.ToCreateParentSuggestion();

            //if (ParentSuggestionDto.Attachments != null)
            //{
            //    string[] allowedFileExtentions = [".jpg", ".jpeg", ".png"];
            //    string imageFolderName = $"parentSuggestion/{ParentSuggestionDto.Attachments}";
            //    string createdImageName = await _fileService.SaveFileAsync(ParentSuggestionDto.Attachments, allowedFileExtentions, imageFolderName);
            //    ParentSuggestion.Attachments = $"Uploads/{imageFolderName}/{createdImageName}"; 
            //}

            var newParentSuggestion = await _ParentSuggestionInterface.CreateParentSuggestionAsync(ParentSuggestion);

            if (newParentSuggestion is null) return NotFound(new { message = "Please check the fields are valid" });

            return Ok(newParentSuggestion.ToGetParentSuggestion());
        }

        //[HttpPut("update-ParentSuggestion/{id}")]
        //public async Task<IActionResult> UpdateParentSuggestion([FromRoute] int id, [FromForm] CreateParentSuggestionDTO ParentSuggestion)
        //{
        //    if (!ModelState.IsValid)
        //    {
        //        return BadRequest(ModelState);
        //    }
        //    var parentModel = ParentSuggestion.ToCreateParentSuggestion();
        //    //if (ParentSuggestion.Attachments != null)
            //{
            //    string[] allowedFileExtentions = [".jpg", ".jpeg", ".png"];
            //    string imageFolderName = $"parentSuggestion/{ParentSuggestion.Attachments}";
            //    string createdImageName = await _fileService.SaveFileAsync(ParentSuggestion.Attachments, allowedFileExtentions, imageFolderName);
            //    parentModel.Attachments = $"Uploads/{imageFolderName}/{createdImageName}"; ;

            //}
        //    var updatedParentSuggestion = await _ParentSuggestionInterface.UpdateParentSuggestionAsync(id, parentModel);
        //    if (updatedParentSuggestion == null)
        //    {
        //        return NotFound(new { message = "No data found" });
        //    }

        //    return Ok(updatedParentSuggestion.ToGetParentSuggestion());
        //}

        //[HttpDelete("delete-ParentSuggestion/{id}")]
        //public async Task<IActionResult> DeleteParentSuggestion([FromRoute] int id)
        //{
        //    if (!ModelState.IsValid)
        //    {
        //        return BadRequest(ModelState);
        //    }

        //    var deletedParentSuggestion = await _ParentSuggestionInterface.DeleteParentSuggestionAsync(id);
        //    if (deletedParentSuggestion == null) return NotFound(new { message = "ParentSuggestion not found" });

        //    return Ok(new { message = "Data deleted" });
        //}
        [HttpGet("get-adminsuggestions-for-parent")]
        public async Task<IActionResult> GetSuggestionsForParent([FromQuery] int schoolId, [FromQuery] int academicYearId, [FromQuery] string parentId, [FromQuery] int studentId)
        {
            if (schoolId <= 0 || academicYearId <= 0 || string.IsNullOrWhiteSpace(parentId))
                return BadRequest(new { message = "SchoolId, AcademicYearId, and ParentId are required." });

            try
            {
                var suggestions = await _ParentSuggestionInterface.GetSuggestionsForParentAsync(schoolId, academicYearId, parentId,studentId);

                if (!suggestions.Any())
                    return NotFound(new { message = "No suggestions found for this parent." }); var adminIds = suggestions.Select(s => s.AdminId).Distinct().ToList();

                // Fetch admins in bulk
                var admins = await _context.Users
                    .Where(u => adminIds.Contains(u.Id))
                    .ToDictionaryAsync(u => u.Id, u => string.Join(" ", new[] { u.FirstName, u.MiddleName, u.LastName }
                                                                 .Where(n => !string.IsNullOrWhiteSpace(n))));



                var result = suggestions.Select(s => new
                {
                    s.Id,
                    s.Subject,
                    s.Message,
                    s.CreatedDate,
                    AdminId = s.AdminId,
                    AdminName = admins.ContainsKey(s.AdminId) ? admins[s.AdminId] : null,

                    RecipientName = s.Recipient != null
                        ? string.Join(" ", new[] { s.Recipient.FirstName, s.Recipient.MiddleName, s.Recipient.LastName }
                            .Where(n => !string.IsNullOrWhiteSpace(n)))
                        : null,
                    s.category,
                    s.IsRead,
                    studentName = s.Student != null
    ? string.Join(" ", new[] {
        s.Student.FirstName,
        s.Student.MiddelName,
        s.Student.LastName
    }.Where(n => !string.IsNullOrWhiteSpace(n)))
    : null,
    replystatus = (s.AdminSuggestionReplies != null && s.AdminSuggestionReplies.Any())
            ? "true"
            : "false",
                
                replyMessage = s.AdminSuggestionReplies != null && s.AdminSuggestionReplies.Any()
         ? s.AdminSuggestionReplies.First().Reply
         : null,

                    replyDate = s.AdminSuggestionReplies != null && s.AdminSuggestionReplies.Any()
        ? s.AdminSuggestionReplies.First().CreatedDate
        : (DateTime?)null,
});
            return Ok(result);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
        [HttpGet("get-teachersuggestions-for-parent")]
        public async Task<IActionResult> GetSuggestionsForParent([FromQuery] string parentId, [FromQuery] int academicYearId, [FromQuery]int studentId)
        {
            if (string.IsNullOrWhiteSpace(parentId) || academicYearId <= 0||studentId<=0)
                return BadRequest(new { message = "ParentId and AcademicYearId are required." });

            try
            {
                var suggestions = await _ParentSuggestionInterface.GetSuggestionsForParentAsync(parentId, academicYearId,studentId);

                if (!suggestions.Any())
                    return NotFound(new { message = "No suggestions found from teachers." });

                var result = suggestions.Select(s => s.ToDTO()).ToList();
                return Ok(result);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
        [HttpPost("save-reply")]
        public async Task<IActionResult> SaveReply([FromBody] SaveSuggestionReplyDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var message = await _ParentSuggestionInterface.SaveReplyBySuggestionIdAsync(dto);
                return Ok(new { message });
            }
            catch (ArgumentException ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }
        [HttpPost("mark-as-read")]
        public async Task<IActionResult> MarkAsRead([FromQuery] int suggestionId, [FromQuery]string senderId)
        {
            if (suggestionId <= 0 || string.IsNullOrWhiteSpace(senderId))
                return BadRequest(new { message = "Valid suggestionId and senderId are required." });
            var adminSuggestion = await _context.Adminsuggestions.FirstOrDefaultAsync(s=>s.Id==suggestionId &&s.AdminId==senderId);
            if (adminSuggestion != null)
            {
                adminSuggestion.IsRead = true;
                _context.Adminsuggestions.Update(adminSuggestion);
                await _context.SaveChangesAsync();
                return Ok(new { message = "Marked Admin suggestion as read." });
            }

            var teacherSuggestion = await _context.TeacherSuggestion.FirstOrDefaultAsync(s => s.Id == suggestionId && s.TeacherId == senderId);
            if (teacherSuggestion != null)
            {
                teacherSuggestion.IsRead = true;
                _context.TeacherSuggestion.Update(teacherSuggestion);
                await _context.SaveChangesAsync();
                return Ok(new { message = "Marked Teacher suggestion as read." });
            }

            return NotFound(new { message = "Suggestion ID not found in Admin or Teacher suggestions." });
        }
        [HttpGet("subjects")]
        public async Task<IActionResult> GetSubjectsofclass(int classId, int divisionId, int schoolId)
        {
            var result = await _ParentSuggestionInterface.GetSubjectsByClassDivisionSchoolAsync(classId, divisionId, schoolId);

            if (result == null || !result.Any())
                return NotFound("No subjects found for the given class, division, and school.");

            return Ok(result);
        }
        [HttpGet("teachers-by-subject")]
        public async Task<IActionResult> GetTeachersBySubject(int subjectId, int classId, int divisionId)
        {
            var result = await _ParentSuggestionInterface.GetTeachersBySubjectClassDivisionAsync(subjectId, classId, divisionId);

            if (result == null || !result.Any())
                return NotFound("No teachers found for the given subject, class, and division.");

            return Ok(result);
        }
        [HttpGet("get-adminreply-to-parent")]
        public async Task<IActionResult> GetreplytoparentbyadminAsync([FromQuery] string ParentId, [FromQuery] int studentId)
        {
            if (string.IsNullOrWhiteSpace(ParentId))
                return BadRequest(new { Message = "ParentId is required" });
            var result = await _ParentSuggestionInterface.GetreplyByAdminToparentAsync(ParentId,studentId);
            if (!result.Any())
                return NotFound(new { Message = "No replies found for suggestions by parent" });
            return Ok(result);
        }
        [HttpGet("get-teacherreply-to-parent")]
        public async Task<IActionResult> GetreplytoparentbyteacherAsync([FromQuery] string ParentId,int studentId)
        {
            if (string.IsNullOrWhiteSpace(ParentId))
                return BadRequest(new { Message = "parentId is required" });
            var result = await _ParentSuggestionInterface.GetreplybyteachertoparentAsync(ParentId,studentId);
            if (!result.Any())
                return NotFound(new { Message = "No replies found for suggestions by parents" });
            return Ok(result);
        }
    }
}
