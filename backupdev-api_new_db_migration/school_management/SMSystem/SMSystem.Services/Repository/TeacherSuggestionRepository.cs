using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.ModelDTO.AdminsuggestionDto;
using SMSystem.Entity.ModelDTO.ParentSuggestionDTO;
using SMSystem.Entity.ModelDTO.TeacherSuggestionDTO;
using SMSystem.Entity.Models;
using SMSystem.Entity.Security;
using SMSystem.Services.Interfaces;

namespace SMSystem.Services.Repository
{
    public class TeacherSuggestionRepository : ITeacherSuggestion
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<Applicationuser> _userManager;

        // Constructor
        public TeacherSuggestionRepository(ApplicationDbContext context, UserManager<Applicationuser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<ReplyToTeacherSuggestionDto> CreateReplyToTeacherSuggestionAsync(TeacherSuggestionReplyDto teacherSuggestionReplyDto)
        {
            var suggestionIdExist = await _context.TeacherSuggestion.AnyAsync(s => s.Id == teacherSuggestionReplyDto.SuggestionId); 
            
            if (!suggestionIdExist)
            {
                throw new KeyNotFoundException("SuggestionId not found");
            }

            var newReply = new TeacherSuggestionReply
            {
                SuggestionId = teacherSuggestionReplyDto.SuggestionId,
                Reply = teacherSuggestionReplyDto.Reply,
                CreatedDate = DateTime.Now,
            };
            var reply = await _context.TeacherSuggestionReplies.AddAsync(newReply);
            await _context.SaveChangesAsync();

            var replyResponse = new ReplyToTeacherSuggestionDto
            {
                ReplyId = newReply.ReplyId,
                Reply = newReply.Reply,
                CreatedDate = newReply.CreatedDate,
            };
            return (replyResponse);   
        }

        public async Task CreateTeacherSuggestionAsync(TeacherSuggestion teacherSuggestion)
        {
            _context.TeacherSuggestion.Add(teacherSuggestion);
            await _context.SaveChangesAsync();
        }

        public async Task<IList<ReplyToTeacherSuggestionDto>> GetReplyToTeacherSuggestionAsync(int suggestionId)
        {
            var suggestionIdExists = await _context.TeacherSuggestionReplies.AnyAsync(u => u.SuggestionId == suggestionId);
            if (!suggestionIdExists)
            {
                throw new KeyNotFoundException("SuggestionId not found");
            }

            var replyList = await _context.TeacherSuggestionReplies
                           .Select(x =>  new ReplyToTeacherSuggestionDto
                           { ReplyId = x.ReplyId,
                           Reply = x.Reply,
                           CreatedDate = x.CreatedDate
                           })
                           .ToListAsync();
            return (replyList);
        }

        public async Task<IList<GetTeacherSuggestionResponseDto>> GetTeacherSuggestionAsync(string teacherId, string requestScheme, string requestHost)
        {
            var teacherSuggestionList = await _context.TeacherSuggestion
                                .Include(x => x.Recipient)
                                .Include(x => x.Teacher)
                                .Where (x => x.TeacherId == teacherId)
                                .Select (x => new GetTeacherSuggestionResponseDto
                                {
                                    Id = x.Id,
                                    TeacherName = x.Teacher.FirstName + " " + x.Teacher.MiddleName + " " + x.Teacher.LastName,
                                    ReceipientName = x.Recipient.FirstName +" "+ x.Recipient.MiddleName +" "+ x.Recipient.LastName,
                                    Title = x.Subject,
                                    Message = x.Message,
                                    CreatedDate = x.CreatedDate,
                                    AttachmentUrl = string.IsNullOrEmpty(x.Attachments) ? null :
                                    $"{requestScheme}://{requestHost}/{x.Attachments}"
                                })
                                .ToListAsync();

            return teacherSuggestionList;
        }
        public async Task<List<ParentSuggestion>> GetSuggestionsForTeacherAsync(int academicYearId, string teacherId)
        {
            return await _context.ParentSuggestion
                .Where(p => p.AcademicyearId == academicYearId && p.Recipient == teacherId)
                .Include(p => p.Parent).Include(p => p.Student)
            .ThenInclude(s => s.Class)
        .Include(p => p.Student)
            .ThenInclude(s => s.Division)
                .Include(p => p.AcademicYear).Include(s => s.SuggestionReply)
                .ToListAsync();
        }
        public async Task<List<Adminsuggestion>> GetAdminSuggestionsForTeacherAsync(string teacherId, int academicYearId)
        {
            return await _context.Adminsuggestions
                .Include(a => a.Recipient).Include(s => s.AdminSuggestionReplies)
                .Where(a =>
                    a.RecipientId == teacherId &&
                    a.AcademicyearId == academicYearId)
                .OrderByDescending(a => a.CreatedDate)
                .ToListAsync();
        }
        public async Task<string> SaveReplyBySuggestionIdAsync(SaveSuggestionReplyDTO dto)
        {
            // Try finding admin suggestion with matching SuggestionId and SenderId
            var adminSuggestion = await _context.Adminsuggestions
                .FirstOrDefaultAsync(s => s.Id == dto.SuggestionId && s.AdminId == dto.SenderId);

            if (adminSuggestion != null)
            {
                var reply = new AdminSuggestionReply
                {
                    SuggestionId = dto.SuggestionId,
                    Reply = dto.Reply
                };
                await _context.AdminSuggestionReplies.AddAsync(reply);
                await _context.SaveChangesAsync();
                return "Reply saved to Admin suggestion.";
            }

            // Try parent suggestion with matching SuggestionId and SenderId
            var parentSuggestion = await _context.ParentSuggestion
                .FirstOrDefaultAsync(s => s.SuggestionId == dto.SuggestionId && s.ParentId == dto.SenderId);

            if (parentSuggestion != null)
            {
                var reply = new SuggestionReply
                {
                    SuggestionId = dto.SuggestionId,
                    Reply = dto.Reply
                };
                await _context.SuggestionReply.AddAsync(reply);
                await _context.SaveChangesAsync();
                return "Reply saved to parent suggestion.";
            }

            throw new ArgumentException("Suggestion not found for the provided SuggestionId and SenderId.");
        }

        public async Task<ParentDetailsDTO?> GetParentDetailsAsync(int classId, int divisionId, int studentId)
        {
            var student = await _context.Students
                .FirstOrDefaultAsync(s => s.ClassId == classId && s.DivisionId == divisionId && s.StudentId == studentId);

            if (student == null)
                return null;

            var parentStudent = await _context.ParentStudents
                .Include(ps => ps.Parent)
                .FirstOrDefaultAsync(ps => ps.StudentId == studentId && ps.Parent.isParentLoginRequired == true);

            if (parentStudent == null)
                return null;

            var parent = parentStudent.Parent;
            var fullParentName = string.Join(" ", new[] { parent.FirstName, parent.MiddleName, parent.LastName }
                .Where(n => !string.IsNullOrWhiteSpace(n)));

            return new ParentDetailsDTO
            {
                ParentId = parent.Id,
                ParentName = fullParentName
            };
        }
        public async Task<List<TeacherDTO>> GetTeachersBySubjectAsync(int subjectId)
        {
            var teacherEntities = await _context.TeacherSubjects
                .Where(ts => ts.subjectId == subjectId)
                .Select(ts => new
                {
                    ts.TeacherId,
                    ts.Teacher.FirstName,
                    ts.Teacher.MiddleName,
                    ts.Teacher.LastName
                })
                .ToListAsync(); // Materialize here

            // Now you can safely use string.Join
            var result = teacherEntities.Select(t => new TeacherDTO
            {
                TeacherId = t.TeacherId,
                TeacherName = string.Join(" ", new[] { t.FirstName, t.MiddleName, t.LastName }
                                    .Where(n => !string.IsNullOrWhiteSpace(n)))
            }).ToList();

            return result;
        }
        public async Task<List<AdminSuggestionWithRepliesDTO>> GetreplyByAdminToTeachersAsync(string teacherId)
        {
            var adminRoleId = await _context.Roles
    .Where(r => r.Name == "Admin")
    .Select(r => r.Id)
    .FirstOrDefaultAsync();

            var adminUserIds = await _context.UserRoles
                .Where(ur => ur.RoleId == adminRoleId)
                .Select(ur => ur.UserId)
                .ToListAsync();


            Console.WriteLine("Teacher IDs:");
            //get suggestion by filter the teacherid in teacherIds list
            var suggestion = await _context.TeacherSuggestion.Where(a => a.TeacherId == teacherId && adminUserIds.Contains(a.RecipientId)
            && a.RepliesToTeacherSuggestions.Any())
                .Include(a => a.Recipient)
                .Include(a => a.RepliesToTeacherSuggestions)
                .ToListAsync();
            //Map to DTO
            var result = suggestion.Select(s => new AdminSuggestionWithRepliesDTO
            {
                SuggestionId = s.Id,
                Subject = s.Subject,
                Message = s.Message,
                CreatedDate = s.CreatedDate,
                RecipientId = s.RecipientId,
                RecipientName = s.Recipient != null
            ? $"{s.Recipient.FirstName} {(string.IsNullOrWhiteSpace(s.Recipient.MiddleName) ? "" : s.Recipient.MiddleName + " ")}{s.Recipient.LastName}"
            : "",
                Replies = s.RepliesToTeacherSuggestions.Select(r => new ReplyDTO
                {
                    ReplyId = r.ReplyId,
                    CreatedDate = r.CreatedDate,
                    Reply = r.Reply
                }).ToList()
            }).ToList();
            return result;
        }
        public async Task<List<parentsuggestionrepliesdto>> GetreplybyparenttoadminAsync(string teacherId)
        {
            //Get all parentIds
            var parentids = await _context.Parents.Select(p => p.Id).ToListAsync();

            var suggetion = await _context.TeacherSuggestion.Where(s => s.TeacherId == teacherId && parentids.Contains(s.RecipientId)
            && s.RepliesToTeacherSuggestions.Any()).Include(s => s.Recipient)
            .Include(s => s.RepliesToTeacherSuggestions).ToListAsync();

            var result = suggetion.Select(s => new parentsuggestionrepliesdto
            {
                SuggestionId = s.Id,
                Subject = s.Subject,
                Message = s.Message,
                CreatedDate = s.CreatedDate,
                RecipientId = s.RecipientId,
                RecipientName = s.Recipient != null
            ? $"{s.Recipient.FirstName} {(string.IsNullOrWhiteSpace(s.Recipient.MiddleName) ? "" : s.Recipient.MiddleName + " ")}{s.Recipient.LastName}"
            : "",
                studentname= s.Student != null
    ? $"{s.Student.FirstName} {(string.IsNullOrWhiteSpace(s.Student.MiddelName) ? "" : s.Student.MiddelName + " ")}{s.Student.LastName}"
    : "",
                Replies = s.RepliesToTeacherSuggestions.Select(r => new ReplyDTO
                {
                    ReplyId = r.ReplyId,
                    CreatedDate = r.CreatedDate,
                    Reply = r.Reply
                }).ToList()
            }).ToList();
            return result;
        }


    }

}

