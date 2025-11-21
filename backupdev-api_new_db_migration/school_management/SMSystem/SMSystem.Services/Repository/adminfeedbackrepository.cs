using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using DocumentFormat.OpenXml.InkML;
using DocumentFormat.OpenXml.Drawing.Diagrams;
using SMSystem.Entity.Models;
using Microsoft.AspNetCore.Identity;
using SMSystem.Entity.ModelDTO.AdminsuggestionDto;
using SMSystem.Entity.Security;
using SMSystem.Entity.Models.Admin.Roles;




namespace SMSystem.Services.Repository
{
    public class adminfeedbackrepository : adminfeedbackInterface
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<Applicationuser> _userManager;

        // Constructor
        public adminfeedbackrepository(ApplicationDbContext context, UserManager<Applicationuser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }





        public async Task<List<object>> GetSuggestionsBySchoolIdAsync(int schoolId)
        {
            var parentSuggestions = await _context.ParentSuggestion
                .Where(ps => ps.SchoolId == schoolId)
                .Include(ps => ps.Parent).OrderByDescending(ps => ps.CreatedDate)
                .ToListAsync();

            var teacherSuggestions = await _context.TeacherSuggestion
                .Where(ts => ts.Teacher.SchoolId == schoolId)
                .Include(ts => ts.Teacher).OrderByDescending(ps => ps.CreatedDate)
                .ToListAsync();

            var userIds = parentSuggestions.Select(p => p.ParentId)
                            .Union(parentSuggestions.Select(p => p.Recipient))
                            .Union(teacherSuggestions.Select(t => t.RecipientId))
                            .Union(teacherSuggestions.Select(t => t.TeacherId))
                            .ToList();

            // Fetch user details from AspNetUsers
            var users = await _context.Users
                .Where(u => userIds.Contains(u.Id))
                .Select(u => new
                {
                    u.Id,
                    u.FirstName,
                    u.MiddleName,
                    u.LastName
                })
                .ToListAsync();

            // Fetch roles from AspNetRoles
            var userRoles = await _context.UserRoles
                .Where(ur => userIds.Contains(ur.UserId))
                .Join(_context.Roles,
                      ur => ur.RoleId,
                      r => r.Id,
                      (ur, r) => new { ur.UserId, RoleName = r.Name })
                .ToListAsync();

            var allSuggestions = new List<object>();

            allSuggestions.AddRange(parentSuggestions.Select(p => new
            {
                SuggestionId = p.SuggestionId,
                RecipientId = p.Recipient,
                RecipientName = users.FirstOrDefault(u => u.Id == p.Recipient) != null
                        ? $"{users.FirstOrDefault(u => u.Id == p.Recipient)?.FirstName} " +
                          $"{users.FirstOrDefault(u => u.Id == p.Recipient)?.MiddleName} " +
                          $"{users.FirstOrDefault(u => u.Id == p.Recipient)?.LastName}".Trim()
                        : null,
                RecipientRole = userRoles.FirstOrDefault(ur => ur.UserId == p.Recipient)?.RoleName,
                UserId = p.ParentId,
                Submittedby = users.FirstOrDefault(u => u.Id == p.ParentId) != null
                        ? $"{users.FirstOrDefault(u => u.Id == p.ParentId)?.FirstName} " +
                          $"{users.FirstOrDefault(u => u.Id == p.ParentId)?.MiddleName} " +
                          $"{users.FirstOrDefault(u => u.Id == p.ParentId)?.LastName}".Trim()
                        : null,
                UserType = userRoles.FirstOrDefault(ur => ur.UserId == p.ParentId)?.RoleName,

                Category = p.Subject,
                Description = p.Message,
              
                Attachments = p.Attachments,
                FeedbackType = p.feedbacktype,
                FeedbackStatus = p.feedbackstatus,
                CreatedDate = p.CreatedDate,
                           }));

            allSuggestions.AddRange(teacherSuggestions.Select(t => new
            {
                SuggestionId = t.Id,
                RecipientId = t.RecipientId,
                RecipientName = users.FirstOrDefault(u => u.Id == t.RecipientId) != null
                        ? $"{users.FirstOrDefault(u => u.Id == t.RecipientId)?.FirstName} " +
                          $"{users.FirstOrDefault(u => u.Id == t.RecipientId)?.MiddleName} " +
                          $"{users.FirstOrDefault(u => u.Id == t.RecipientId)?.LastName}".Trim()
                        : null,
                RecipientRole = userRoles.FirstOrDefault(ur => ur.UserId == t.RecipientId)?.RoleName,
                UserId = t.TeacherId,
                Submittedby = users.FirstOrDefault(u => u.Id == t.TeacherId) != null
                        ? $"{users.FirstOrDefault(u => u.Id == t.TeacherId)?.FirstName} " +
                          $"{users.FirstOrDefault(u => u.Id == t.TeacherId)?.MiddleName} " +
                          $"{users.FirstOrDefault(u => u.Id == t.TeacherId)?.LastName}".Trim()
                        : null,
                UserType = userRoles.FirstOrDefault(ur => ur.UserId == t.TeacherId)?.RoleName,
              
                Category=t.Subject,
                Description = t.Message,
                Attachments = t.Attachments,
                FeedbackType = t.Feedbacktype,
                FeedbackStatus = t.Feedbackstatus,
                CreatedDate = t.CreatedDate,
              
            }));

            return allSuggestions;
        }
        public async Task<List<ParentSuggestion>> GetSuggestionsToAdminsAsync(int schoolId, int academicYearId)
        {
            var adminRoleId = await _context.Roles
                .Where(r => r.Name == "Admin")
                .Select(r => r.Id)
                .FirstOrDefaultAsync();

            var adminUserIds = await _context.UserRoles
                .Where(ur => ur.RoleId == adminRoleId)
                .Select(ur => ur.UserId)
                .ToListAsync();

            var suggestions = await _context.ParentSuggestion
                .Where(ps =>
                    ps.SchoolId == schoolId &&
                    ps.AcademicyearId == academicYearId &&
                    adminUserIds.Contains(ps.Recipient))
                .Include(ps => ps.Parent) .Include(ps=>ps.SuggestionReply)// includes Parent for full name
                .ToListAsync();

            return suggestions;
        }
        public async Task<List<TeacherSuggestion>> GetSuggestionsForAdminAsync(int schoolId, int academicYearId)
        {
            // ✅ Step 1: Get Admin Role ID
            var adminRoleId = await _context.Roles
                .Where(r => r.Name == "Admin")
                .Select(r => r.Id)
                .FirstOrDefaultAsync();

            // ✅ Step 2: Get all Admin User IDs
            var adminUserIds = await _context.UserRoles
                .Where(ur => ur.RoleId == adminRoleId)
                .Select(ur => ur.UserId)
                .ToListAsync();

            // ✅ Step 3: Filter TeacherSuggestions where recipient is Admin and matches School + AcademicYear
            var suggestions = await _context.TeacherSuggestion
                .Where(s =>
                    s.SchoolId == schoolId &&
                    s.AcademicyearId == academicYearId &&
                    adminUserIds.Contains(s.RecipientId)
                )
                .Include(s => s.Teacher)
                .Include(s => s.Recipient)
                .Include(s => s.School)
                .Include(s => s.AcademicYear).Include(s=>s.RepliesToTeacherSuggestions)
                .ToListAsync();

            return suggestions;
        }
        public async Task<List<Adminsuggestion>> CreateAdminSuggestionsAsync(CreateAdminSuggestionDTO dto)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            var adminUser = await _context.Users.FindAsync(dto.AdminId);
            var adminRoles = await _userManager.GetRolesAsync(adminUser);
            if (adminRoles.Contains("it_head")|| adminRoles.Contains("super_admin"))
                throw new ArgumentException("you have no access to send suggestion.");

            var academicYear = await _context.AcademicYear
                .FirstOrDefaultAsync(a => a.AcademicYearId == dto.AcademicyearId && a.SchoolId == dto.SchoolId);

            if (academicYear == null)
                throw new ArgumentException("Invalid academic year for the given school.");

            var createdSuggestions = new List<Adminsuggestion>();

            foreach (var recipientId in dto.RecipientIds.Distinct())
            {
                var recipient = await _context.Users.FirstOrDefaultAsync(u => u.Id == recipientId);
                if (recipient == null || recipient.SchoolId != dto.SchoolId)
                    continue;

                var roles = await _userManager.GetRolesAsync(recipient);

                if (roles.Contains("Parent"))
                {
                    if (dto.studentId == null)
                        throw new ArgumentException($"StudentId is required when sending to parent with ID {recipient.Id}");

                    bool isLinked = await _context.ParentStudents
                        .AnyAsync(ps => ps.StudentId == dto.studentId && ps.ParentId == recipient.Id);

                    if (!isLinked)
                        throw new ArgumentException($"StudentId {dto.studentId} is not linked to parent {recipient.Id}");
                }
                else
                {
                    if (dto.studentId != null)
                        throw new ArgumentException($"StudentId should not be provided when recipient {recipient.Id} is not a parent.");
                }

                var suggestion = new Adminsuggestion
                {
                    RecipientId = recipient.Id,
                    AdminId = dto.AdminId,
                    Subject = dto.Subject,
                    Message = dto.Message,
                    CreatedDate = DateTime.UtcNow,
                    AcademicyearId = dto.AcademicyearId,
                    SchoolId = dto.SchoolId,
                    category = dto.Category,
                    IsRead = false,
                    studentId = dto.studentId
                };

                await _context.Adminsuggestions.AddAsync(suggestion);
                createdSuggestions.Add(suggestion);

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

                    await _context.Notifications.AddAsync(new Notification
                    {
                        Title = $"New Suggestion from Admin for {studentName}",
                        Message = $"You have received a new suggestion from Admin regarding {dto.Subject}",

                        CreatedAt = DateTime.UtcNow,
                        IsRead = false,
                        ParentId = recipient.Id,
                        Sender = dto.AdminId
                    });
                }
                else if (roles.Contains("Teacher"))
                {
                    await _context.TeacherNotifications.AddAsync(new TeacherNotification
                    {
                        Title = "New Suggestion from Admin",
                        Message = dto.Subject,
                        CreatedAt = DateTime.UtcNow,
                        IsRead = false,
                        RecipientUserId = recipient.Id,
                        SenderUserId = dto.AdminId,
                        SenderRole = "Admin",
                        StudentId = null
                    });
                }
            }

            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            return createdSuggestions;
        }

        public async Task<string> replyadminsuggestions(CreateAdminReply dto)
        {
            var teacherExists = await _context.TeacherSuggestion.AnyAsync(s => s.Id == dto.SuggestionId&&s.TeacherId==dto.SenderId);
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

            var parentExists = await _context.ParentSuggestion.AnyAsync(s => s.SuggestionId == dto.SuggestionId&&s.ParentId==dto.SenderId);
            if (parentExists)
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

            throw new ArgumentException("Suggestion ID not found in either parent or Teacher suggestions.");

        }

public async Task<List<AdminSuggestionWithRepliesDTO>> GetSuggestionsByAdminToTeachersAsync(string adminId)
        {  //Get all teacherIds
            var teacherIds = await _context.Teacher.Select(t => t.Id).ToListAsync();
            Console.WriteLine("Teacher IDs:");
            //get suggestion by filter the teacherid in teacherIds list
            var suggestion = await _context.Adminsuggestions.Where(a => a.AdminId == adminId && teacherIds.Contains(a.RecipientId)
            &&a.AdminSuggestionReplies.Any())
                .Include(a => a.Recipient)
                .Include(a => a.AdminSuggestionReplies)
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
                Replies = s.AdminSuggestionReplies.Select(r => new ReplyDTO
                {
                    ReplyId = r.ReplyId,
                    CreatedDate = r.CreatedDate,
                    Reply = r.Reply
                }).ToList()
            }).ToList();
            return result;
        }
        public async Task<List<parentsuggestionrepliesdto>> GetsuggestionbyparenttoadminAsync(string adminId)
        {
            //Get all parentIds
            var parentids = await _context.Parents.Select(p => p.Id).ToListAsync();

            var suggetion = await _context.Adminsuggestions.Where(s => s.AdminId == adminId && parentids.Contains(s.RecipientId)
            && s.AdminSuggestionReplies.Any()).Include(s => s.Recipient)
            .Include(s => s.AdminSuggestionReplies).ToListAsync();

            var result=suggetion.Select(s=>new parentsuggestionrepliesdto{
                SuggestionId=s.Id,
                Subject=s.Subject,
                Message=s.Message,
                CreatedDate=s.CreatedDate,
                RecipientId=s.RecipientId,
                RecipientName = s.Recipient != null
            ? $"{s.Recipient.FirstName} {(string.IsNullOrWhiteSpace(s.Recipient.MiddleName) ? "" : s.Recipient.MiddleName + " ")}{s.Recipient.LastName}"
            : "",
                studentname = s.Student != null
    ? $"{s.Student.FirstName} {(string.IsNullOrWhiteSpace(s.Student.MiddelName) ? "" : s.Student.MiddelName + " ")}{s.Student.LastName}"
    : "",
                Replies = s.AdminSuggestionReplies.Select(r => new ReplyDTO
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







    