using Humanizer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.ModelDTO.AdminsuggestionDto;
using SMSystem.Entity.ModelDTO.ParentSuggestionDTO;
using SMSystem.Entity.Models;
using SMSystem.Entity.Security;
using SMSystem.Services.Interfaces;

namespace SMSystem.Services.Repository
{
    public class ParentSuggestionRepository : ParentSuggestionInterface
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<Applicationuser> _userManager;

        // Constructor
        public ParentSuggestionRepository(ApplicationDbContext context, UserManager<Applicationuser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<ParentSuggestion> CreateParentSuggestionAsync(ParentSuggestion ParentSuggestion)
        {
            // Save the suggestion first
            await _context.ParentSuggestion.AddAsync(ParentSuggestion);

            // Try to fetch the recipient directly from the current suggestion (not last)
            var recipient = await _context.Users.FirstOrDefaultAsync(u => u.Id == ParentSuggestion.Recipient);
            if (recipient != null)
            {
                var roles = await _userManager.GetRolesAsync(recipient);
                if (roles.Contains("Teacher"))
                {
                    //  Fetch the student's full name
                    string studentName = "the student";
                    if (ParentSuggestion.StudentId != null)
                    {
                        var student = await _context.Students.FirstOrDefaultAsync(s => s.StudentId == ParentSuggestion.StudentId);
                        if (student != null)
                        {
                            studentName = student.FirstName;

                            if (!string.IsNullOrWhiteSpace(student.MiddelName))
                                studentName += $" {student.MiddelName}";

                            if (!string.IsNullOrWhiteSpace(student.LastName))
                                studentName += $" {student.LastName}";
                        }
                    }

                    //  Create teacher notification with student name in title
                    await _context.TeacherNotifications.AddAsync(new TeacherNotification
                    {
                        Title = $"New Suggestion from Parent of {studentName}",
                        Message = $"You have received a new suggestion from parent regarding {ParentSuggestion.Subject}",

                        CreatedAt = DateTime.UtcNow,
                        IsRead = false,
                        RecipientUserId = ParentSuggestion.Recipient,
                        SenderUserId = ParentSuggestion.ParentId,
                        SenderRole = "Parent",
                        StudentId = ParentSuggestion.StudentId
                    });
                }
            }

            // Save both the suggestion and the notification
            await _context.SaveChangesAsync();

            return ParentSuggestion;
        }

        public async Task<List<ParentSuggestion>> GetAllAsync(int schoolId)
        {
            return await _context.ParentSuggestion
                .Where(s => s.SchoolId == schoolId)
                .Include(s => s.Parent)
                .ThenInclude(s => s.ParentStudents)
                .ThenInclude(s => s.Student)
                .ThenInclude(s => s.Class) 
                
                
                .ToListAsync();
        }

        public async Task<ParentSuggestion?> GetParentSuggestionByIdAsync(int id)
        {
            var ParentSuggestion = await _context.ParentSuggestion
                .Include(s => s.Parent)
                .ThenInclude(s => s.ParentStudents)
                .ThenInclude(s => s.Student)
                .ThenInclude(s => s.Class)
                
                .Include(s => s.TeacherReply)
                .FirstOrDefaultAsync(c => c.SuggestionId == id);
            return ParentSuggestion;
        }

        public async Task<List<ParentSuggestion?>> GetParentSuggestionByRoleAsync(string roleId)
        {
            var rolePattern = $"%{roleId}%";
            var ParentSuggestion = await _context.ParentSuggestion
                .Where(c => !string.IsNullOrEmpty(c.Recipient) && (
                    c.Recipient == roleId ||
                    EF.Functions.Like(c.Recipient, $"{roleId},%") ||
                    EF.Functions.Like(c.Recipient, $"%,{roleId},%") ||
                    EF.Functions.Like(c.Recipient, $"%,{roleId}")
                ))
                .Include(s => s.Parent)
                .ToListAsync();

            return ParentSuggestion;
        }

        public async Task<ParentSuggestion> UpdateParentSuggestionAsync(int Id, ParentSuggestion ParentSuggestion)
        {
            var existingParentSuggestion = await _context.ParentSuggestion
                .Include(s => s.Parent)
                .FirstOrDefaultAsync(n => n.SuggestionId == Id);
            if (existingParentSuggestion != null)
            {
                existingParentSuggestion.Message = ParentSuggestion.Message;
                existingParentSuggestion.Recipient = ParentSuggestion.Recipient;
                existingParentSuggestion.Subject = ParentSuggestion.Subject;
                existingParentSuggestion.feedbacktype = ParentSuggestion.feedbacktype;
                existingParentSuggestion.Attachments = !string.IsNullOrEmpty(ParentSuggestion.Attachments) ? ParentSuggestion.Attachments : existingParentSuggestion.Attachments;
                _context.ParentSuggestion.Update(existingParentSuggestion);
                await _context.SaveChangesAsync();
            }
            return existingParentSuggestion;
        }

        public async Task<ParentSuggestion> DeleteParentSuggestionAsync(int id)
        {
            var ParentSuggestion = await _context.ParentSuggestion.FirstOrDefaultAsync(n => n.SuggestionId == id);
            if (ParentSuggestion != null)
            {
                _context.ParentSuggestion.Remove(ParentSuggestion);
                await _context.SaveChangesAsync();
            }
            return ParentSuggestion;
        }
        public async Task<List<Adminsuggestion>> GetSuggestionsForParentAsync(int schoolId, int academicYearId, string parentId,int studentId)
        {
            var user = await _context.Users.FindAsync(parentId);

            if (user == null)
                throw new ArgumentException("Parent not found");

            // Ensure the user is actually a parent
            var isParent = await _userManager.IsInRoleAsync(user, "Parent");
            if (!isParent)
                throw new ArgumentException("The specified user is not a parent");

            return await _context.Adminsuggestions
                .Where(s =>
                    s.SchoolId == schoolId &&
                    s.AcademicyearId == academicYearId &&
                    s.RecipientId == parentId&&s.studentId==studentId)
                .Include(s => s.Recipient).Include(s=>s.Student)
                .Include(s => s.AcademicYear)
                .Include(s => s.School).Include(s=>s.AdminSuggestionReplies)
                .ToListAsync();
        }
        public async Task<List<TeacherSuggestion>> GetSuggestionsForParentAsync(string parentId, int academicYearId,int studentId)
        {
            var parentUser = await _context.Users.FindAsync(parentId);
            if (parentUser == null)
                throw new ArgumentException("Parent not found");

            var isParent = await _userManager.IsInRoleAsync(parentUser, "Parent");
            if (!isParent)
                throw new ArgumentException("The specified user is not a parent");

            return await _context.TeacherSuggestion
                .Where(s => s.RecipientId == parentId && s.AcademicyearId == academicYearId&&s.studentId==studentId)
                .Include(s => s.Teacher).Include(s=>s.Student)
                .Include(s => s.Recipient).Include(s=>s.RepliesToTeacherSuggestions)
                .Include(s => s.School)
                .ToListAsync();
        }
        public async Task<string> SaveReplyBySuggestionIdAsync(SaveSuggestionReplyDTO dto)
        {
            var adminExists = await _context.Adminsuggestions.AnyAsync(s => s.Id == dto.SuggestionId);
            if (adminExists)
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

            var teacherExists = await _context.TeacherSuggestion.AnyAsync(s => s.Id == dto.SuggestionId);
            if (teacherExists)
            {
                var reply = new TeacherSuggestionReply
                {
                    SuggestionId = dto.SuggestionId,
                    Reply = dto.Reply
                };
                await _context.TeacherSuggestionReplies.AddAsync(reply);
                await _context.SaveChangesAsync();
                return "Reply saved to Teacher suggestion.";
            }

            throw new ArgumentException("Suggestion ID not found in either Admin or Teacher suggestions.");
        }
        public async Task<List<SubjectInfoDTO>> GetSubjectsByClassDivisionSchoolAsync(int classId, int divisionId, int schoolId)
        {
            var subjects = await _context.TeacherAllocations
                .Where(t => t.ClassId == classId && t.DivisionId == divisionId && t.SchoolId == schoolId)
                .Include(t => t.Subject)
                .Select(t => new SubjectInfoDTO
                {
                    SubjectId = t.SubjectId,
                    SubjectName = t.Subject != null ? t.Subject.Name : string.Empty,
                    SubjectType = t.Subject != null && t.Subject.SubjectType.HasValue
                        ? t.Subject.SubjectType.Value.ToString()
                        : "Unknown"
                })
                .Distinct()
                .ToListAsync();

            return subjects;
        }
        public async Task<List<TeacherInfoDTO>> GetTeachersBySubjectClassDivisionAsync(int subjectId, int classId, int divisionId)
        {
            var allocations = await _context.TeacherAllocations
                .Where(t => t.SubjectId == subjectId &&
                            t.ClassId == classId &&
                            t.DivisionId == divisionId)
                .Include(t => t.Teacher)
                .ToListAsync(); // Fetch all matching records to memory

            var teachers = allocations
                .Where(t => t.Teacher != null)
                .Select(t => new TeacherInfoDTO
                {
                    TeacherId = t.TeacherId,
                    TeacherName = string.Join(" ", new[] {
                t.Teacher.FirstName,
                t.Teacher.MiddleName,
                t.Teacher.LastName
                    }.Where(n => !string.IsNullOrWhiteSpace(n)))
                })
                .DistinctBy(t => t.TeacherId) // Requires .NET 6+
                .ToList();

            return teachers;
        }
        public async Task<List<AdminSuggestionWithRepliesDTO>> GetreplyByAdminToparentAsync(string ParentId,int studentId)
        {  //Get all teacherIds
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
            var suggestion = await _context.ParentSuggestion.Where(a => a.ParentId == ParentId && a.StudentId==studentId &&adminUserIds.Contains(a.Recipient)
            && a.SuggestionReply.Any())
                .Include(a => a.Recipients)
                .Include(a => a.SuggestionReply)
                .ToListAsync();
            //Map to DTO
            var result = suggestion.Select(s => new AdminSuggestionWithRepliesDTO
            {
                SuggestionId = s.SuggestionId,
                Subject = s.Subject,
                Message = s.Message,
                CreatedDate = s.CreatedDate,
                RecipientId = s.Recipient,
                RecipientName = s.Recipients != null
            ? $"{s.Recipients.FirstName} {(string.IsNullOrWhiteSpace(s.Recipients.MiddleName) ? "" : s.Recipients.MiddleName + " ")}{s.Recipients.LastName}"
            : "",
                Replies = s.SuggestionReply.Select(r => new ReplyDTO
                {
                    ReplyId = r.ReplyId,
                    CreatedDate = r.CreatedDate,
                    Reply = r.Reply
                }).ToList()
            }).ToList();
            return result;
        }

        public async Task<List<parentsuggestionrepliesdto>> GetreplybyteachertoparentAsync(string ParentId,int studentId)
        {
            //Get all parentIds
            var parentids = await _context.Teacher.Select(p => p.Id).ToListAsync();

            var suggetion = await _context.ParentSuggestion.Where(s => s.ParentId == ParentId &&s.StudentId==studentId&& parentids.Contains(s.Recipient)
            && s.SuggestionReply.Any()).Include(s => s.Recipients)
            .Include(s => s.SuggestionReply).ToListAsync();

            var result = suggetion.Select(s => new parentsuggestionrepliesdto
            {
                SuggestionId = s.SuggestionId,
                Subject = s.Subject,
                Message = s.Message,
                CreatedDate = s.CreatedDate,
                RecipientId = s.Recipient,
                RecipientName = s.Recipients != null
            ? $"{s.Recipients.FirstName} {(string.IsNullOrWhiteSpace(s.Recipients.MiddleName) ? "" : s.Recipients.MiddleName + " ")}{s.Recipients.LastName}"
            : "",
                Replies = s.SuggestionReply.Select(r => new ReplyDTO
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



