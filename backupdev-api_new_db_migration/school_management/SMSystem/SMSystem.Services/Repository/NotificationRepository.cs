using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.Models;
using SMSystem.Services.Interfaces;
using System.Text.Json;
using SMSystem.Services.Service.pushnotificationservices;
using SMSystem.Services.Service.OtpServices;


namespace SMSystem.Services.Repository
{
    public class NotificationRepository : INotificationRepository
    {
        private readonly ApplicationDbContext _context;
        private readonly PushNotificationService _pushNotificationService;
        private readonly NotificationService _notificationService;
        private readonly OtpService _otpService;

        public NotificationRepository(ApplicationDbContext context, PushNotificationService pushNotificationService, NotificationService notificationService)
        {
            _context = context;
            _pushNotificationService = pushNotificationService;
            _notificationService = notificationService;
        }

        public async Task<int> GetUnreadCountAsync(string parentId)
        {
            return await _context.Notifications.CountAsync(n => !n.IsRead && n.ParentId == parentId);
        }
        public async Task<int> GetUnreadCountAdminAsync(string adminId)
        {
            return await _context.Adminnotifications.CountAsync(n => !n.IsRead && n.ReceiverId == adminId);
        }
        public async Task<int> GetUnreadCountSuperadminAsync(string superadminId)
        {
            return await _context.Superadminnotifications.CountAsync(n => !n.IsRead && n.ReceiverId == superadminId);
        }

        public async Task AddAsync(Notification notification)
        {
            var parentExists = await _context.Parents.AnyAsync(p => p.Id == notification.ParentId);
            if (!parentExists)
            {
                throw new Exception("Parent not found.");
            }

            await _context.Notifications.AddAsync(notification);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<Notification>> GetAllByParentIdAsync(string parentId)
        {
            var cutoffDate = DateTime.Now.AddDays(-30);
            return await _context.Notifications
                .Where(n => n.ParentId == parentId&& n.CreatedAt >= cutoffDate)
                .OrderByDescending(n => n.CreatedAt)
                .ToListAsync();
        }
        public async Task<IEnumerable<Adminnotification>> GetAllByAdminIdAsync(string adminId)
        {
            var cutoffDate = DateTime.UtcNow.AddDays(-30); // last 30 days

            return await _context.Adminnotifications
                .Include(a => a.Applicationuser)
                .Where(a => a.ReceiverId == adminId && a.CreatedAt >= cutoffDate)
                .OrderByDescending(a => a.CreatedAt)
                .ToListAsync();
        }
        public async Task<IEnumerable<Superadminnotification>> GetAllBysuperAdminIdAsync(string adminId)
        {
            var cutoffDate = DateTime.UtcNow.AddDays(-30); // last 30 days

            return await _context.Superadminnotifications
                .Include(a => a.Applicationuser)
                .Where(a => a.ReceiverId == adminId && a.CreatedAt >= cutoffDate)
                .OrderByDescending(a => a.CreatedAt)
                .ToListAsync();
        }

        public async Task<Notification> GetByIdAsync(int id)
        {
            return await _context.Notifications.FindAsync(id);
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
        public async Task<bool> DeleteAsync(int id, string parentId)
        {
            var notification = await _context.Notifications.FirstOrDefaultAsync(n => n.Id == id && n.ParentId == parentId);
            if (notification != null)
            {
                _context.Notifications.Remove(notification);
                await _context.SaveChangesAsync();
                return true;
            }
            return false;
        }

        public async Task<bool> MarkAsReadAsync(int notificationId)
        {
            var notification = await _context.Notifications.FindAsync(notificationId);
            if (notification == null)
            {
                return false;
            }

            notification.IsRead = true;
            _context.Notifications.Update(notification);
            await _context.SaveChangesAsync();
            return true;
        }
        public async Task<bool> MarkAsReadAdminAsync(int notificationId)
        {
            var notification = await _context.Adminnotifications.FindAsync(notificationId);
            if (notification == null)
            {
                return false;
            }

            notification.IsRead = true;
            _context.Adminnotifications.Update(notification);
            await _context.SaveChangesAsync();
            return true;
        }
        public async Task<bool> MarkAsReadSuperadminAsync(int notificationId)
        {
            var notification = await _context.Superadminnotifications.FindAsync(notificationId);
            if (notification == null)
            {
                return false;
            }

            notification.IsRead = true;
            _context.Superadminnotifications.Update(notification);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task SendTeacherBirthdayNotificationsAsync()
        {
            var today = DateOnly.FromDateTime(DateTime.Today);

            var birthdayTeachers = await _context.Teacher
                .Where(t => t.DOB.HasValue && t.DOB.Value.Day == today.Day && t.DOB.Value.Month == today.Month && !t.IsDeleted)
                .Include(t => t.TeacherAllocation)
                    .ThenInclude(ta => ta.Class)
                .Include(t => t.TeacherAllocation)
                    .ThenInclude(ta => ta.Division)
                .ToListAsync();

            if (!birthdayTeachers.Any())
                return;

            var schoolId = birthdayTeachers.First().SchoolId;

            var notifControl = await _context.Notificationcontrols
                .Include(n => n.NotificationChannels)
                .FirstOrDefaultAsync(n =>
                    n.NotificationName.ToLower() == "Birthday" &&
                    n.SchoolId == schoolId);

            if (notifControl == null || notifControl.Enable != true || notifControl.teachernotify != true)
            {
                Console.WriteLine("🚫 Birthday notifications disabled or not configured for teachers.");
                return;
            }

            var allChannels = (
                (notifControl.Channelsnotification ?? string.Empty).ToLower()
                    .Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries)
                ).Union(
                    notifControl.NotificationChannels
                        .Where(nc => nc.UserType?.ToLower() == "teacher")
                        .Select(nc => nc.NotificationChannelName.ToLower())
                ).Distinct().ToList();

            bool sendPush = allChannels.Contains("pushnotification");
            bool saveToDb = allChannels.Contains("notification");

            foreach (var teacher in birthdayTeachers)
            {
                string message = $"Today is {teacher.FirstName} {teacher.LastName}'s birthday. Join us in wishing them a happy birthday!";

                //  Save in-app teacher notifications
                if (saveToDb)
                {
                    await _notificationService.SaveTeacherNotificationsAsync(
                        new List<string> { teacher.Id },
                        "Teacher Birthday 🎉",
                        message,
                        "System"
                    );
                }

                // Push teacher devices
                if (sendPush)
                {
                    var deviceIds = await _context.TeacherDevice
                        .Where(d => d.TeacherId == teacher.Id)
                        .Select(d => d.DeviceId)
                        .Distinct()
                        .ToListAsync();

                    if (deviceIds.Any())
                    {
                        await _pushNotificationService.SendPushNotificationTeacherAsync(
                            "Teacher Birthday 🎉",
                            message,
                            deviceIds
                        );
                    }
                }
            }
        }

        public async Task SendStudentBirthdayNotificationsAsync()
        {
            var today = DateOnly.FromDateTime(DateTime.Today);

            var birthdayStudents = await _context.Students
                .Where(s => s.dob.HasValue && s.dob.Value.Day == today.Day && s.dob.Value.Month == today.Month && !s.IsDeleted)
                .ToListAsync();

            Console.WriteLine($" Total birthday students today: {birthdayStudents.Count}");

            if (!birthdayStudents.Any())
                return;

            var schoolId = birthdayStudents.First().SchoolId;

            var notifControl = await _context.Notificationcontrols
                .Include(n => n.NotificationChannels)
                .FirstOrDefaultAsync(n =>
                    n.NotificationName.ToLower() == "Birthday" &&
                    n.SchoolId == schoolId);

            if (notifControl == null || notifControl.Enable != true || notifControl.parentnotify != true)
            {
                Console.WriteLine("🚫 Birthday notifications disabled or not configured for parents.");
                return;
            }

            var allChannels = (
                (notifControl.Channelsnotification ?? string.Empty).ToLower()
                    .Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries)
                ).Union(
                    notifControl.NotificationChannels
                        .Where(nc => nc.UserType?.ToLower() == "parent")
                        .Select(nc => nc.NotificationChannelName.ToLower())
                ).Distinct().ToList();

            bool sendPush = allChannels.Contains("pushnotification");
            bool saveToDb = allChannels.Contains("notification");

            var notifiedSet = new HashSet<string>();

            foreach (var birthdayStudent in birthdayStudents)
            {
                var classmates = await _context.Students
                    .Where(s => s.ClassId == birthdayStudent.ClassId &&
                                s.DivisionId == birthdayStudent.DivisionId &&
                                s.SchoolId == birthdayStudent.SchoolId &&
                                s.StudentId != birthdayStudent.StudentId &&
                                !s.IsDeleted)
                    .Include(s => s.ParentStudents)
                        .ThenInclude(ps => ps.Parent)
                    .ToListAsync();

                foreach (var classmate in classmates)
                {
                    foreach (var parentLink in classmate.ParentStudents)
                    {
                        var parent = parentLink.Parent;
                        if (parent == null || parent.isParentLoginRequired != true) continue;

                        string key = $"{birthdayStudent.StudentId}-{parent.Id}";
                        if (notifiedSet.Contains(key)) continue;

                        // 💾 Save in-app notification
                        if (saveToDb)
                        {
                            await _notificationService.SaveParentNotificationsAsync(
                                new List<string> { parent.Id },
                                "Student Birthday 🎉",
                                $"Today is {birthdayStudent.FirstName} {birthdayStudent.LastName}'s birthday. Let's celebrate together!",
                                "System"
                            );
                        }

                        // 📲 Push notification
                        if (sendPush)
                        {
                            var deviceIds = await _context.ParentDevices
                                .Where(d => d.ParentId == parent.Id)
                                .Select(d => d.DeviceId)
                                .Distinct()
                                .ToListAsync();

                            if (deviceIds.Any())
                            {
                                await _pushNotificationService.SendPushNotificationAsync(
                                    "Student Birthday 🎉",
                                    $"Today is {birthdayStudent.FirstName} {birthdayStudent.LastName}'s birthday.",
                                    deviceIds
                                );
                            }
                        }

                        notifiedSet.Add(key);
                    }
                }
            }
        }
        public async Task SendHomeworkReminderNotificationsAsync()
        {
            var tomorrow = DateOnly.FromDateTime(DateTime.Today.AddDays(1));

            //  Get all homework due tomorrow
            var homeworksDue = await _context.Homework
                .Include(h => h.Class)
                .Include(h => h.Division)
                .Include(h => h.Subject)
                .Where(h => h.DueDate == tomorrow)
                .ToListAsync();

            if (!homeworksDue.Any())
            {
                Console.WriteLine(" No homeworks due tomorrow.");
                return;
            }

            foreach (var hw in homeworksDue)
            {
                var schoolId = hw.Class.SchoolId;

                //  Get notification control for homework reminders
                var notifControl = await _context.Notificationcontrols
                    .Include(n => n.NotificationChannels)
                    .FirstOrDefaultAsync(n =>
                        n.NotificationName.ToLower() == "Homework Assigned" &&
                        n.SchoolId == schoolId);

                if (notifControl == null || notifControl.Enable != true || notifControl.parentnotify != true)
                {
                    Console.WriteLine($" Homework notifications disabled for school {schoolId}.");
                    continue;
                }

                var allChannels = (
                    (notifControl.Channelsnotification ?? string.Empty).ToLower()
                        .Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries)
                    ).Union(
                        notifControl.NotificationChannels
                            .Where(nc => nc.UserType?.ToLower() == "parent")
                            .Select(nc => nc.NotificationChannelName.ToLower())
                    ).Distinct().ToList();

                bool sendPush = allChannels.Contains("pushnotification");
                bool saveToDb = allChannels.Contains("notification");

                // Get all students of this class/division
                var students = await _context.Students
                    .Where(s => s.ClassId == hw.classId &&
                                s.DivisionId == hw.DivisionId &&
                                s.SchoolId == hw.Class.SchoolId &&
                                !s.IsDeleted)
                    .Include(s => s.ParentStudents)
                        .ThenInclude(ps => ps.Parent)
                    .ToListAsync();

                foreach (var student in students)
                {
                    // Check if student already submitted
                    bool submitted = await _context.HomeworkCorrections
                        .AnyAsync(c => c.HomeworkId == hw.HomeworkId && c.StudentId == student.StudentId);

                    if (submitted) continue; // skip if submitted

                    foreach (var parentLink in student.ParentStudents)
                    {
                        var parent = parentLink.Parent;
                        if (parent == null || parent.isParentLoginRequired != true) continue;

                        string title = "Homework Due Reminder 📘";
                        //string message = $" {hw.Subject.Name} homework is due tomorrow for {student.FirstName} {student.LastName}. Please ensure submission.";
                        // Build full name with middle name only if it's not empty
                        string fullName = string.Join(" ",
                            new[] { student.FirstName, student.MiddelName, student.LastName }
                            .Where(name => !string.IsNullOrWhiteSpace(name)));

                        string message = $"{hw.Subject.Name} homework is due tomorrow for {fullName}. Please ensure submission.";

                        // 💾 In-app notification
                        if (saveToDb)
                        {
                            await _notificationService.SaveParentNotificationsAsync(
                                new List<string> { parent.Id },
                                title,
                                message,
                                "System"
                            );
                        }

                        //  Push notification
                        if (sendPush)
                        {
                            var deviceIds = await _context.UserDevices
                                .Where(d => d.UserId == parent.Id)
                                .Select(d => d.DeviceId)
                                .Distinct()
                                .ToListAsync();

                            if (deviceIds.Any())
                            {
                                await _pushNotificationService.SendPushNotificationAsync(
                                    title,
                                    message,
                                    deviceIds
                                );
                            }
                        }
                    }
                }
            }
        }
        public async Task SendMeetingReminderNotificationsAsync()
        {
            var tomorrow = DateOnly.FromDateTime(DateTime.Today.AddDays(1));

            //  Get meetings scheduled for tomorrow
            var meetings = await _context.LiveMeetings
                .Include(m => m.Class)
                .Include(m => m.Division)
                .Where(m => m.MeetingStatus == Status.Scheduled &&
                            DateOnly.FromDateTime(m.Date) == tomorrow)
                .ToListAsync();

            if (!meetings.Any())
            {
                Console.WriteLine("📅 No meetings scheduled for tomorrow.");
                return;
            }

            foreach (var meeting in meetings)
            {
                var schoolId = meeting.SchoolId ?? 0;

                //  Get notification control for meetings
                var notifControl = await _context.Notificationcontrols
                    .Include(n => n.NotificationChannels)
                    .FirstOrDefaultAsync(n =>
                        n.NotificationName.ToLower() == "meeting reminder" &&
                        n.SchoolId == schoolId);

                if (notifControl == null || notifControl.Enable != true)
                {
                    Console.WriteLine($"⚠️ Meeting notifications disabled for school {schoolId}.");
                    continue;
                }

                var allChannels = (
                    (notifControl.Channelsnotification ?? string.Empty).ToLower()
                    .Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries)
                ).Union(
                    notifControl.NotificationChannels.Select(nc => nc.NotificationChannelName.ToLower())
                ).Distinct().ToList();

                bool sendPush = allChannels.Contains("pushnotification");
                bool saveToDb = allChannels.Contains("notification");

                string title = "Meeting Reminder";
                string message = $"Reminder: Meeting '{meeting.Title}' is scheduled tomorrow at {meeting.StartTime}.";

                //  Parents
                if (meeting.IncludeParents && notifControl.parentnotify == true)
                {
                    var parents = await _context.Students
                        .Where(s => s.ClassId == meeting.ClassId &&
                                    s.DivisionId == meeting.DivisionId &&
                                    s.SchoolId == meeting.SchoolId &&
                                    !s.IsDeleted)
                        .SelectMany(s => s.ParentStudents.Select(ps => ps.Parent))
                        .Where(p => p != null && p.isParentLoginRequired == true)
                        .ToListAsync();

                    var parentIds = parents.Select(p => p.Id).ToList();

                    if (saveToDb)
                        await _notificationService.SaveParentNotificationsAsync(parentIds, title, message, "System");

                    if (sendPush)
                    {
                        var deviceIds = await _context.UserDevices
                            .Where(d => parentIds.Contains(d.UserId))
                            .Select(d => d.DeviceId)
                            .Distinct()
                            .ToListAsync();

                        if (deviceIds.Any())
                            await _pushNotificationService.SendPushNotificationAsync(title, message, deviceIds);
                    }
                }

                //  Teachers
                if (meeting.IncludeTeachers && notifControl.teachernotify == true)
                {
                    var teacherIds = await _context.Teacher
                        .Where(t => t.SchoolId == meeting.SchoolId && !t.IsDeleted)
                        .Select(t => t.Id)
                        .ToListAsync();

                    if (saveToDb)
                        await _notificationService.SaveTeacherNotificationsAsync(teacherIds, title, message, "System");

                    if (sendPush)
                    {
                        var deviceIds = await _context.UserDevices
                            .Where(d => teacherIds.Contains(d.UserId))
                            .Select(d => d.DeviceId)
                            .Distinct()
                            .ToListAsync();

                        if (deviceIds.Any())
                            await _pushNotificationService.SendPushNotificationTeacherAsync(title, message, deviceIds);
                    }
                }
            }
        }

        public async Task SendTestNotification()
        {
            //  Put your test playerId here
            var testPlayerId = "dcd0c91c-abb7-4f46-9183-22a6c0f943d4";

            var playerIds = new List<string> { testPlayerId };

            await _pushNotificationService.SendPushNotificationTeacherAsync(
                "🚀 Test Notification",
                "This is a test push notification to teacher.",
                playerIds
            );
        }

        public async Task SendStudentFeeDueNotificationsAsync()
        {
            var today = DateOnly.FromDateTime(DateTime.Today);

            // 🔹 Step 1: Get all active transactions with due dates
            var transactions = await _context.StudentFeeTransactionHeaderSet
                .Where(f => !f.IsDeleted)
                .Include(f => f.Student)
                    .ThenInclude(s => s.ParentStudents)
                    .ThenInclude(ps => ps.Parent)
                .ToListAsync();

            if (!transactions.Any())
            {
                Console.WriteLine("⚠️ No fee transactions found.");
                return;
            }

            // 🔹 Step 2: Get the schoolId (assuming all belong to same school, else group by schoolId)
            var schoolId = transactions.First().SchoolId;

            // 🔹 Step 3: Fetch notification control once per school
            var notifControl = await _context.Notificationcontrols
                .Include(n => n.NotificationChannels)
                .FirstOrDefaultAsync(n =>
                    n.NotificationName.ToLower() == "fee reminder" &&
                    n.SchoolId == schoolId);

            if (notifControl == null || notifControl.Enable != true || notifControl.parentnotify != true)
            {
                Console.WriteLine("🚫 Fee notifications disabled or not configured for Parents.");
                return;
            }

            // 🔹 Step 4: Determine active channels
            var allChannels = (
                (notifControl.Channelsnotification ?? string.Empty).ToLower()
                    .Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries)
            ).Union(
                notifControl.NotificationChannels
                    .Where(nc => nc.UserType?.ToLower() == "parent")
                    .Select(nc => nc.NotificationChannelName.ToLower())
            ).Distinct().ToList();

            bool sendPush = allChannels.Contains("pushnotification");
            bool saveToDb = allChannels.Contains("notification");
            bool sendSms = allChannels.Contains("sms");

            // 🔹 Step 5: Process each transaction
            foreach (var fee in transactions)
            {
                var dueDate = fee.DueDate;
                var daysRemaining = (dueDate.ToDateTime(TimeOnly.MinValue) - DateTime.Today).Days;
                var daysPastDue = (DateTime.Today - dueDate.ToDateTime(TimeOnly.MinValue)).Days;

                var parentLinks = fee.Student.ParentStudents
                    .Where(ps => ps.Parent != null && ps.Parent.isParentLoginRequired == true)
                    .ToList();

                foreach (var parentLink in parentLinks)
                {
                    var parent = parentLink.Parent;
                    var parentId = parent.Id;
                    var studentName = $"{fee.Student.FirstName} {fee.Student.LastName}".Trim();

                    string title = "Fee Reminder";
                    string body = "";
                    bool push = false;
                    bool sms = false;

                    // 🔹 Reminder Logic
                    if (daysRemaining == 30)
                    {
                        push = true;
                        body = $"Fee payment for {studentName} is due on {dueDate:dd-MMM-yyyy}. Please plan ahead.";
                    }
                    else if (daysRemaining == 15)
                    {
                        sms = true;
                        body = $"Reminder: Fee for {studentName} is due on {dueDate:dd-MMM-yyyy}. Please pay before the due date.";
                    }
                    else if (daysPastDue > 0 && daysPastDue % 2 == 0)
                    {
                        push = sms = true;
                        body = $"Fee for {studentName} was due on {dueDate:dd-MMM-yyyy}. Please clear it immediately to avoid penalties.";
                    }

                    // 🔹 Skip if not matching any condition
                    if (!push && !sms) continue;

                    // 🔹 Save notification in DB (if configured)
                    if (saveToDb)
                        await SaveParentNotificationAsync(parentId, title, body, "System");

                    // 🔹 Send Push Notification
                    if (sendPush && push)
                    {
                        var devices = await _context.UserDevices
                            .Where(d => d.UserId == parentId)
                            .Select(d => d.DeviceId)
                            .Distinct()
                            .ToListAsync();

                        if (devices.Any())
                            await _pushNotificationService.SendPushNotificationAsync(title, body, devices);
                    }

                    // 🔹 Send SMS
                    if (sendSms && sms && !string.IsNullOrEmpty(parent.Mobile))
                        await _otpService.SendSmsAsync(parent.Mobile, body);
                }
            }

            Console.WriteLine("✅ Fee due notifications processed successfully.");
        }
        public async Task SendNotificationAsync(int studentId, string message, string type)
        {
            var student = await _context.Students
                .Include(s => s.ParentStudents)
                    .ThenInclude(ps => ps.Parent)
                .FirstOrDefaultAsync(s => s.StudentId == studentId);

            if (student == null) return;

            var parent = student.ParentStudents
                .Select(ps => ps.Parent)
                .FirstOrDefault(p => p != null);

            if (parent == null) return;

            if (type.Equals("Push", StringComparison.OrdinalIgnoreCase))
            {
                var devices = await _context.UserDevices
                    .Where(d => d.UserId == parent.Id)
                    .Select(d => d.DeviceId)
                    .Distinct()
                    .ToListAsync();

                if (devices.Any())
                    await _pushNotificationService.SendPushNotificationAsync("Fee Alert", message, devices);
            }
            else if (type.Equals("SMS", StringComparison.OrdinalIgnoreCase) && !string.IsNullOrEmpty(parent.Mobile))
            {
                await _otpService.SendSmsAsync(parent.Mobile, message);
            }
        }

        private async Task SaveParentNotificationAsync(string parentId, string title, string body, string createdBy)
        {
            var entity = new Notification
            {
                ParentId = parentId,
                Title = title,
                Message = body,
                CreatedAt = DateTime.UtcNow,
            };

            _context.Notifications.Add(entity);
            await _context.SaveChangesAsync();
        }

    }
}

    
