using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.ModelDTO.NoticeDTO;
using SMSystem.Entity.Models;
using SMSystem.Services.Interfaces;
using SMSystem.Services.Service.pushnotificationservices;

namespace SMSystem.Services.Repository
{
    public class NoticeRepository : NoticeInterface
    {
        private readonly ApplicationDbContext _context;
        private readonly NotificationService _notificationservice;
        private readonly PushNotificationService _push;

        // Constructor
        public NoticeRepository(ApplicationDbContext context, NotificationService notificationservice, PushNotificationService push)
        {
            _context = context;
            _notificationservice = notificationservice;
            _push = push;
        }

        public async Task<Notice?> CreateNoticeAsync(CreateNoticeDTO notice)
        {
            var school = await _context.Schools.FindAsync(notice.SchoolId);
            if (school == null)
                throw new Exception("Cannot find the school details.");

            // ✅ Validate Academic Year
            var academicYear = await _context.AcademicYear
                .FirstOrDefaultAsync(a => a.AcademicYearId == notice.AcademicYearId && a.SchoolId == notice.SchoolId);
            if (academicYear == null)
                throw new Exception("Invalid Academic Year for the selected school.");

            // Check for duplicate notices
            var existingNotice = await _context.Notice
                .Include(n => n.NoticeRecipients)
                .Include(n => n.NoticeClasses)
                .FirstOrDefaultAsync(n =>
                    n.Title == notice.Title &&
                    n.Date == notice.Date &&
                    n.SchoolId == notice.SchoolId &&
                    n.AcademicYearId == notice.AcademicYearId &&
                    n.NoticeRecipients.Any(r => notice.RecipientRoleIds.Contains(r.RoleId)) &&
                    n.NoticeClasses.Any(c => notice.ClassIds.Contains(c.ClassId.ToString()))
                );

            if (existingNotice != null)
                throw new Exception("A similar notice already exists for the same school, academic year, recipients, and classes.");

            // Validate roles
            if (notice.RecipientRoleIds.Contains("All"))
            {
                if (!await _context.Roles.AnyAsync())
                    throw new Exception("No roles available in the system.");
            }
            else
            {
                var roles = await _context.Roles
                    .Where(r => notice.RecipientRoleIds.Contains(r.Id))
                    .ToListAsync();

                if (roles.Count != notice.RecipientRoleIds.Count)
                    throw new Exception("Some roles are invalid or not found.");
            }

            // Validate classes
            if (notice.ClassIds.Contains("All"))
            {
                var classes = await _context.Classes
                    .Where(c => c.SchoolId == notice.SchoolId)
                    .ToListAsync();

                if (!classes.Any())
                    throw new Exception("No classes are associated with the specified school.");
            }
            else
            {
                var classes = await _context.Classes
                    .Where(c => notice.ClassIds.Contains(c.ClassId.ToString()) && c.SchoolId == notice.SchoolId)
                    .ToListAsync();

                if (classes.Count != notice.ClassIds.Count)
                    throw new Exception("Some class details are invalid");
            }

            // ✅ Create new Notice object
            var newNotice = new Notice
            {
                Title = notice.Title.Trim(),
                Date = notice.Date,
                StartTime = notice.StartTime,
                EndTime = notice.EndTime,
                Message = notice.Message,
                SchoolId = notice.SchoolId,
                AcademicYearId = notice.AcademicYearId, // ✅ Assign academic year
                NoticeRecipients = new List<NoticeRecipient>(),
                NoticeClasses = new List<NoticeClass>(),
                createdby=notice.createdbyId,
            };

            // Add recipients
            var rolesToAdd = notice.RecipientRoleIds.Contains("All")
                ? await _context.Roles.ToListAsync()
                : await _context.Roles.Where(r => notice.RecipientRoleIds.Contains(r.Id)).ToListAsync();

            foreach (var role in rolesToAdd)
            {
                newNotice.NoticeRecipients.Add(new NoticeRecipient
                {
                    RoleId = role.Id,
                    RoleName = role.Name
                });
            }

            // Add classes
            var classesToAdd = notice.ClassIds.Contains("All")
                ? await _context.Classes.Where(c => c.SchoolId == notice.SchoolId).ToListAsync()
                : await _context.Classes.Where(c => notice.ClassIds.Contains(c.ClassId.ToString())).ToListAsync();

            foreach (var cls in classesToAdd)
            {
                newNotice.NoticeClasses.Add(new NoticeClass
                {
                    ClassId = cls.ClassId,
                    ClassName = cls.Name
                });
            }

            // Save to DB
            _context.Notice.Add(newNotice);
            await _context.SaveChangesAsync();

            // Notify Teachers
            var teacherRole = await _context.Roles.FirstOrDefaultAsync(r => r.Name == "Teacher");

            if (teacherRole != null &&
                (notice.RecipientRoleIds.Contains("All") || notice.RecipientRoleIds.Contains(teacherRole.Id)))
            {
                var teacherUserIds = await _context.UserRoles
                    .Where(ur => ur.RoleId == teacherRole.Id)
                    .Select(ur => ur.UserId)
                    .ToListAsync();

                var teacherNotifications = teacherUserIds.Select(teacherUserId => new TeacherNotification
                {
                    Title = "New Notice",
                    Message = notice.Title,
                    RecipientUserId = teacherUserId,
                    CreatedAt = DateTime.Now,
                    IsRead = false,
                    StudentId = null
                }).ToList();

                _context.TeacherNotifications.AddRange(teacherNotifications);
                await _context.SaveChangesAsync();
            }

            return newNotice;
        }



        public async Task<List<Notice>> GetAllAsync(int schoolId,int? academicYearId = null)
        {
            var query = _context.Notice
                .Where(s => s.SchoolId == schoolId && s.isPublished == true);

            if (academicYearId.HasValue && academicYearId.Value > 0)
            {
                query = query.Where(n => n.AcademicYearId == academicYearId.Value);
            }

            return await query
                .Include(n => n.NoticeRecipients)
                .Include(n => n.NoticeClasses)
                .OrderByDescending(n => n.NoticeId)
                .ToListAsync();
        }

        public async Task<List<Notice>> GetAllAsyncadded(int schoolId, string createdbyId, int? academicYearId = null)
        {
            var query = _context.Notice
                .Where(s => s.SchoolId == schoolId && s.isPublished == false&&s.createdby==createdbyId);
            if (academicYearId.HasValue && academicYearId.Value > 0)
            {
                query = query.Where(n => n.AcademicYearId == academicYearId.Value);
            }

            return await query
                .Include(n => n.NoticeRecipients)
                .Include(n => n.NoticeClasses)
                .OrderByDescending(n => n.NoticeId)
                .ToListAsync();
        }

        public async Task<Notice?> GetNoticeByIdAsync(int id)
        {
            var notice = await _context.Notice
                .Include(n => n.NoticeRecipients)
                .Include(n => n.NoticeClasses)
                .FirstOrDefaultAsync(c => c.NoticeId == id);

            return notice;
        }

        public async Task<List<Notice?>> GetNoticeByRoleAsync(string roleId)
        {
            var rolePattern = $"%{roleId}%";
            var notices = await _context.Notice
                //.Where(c => !string.IsNullOrEmpty(c.Recipient) && (
                //c.Recipient == roleId ||
                //EF.Functions.Like(c.Recipient, $"{roleId},%") ||
                //EF.Functions.Like(c.Recipient, $"%,{roleId},%") ||
                //EF.Functions.Like(c.Recipient, $"%,{roleId}")
                //))
                .ToListAsync();

            return notices;
        }


        public async Task<Notice> UpdateNoticeAsync(int id, UpdateNoticeDto notice)
        {
            var existingNotice = await _context.Notice
                .Include(n => n.NoticeRecipients)
                .Include(n => n.NoticeClasses)
                .FirstOrDefaultAsync(n => n.NoticeId == id);

            if (existingNotice == null) return null;

            // Update basic properties
            existingNotice.Title = notice.Title;
            existingNotice.Date = notice.Date;
            existingNotice.Message = notice.Message;
            existingNotice.StartTime = notice.StartTime;
            existingNotice.EndTime = notice.EndTime;
            existingNotice.AcademicYearId = notice.AcademicYearId; // ✅ New line for AcademicYearId

            // Optionally: Validate AcademicYear exists
            var academicYearExists = await _context.AcademicYear.AnyAsync(a => a.AcademicYearId == notice.AcademicYearId);
            if (!academicYearExists)
                throw new Exception("Invalid AcademicYearId.");

            // Remove and reassign recipients and classes
            _context.NoticeRecipients.RemoveRange(existingNotice.NoticeRecipients);
            _context.NoticeClasses.RemoveRange(existingNotice.NoticeClasses);

            // Add new recipients
            var recipientRoles = await FetchRolesAsync(notice.RecipientRoleIds);
            foreach (var role in recipientRoles)
            {
                existingNotice.NoticeRecipients.Add(new NoticeRecipient
                {
                    RoleId = role.Id,
                    RoleName = role.Name
                });
            }

            // Add new classes
            var recipientClasses = await FetchClassesAsync(notice.ClassIds, notice.SchoolId);
            foreach (var cls in recipientClasses)
            {
                existingNotice.NoticeClasses.Add(new NoticeClass
                {
                    ClassId = cls.ClassId,
                    ClassName = cls.Name
                });
            }

            _context.Notice.Update(existingNotice);
            await _context.SaveChangesAsync();

            return existingNotice;
        }


        public async Task<Notice> DeleteNoticeAsync(int id)
        {
            var notice = await _context.Notice.FirstOrDefaultAsync(n => n.NoticeId == id);
            if (notice != null)
            {
                _context.Notice.Remove(notice);
                await _context.SaveChangesAsync();
            }
            return notice;
        }

        public async Task<List<Notice>> GetNoticeForTeacherAsync(string teacherId, string teacherRole)
        {
            var teacher = await _context.Users
                        .Include(t => t.AssignTeachers)
                        .ThenInclude(c => c.Class)
                            .ThenInclude(d => d.Divisions)
                    .FirstOrDefaultAsync(t => t.Id == teacherId);

            if (teacher == null)
            {
                return null;
            }

            var classIds = teacher.AssignTeachers.Select(ct => ct.class_id).Distinct().ToList();
            //var divisionIds = teacher.classtimetables.Select(ct => ct.divisionId).Distinct().ToList();

            var notices = await _context.Notice
                                .Include(n => n.NoticeRecipients)
                                .Include(n => n.NoticeClasses)
                                .Where(n => n.NoticeRecipients.Any(nr => nr.RoleId == teacherRole) &&
                                n.NoticeClasses.Any(nc => classIds.Contains(nc.ClassId) && n.isPublished)
                                //&& n.NoticeDivisions.Any(nd => divisionIds.Contains(nd.DivisionId))
                                )
                                .ToListAsync();

            return notices;
        }

        public async Task<List<Notice>> GetNoticeForParentAsync(string studentId, string parentId, DateOnly? startDate = null, DateOnly? endDate = null)
        {
            var student = await _context.ParentStudents
                            .Where(ps => ps.ParentId == parentId && ps.StudentId.ToString() == studentId)
                            .Include(ps => ps.Student)
                                .ThenInclude(s => s.Class)
                                    .ThenInclude(c => c.Divisions)
                            .Select(ps => ps.Student)
                            .FirstOrDefaultAsync();

            if (student == null)
            {
                throw new Exception("No student found for the given parent and student data");
            }

            var studentClassId = student.ClassId;

            var query = _context.Notice
                                .Where(n => n.NoticeClasses.Any(nc => nc.ClassId == studentClassId) &&
                                            n.NoticeRecipients.Any(nr => nr.Role.Name == "Parent") &&
                                            n.isPublished)
                                .Include(n => n.NoticeRecipients)
                                .Include(n => n.NoticeClasses)
                                .AsQueryable();

            // Apply date range filter if provided
            if (startDate.HasValue && endDate.HasValue)
            {
                query = query.Where(n => n.Date >= startDate.Value && n.Date <= endDate.Value);
            }
            else if (startDate.HasValue)
            {
                query = query.Where(n => n.Date >= startDate.Value);
            }
            else if (endDate.HasValue)
            {
                query = query.Where(n => n.Date <= endDate.Value);
            }

            return await query.ToListAsync();
        }


        public async Task<string?> PublishNoticeAsync(int noiceId, int schoolId, bool status)
        {
            Notice? notice = await _context.Notice
                       .FirstOrDefaultAsync(n => n.NoticeId == noiceId && n.SchoolId == schoolId);

            if (notice == null) return null;

            // ✅ CRITICAL FIX: Validate notice date before publishing
            if (status) // Only validate when publishing (not when reverting)
            {
                var today = DateOnly.FromDateTime(DateTime.Today);
                if (notice.Date < today)
                {
                    throw new Exception($"Cannot publish notice with past date ({notice.Date:dd MMM yyyy}). Please update the notice date to today or a future date before publishing.");
                }
            }

            notice.isPublished = status;

            await _context.SaveChangesAsync();
            
            // Rest of the existing code remains the same...
            if (status)
            {
                var acceptedNames = new[] { "school notice notification" };

                var notifControls = await _context.Notificationcontrols
      .Include(n => n.NotificationChannels)
      .Where(n =>
          n.Enable == true &&
          acceptedNames.Contains(n.NotificationName.Trim().ToLower()) &&
          n.SchoolId == schoolId &&
          n.parentnotify == true
      )
      .ToListAsync(); // ✅ Force query execution before using Array.IndexOf

                var notifControl = notifControls
                    .OrderBy(n => Array.IndexOf(acceptedNames, n.NotificationName.Trim().ToLower()))
                    .FirstOrDefault();


                if (notifControl != null)
                {
                    // Parents
                    var parentChannels = notifControl.NotificationChannels
                        .Where(nc => nc.UserType.Equals("Parent", StringComparison.OrdinalIgnoreCase))
                        .Select(nc => nc.NotificationChannelName.ToLower())
                        .Distinct()
                        .ToList();

                    bool sendPush = parentChannels.Contains("pushnotification");
                    bool saveToDb = parentChannels.Contains("notification");

                    var noticeMessage = $"New Notice: {notice.Title} ({notice.Date:dd MMM yyyy})";

                    if (saveToDb || sendPush)
                    {
                        var parentIds = await _context.Students
                            .Where(s => s.SchoolId == schoolId)
                            .SelectMany(s => s.ParentStudents
                                .Where(ps => ps.Parent.isParentLoginRequired == true)
                                .Select(ps => ps.Parent.Id))
                            .Distinct()
                            .ToListAsync();

                        if (saveToDb)
                        {
                            await _notificationservice.SaveParentNotificationsAsync(
                                parentIds,
                                "School Notice Notification",
                                noticeMessage,
                                "Admin"
                            );
                        }

                        if (sendPush)
                        {
                            var playerIds = await _context.UserDevices
                                .Where(d => parentIds.Contains(d.UserId))
                                .Select(d => d.DeviceId)
                                .ToListAsync();

                            await _push.SendPushNotificationAsync(
                                "School Notice Notification",
                                noticeMessage,
                                playerIds
                            );
                        }
                    }

                    // Teachers
                    var teacherChannels = notifControl.NotificationChannels
                        .Where(nc => nc.UserType.Equals("Teacher", StringComparison.OrdinalIgnoreCase))
                        .Select(nc => nc.NotificationChannelName.ToLower())
                        .Distinct()
                        .ToList();

                    bool sendPushToTeachers = teacherChannels.Contains("pushnotification");
                    bool saveToDbTeachers = teacherChannels.Contains("notification");

                    if (saveToDbTeachers || sendPushToTeachers)
                    {
                        var teacherIds = await _context.Users
                            .Where(t => t.SchoolId == schoolId)
                            .Select(t => t.Id)
                            .Distinct()
                            .ToListAsync();

                        if (saveToDbTeachers)
                        {
                            await _notificationservice.SaveTeacherNotificationsAsync(
                                teacherIds,
                                "School Notice Notification",
                                noticeMessage,
                                "Admin"
                            );
                        }

                        if (sendPushToTeachers)
                        {
                            var teacherPlayerIds = await _context.UserDevices
                                .Where(d => teacherIds.Contains(d.UserId))
                                .Select(d => d.DeviceId)
                                .ToListAsync();

                            await _push.SendPushNotificationTeacherAsync(
                                "School Notice Notification",
                                noticeMessage,
                                teacherPlayerIds
                            );
                        }
                    }
                    // 🔸 SUPERADMINS (same as in Event)
                    var superAdminChannels = notifControl.NotificationChannels
                        .Where(nc => nc.UserType.Equals("SuperAdmin", StringComparison.OrdinalIgnoreCase))
                        .Select(nc => nc.NotificationChannelName.ToLower())
                        .Distinct()
                        .ToList();

                    bool sendPushToSuperAdmin = superAdminChannels.Contains("pushnotification");
                    bool saveToDbSuperAdmin = superAdminChannels.Contains("notification");

                    if (saveToDbSuperAdmin || sendPushToSuperAdmin)
                    {
                        var superAdminIds = await (
                            from user in _context.Users
                            join userRole in _context.UserRoles on user.Id equals userRole.UserId
                            join role in _context.Roles on userRole.RoleId equals role.Id
                            where role.Name == "super_admin"
                            select user.Id
                        ).Distinct().ToListAsync();

                        if (saveToDbSuperAdmin)
                        {
                            await _notificationservice.SavesuperadminNotificationsAsync(
                                superAdminIds,
                                "School Notice Notification",
                                noticeMessage,
                                "Admin"
                            );
                        }

                    }
                }
                }
            if (!notice.isPublished) return "The notice publication has been successfully reverted.";
            return "The notice has been successfully published.";


        }
        // Private class

        private async Task<List<IdentityRole>> FetchRolesAsync(IEnumerable<string> recipientRoleIds)
        {
            if (recipientRoleIds.Contains("All"))
            {
                // Fetch all roles if "All" is selected
                var roles = await _context.Roles.ToListAsync();
                if (!roles.Any()) throw new Exception("No roles available in the system.");
                return roles;
            }

            // Fetch specified roles
            var selectedRoles = await _context.Roles
                .Where(r => recipientRoleIds.Contains(r.Id))
                .ToListAsync();

            if (selectedRoles.Count != recipientRoleIds.Count())
                throw new Exception("Some roles are invalid or not found.");

            return selectedRoles;
        }
        public async Task<bool> DeleteAllByParentIdAsync(string parentId)
        {
            var notifications = await _context.Notifications.Where(n => n.ParentId == parentId).ToListAsync();

            if (!notifications.Any())
                return false;

            _context.Notifications.RemoveRange(notifications);
            await _context.SaveChangesAsync();

            return true;
        }

        private async Task<List<Class>> FetchClassesAsync(IEnumerable<string> classIds, int schoolId)
        {
            if (classIds.Contains("All"))
            {
                // Fetch all classes for the school if "All" is selected
                var allClasses = await _context.Classes
                    .Where(c => c.SchoolId == schoolId)
                    .ToListAsync();

                if (!allClasses.Any()) throw new Exception("No classes are associated with the specified school.");
                return allClasses;
            }

            // Fetch specific classes
            var selectedClasses = await _context.Classes
                .Where(c => classIds.Contains(c.ClassId.ToString()) && c.SchoolId == schoolId)
                .ToListAsync();

            if (selectedClasses.Count != classIds.Count())
                throw new Exception("Some class details are invalid.");

            return selectedClasses;
        }
        public async Task<List<NoticeResponseDTO>> GetNoticesByTeacherAsync(string teacherId, int academicYearId)
        {
            // Get teacher's allocated class IDs
            var allocatedClassIds = await _context.TeacherAllocations
                .Where(ta => ta.TeacherId == teacherId && ta.AcademicYearId == academicYearId)
                .Select(ta => ta.ClassId)
                .Distinct()
                .ToListAsync();
            var today = DateOnly.FromDateTime(DateTime.Today);
            // Get notices targeting those classes and recipients with role "Teacher"
            var notices = await _context.Notice
                .Where(n => n.AcademicYearId == academicYearId && n.isPublished&&n.Date>=today)
                .Where(n => n.NoticeClasses.Any(nc => allocatedClassIds.Contains(nc.ClassId)))
                .Where(n => n.NoticeRecipients.Any(nr => nr.RoleName == "Teacher"))
                .Select(n => new NoticeResponseDTO
                {
                    Title = n.Title,
                    Message = n.Message,
                    Date=n.Date,
                    StartTime = n.StartTime.HasValue ? n.StartTime.Value.ToString("hh:mm tt") : null,
                    EndTime = n.EndTime.HasValue ? n.EndTime.Value.ToString("hh:mm tt") : null,
                    
                })
                .ToListAsync();

            return notices;
        }
        public async Task<List<TeacherNoticeDTO>> GetNoticesForTeacherAsync(string teacherId, int academicYearId)
        {
            var allocatedClassIds = await _context.TeacherAllocations
                 .Where(ta => ta.TeacherId == teacherId && ta.AcademicYearId == academicYearId)
                 .Select(ta => ta.ClassId)
                 .Distinct()
                 .ToListAsync();
            var today = DateOnly.FromDateTime(DateTime.Today);
            var assignedClassIds = await _context.Assignteachers
        .Where(at => at.teacher_id == teacherId)
        .Select(at => at.class_id)
        .Distinct()
        .ToListAsync();

            // ✅ Combine both (allocated + assigned)
            var allClassIds = allocatedClassIds
                .Union(assignedClassIds)
                .Distinct()
                .ToList();

            // Fetch notices relevant to these classes and the "Teacher" role
            var notices = await _context.Notice
                .Where(n => n.AcademicYearId == academicYearId && n.isPublished && n.Date >= today)
                .Where(n => n.NoticeClasses.Any(nc => allClassIds.Contains(nc.ClassId)))
                .Where(n => n.NoticeRecipients.Any(nr => nr.RoleName == "teacher_academic_admin"))
                .Select(n => new TeacherNoticeDTO
                {
                    Title = n.Title,
                    Date = n.Date,
                    IssuedBy = "AdminOffice",
                    Participants = string.Join(", ", n.NoticeRecipients
                                              .Select(r => r.RoleName)
                                              .Distinct()),
                    StartTime = n.StartTime.HasValue ? n.StartTime.Value.ToString("hh:mm tt") : null,
                    EndTime = n.EndTime.HasValue ? n.EndTime.Value.ToString("hh:mm tt") : null,
                    Remarks = n.Message
                })
                .ToListAsync();

            return notices;
        }

        public async Task<NoticeHomeworkCountResponse> GetNoticeAndHomeworkCountAsync(int studentId, string parentId)
        {
            // 🔹 Get student details linked to this parent
            var student = await _context.ParentStudents
                            .Where(ps => ps.ParentId == parentId && ps.StudentId == studentId)
                            .Include(ps => ps.Student)
                            .ThenInclude(s => s.Class)
                            .ThenInclude(c => c.Divisions)
                            .Select(ps => ps.Student)
                            .FirstOrDefaultAsync();

            if (student == null)
                throw new Exception("No student found for the given parent and student data");

            var studentClassId = student.ClassId;

            // 🔹 Convert current UTC date to DateOnly
            DateOnly todayDate = DateOnly.FromDateTime(DateTime.UtcNow);

            // 🔹 Count of parent notices created today
            int noticeCount = await _context.Notice
                .Where(n =>
                    n.NoticeClasses.Any(nc => nc.ClassId == studentClassId) &&
                    n.NoticeRecipients.Any(nr => nr.Role.Name == "Parent") &&
                    n.isPublished &&
                    n.CreatedDate.HasValue &&
                    n.CreatedDate.Value.Date == DateTime.UtcNow.Date)
                .CountAsync();

            // 🔹 Fetch all homeworks for the student's class/division
            var homeworks = await _context.Homework
                .Include(h => h.HomeworkCorrection)
                .Where(h => h.classId == student.ClassId && h.DivisionId == student.DivisionId)
                .ToListAsync();

            // 🔹 Count how many homeworks are not yet submitted by this student
            int homeworkCount = homeworks
                .Count(h => !h.HomeworkCorrection.Any(c => c.StudentId == student.StudentId));

            // 🔹 Return combined result
            return new NoticeHomeworkCountResponse
            {
                NoticeCount = noticeCount,
                HomeworkCount = homeworkCount
            };
        }

    }
}




