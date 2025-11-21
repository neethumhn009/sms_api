using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Humanizer;
using Microsoft.EntityFrameworkCore;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.ModelDTO.LeaveRequest;
using SMSystem.Entity.Models;
using SMSystem.Entity.Models.Shared;
using SMSystem.Entity.Models.TransportationModels;
using SMSystem.Services.Interfaces;
using SMSystem.Services.Service.pushnotificationservices;

namespace SMSystem.Services.Repository
{
    public class LeaveRequestRepository : ILeaveRequestInterface
    {
        private readonly ApplicationDbContext _context;
        private readonly PushNotificationService _pushService;
        private readonly NotificationService _notificationService;


        public LeaveRequestRepository(ApplicationDbContext context,PushNotificationService pushService, NotificationService notificationService)
        {
            _context = context;
            _pushService = pushService;
            _notificationService = notificationService;
        }
        public async Task<LeaveRequest> CreateLeaveRequestAsync(LeaveRequest leaveRequest)
        {
            leaveRequest.DaysCount = (int)(leaveRequest.ToDate.Date - leaveRequest.FromDate.Date).TotalDays + 1;
            _context.LeaveRequests.Add(leaveRequest);
            await _context.SaveChangesAsync();
            // Notify the teacher about the leave request
            //var student = await _context.Students
            //    .Where(s => s.StudentId == leaveRequest.StudentId)
            //    .Select(s => s.FirstName + " " + s.LastName)
            //    .FirstOrDefaultAsync();
            // Get student and school info
            var studentInfo = await _context.Students
     .Where(s => s.StudentId == leaveRequest.StudentId)
     .Select(s => new
     {
         FullName = (s.FirstName ?? "") +
                    (string.IsNullOrEmpty(s.MiddelName) ? " " : " " + s.MiddelName + " ") +
                    (s.LastName ?? ""),
         s.SchoolId
     })
     .FirstOrDefaultAsync();


            // Check notification control for "Student Leave Request"
            string notificationName = "Student Leave Request";
            string normalizedName = notificationName.Trim().ToLower();

            var notifControl = await _context.Notificationcontrols
                .Include(n => n.NotificationChannels)
                .Where(n => n.Enable == true &&
                            n.NotificationName.Trim().ToLower() == normalizedName &&
                            n.SchoolId == studentInfo.SchoolId)
                .FirstOrDefaultAsync();

            if (notifControl != null)
            {
                var tableChannels = notifControl.NotificationChannels
                    .Where(nc => nc.UserType.Equals("Teacher", StringComparison.OrdinalIgnoreCase))
                    .Select(nc => nc.NotificationChannelName.ToLower())
                    .Distinct()
                    .ToList();

                bool sendPush = tableChannels.Contains("pushnotification");
                bool saveToDb = tableChannels.Contains("notification");


                string messageText = $"{studentInfo.FullName} Applied leave from {leaveRequest.FromDate:dd MMM} to {leaveRequest.ToDate:dd MMM}.";

                // Save DB notification
                if (saveToDb)
                {
                    //var notification = new TeacherNotification
                    //{
                    //    Title = "Leave Request Submitted",
                    //    Message = messageText,
                    //    RecipientUserId = leaveRequest.TeacherId,
                    //    CreatedAt = DateTime.UtcNow,
                    //    IsRead = false,
                    //    StudentId = leaveRequest.StudentId
                    //};

                    //await _context.TeacherNotifications.AddAsync(notification);
                    //await _context.SaveChangesAsync();
                    await _notificationService.SaveTeacherNotificationsAsync(
               new List<string> { leaveRequest.TeacherId },  // single teacher
               "Leave Request Submitted",
               messageText,
                studentInfo.FullName,
               leaveRequest.StudentId  // sender = student name
           );
                }



                //  Push notification
                if (sendPush)
                {
                    var teacherUserId = await _context.Users
                        .Where(t => t.Id == leaveRequest.TeacherId)
                        .Select(t => t.Id) // the ApplicationUser.Id
                        .FirstOrDefaultAsync();

                    var playerIds = await _context.UserDevices
                        .Where(d => d.UserId == teacherUserId)
                        .Select(d => d.DeviceId)
                        .ToListAsync();


                    await _pushService.SendPushNotificationTeacherAsync(
                        "Leave Request Submitted",
                        messageText,
                        playerIds
                    );
                }
                
            }
            return leaveRequest;
        }
        public async Task<IEnumerable<LeaveRequest>> GetAllLeaveRequestsAsync()
        {
            return await _context.LeaveRequests.Include(lr => lr.Student) // Include Student details
                     .ThenInclude(s => s.Class) // Include Class details
                     .Include(lr => lr.Student.Division) // Include Division details
                     .ToListAsync();
        }
        public async Task<LeaveRequest> GetLeaveRequestByIdAsync(int id)
        {
            return await _context.LeaveRequests.FindAsync(id);
        }
        public async Task<IEnumerable<LeaveRequest>> GetLeaveRequestsBySchoolIdAsync(int schoolId)
        {
            return await _context.LeaveRequests
                                 .Where(lr => lr.SchoolId == schoolId)
                                 .ToListAsync();
        }
        public async Task<IEnumerable<LeaveRequest>> GetLeaveRequestsByParentIdAsync(string parentId, int studentId, int academicyearId)
        {
            Console.WriteLine($"➡️ Checking leave requests for ParentId={parentId}, StudentId={studentId}, AcademicYearId={academicyearId}");

            var leaveRequests = await _context.LeaveRequests
                .Where(lr => lr.ParentId == parentId && lr.StudentId == studentId && lr.AcademicyearId == academicyearId)
                .ToListAsync();

            Console.WriteLine($" Retrieved {leaveRequests.Count} leave request(s) from database.");

            // Optional: Log details for debugging
            foreach (var lr in leaveRequests)
            {
                Console.WriteLine($"Found: Id={lr.Id}, ParentId={lr.ParentId}, StudentId={lr.StudentId}, AcademicyearId={lr.AcademicyearId}, Status={lr.Status}");
            }

            return leaveRequests;
        }

        public async Task<IEnumerable<LeaveRequest>> GetLeaveRequestsByTeacherIdAsync(string teacherId, int academicyearId)
        {
            return await _context.LeaveRequests
                     .Include(lr => lr.Student) // Include Student details
                     .ThenInclude(s => s.Class) // Include Class details
                      .Include(lr => lr.Student)
        .ThenInclude(s => s.Division) // Include Division details
                     .Where(lr => lr.TeacherId == teacherId && lr.AcademicyearId == academicyearId)
                     .ToListAsync();
        }
        public async Task<IEnumerable<LeaveRequest>> GetFilteredLeaveRequestsAsync(string parentId, int studentId, DateTime? fromDate, DateTime? toDate, LeaveRequestStatus? status)
        {

            // Optional: check if the student actually belongs to this parent
            var student = await _context.ParentStudents
                .FirstOrDefaultAsync(s => s.StudentId == studentId && s.ParentId == parentId);
            if (student == null)
                throw new KeyNotFoundException("This student doesnot belong to this parent");
            var query = _context.LeaveRequests.Where(lr => lr.ParentId == parentId && lr.StudentId == studentId);

            if (fromDate.HasValue)
                query = query.Where(lr => lr.FromDate >= fromDate.Value);

            if (toDate.HasValue)
                query = query.Where(lr => lr.ToDate <= toDate.Value);

            if (status.HasValue)
                query = query.Where(lr => lr.Status == status.Value);

            return await query.ToListAsync();
        }
        public async Task<bool> DeleteLeaveRequestAsync(int id)
        {
            var leaveRequest = await _context.LeaveRequests.FindAsync(id);
            if (leaveRequest == null)
                return false;

            _context.LeaveRequests.Remove(leaveRequest);
            await _context.SaveChangesAsync();
            return true;
        }
        public async Task<bool> UpdateLeaveRequestStatusAsync(int id, LeaveRequestStatus status)
        {
            var leaveRequest = await _context.LeaveRequests.FindAsync(id);
            if (leaveRequest == null)
                return false;

            leaveRequest.Status = status;
            _context.LeaveRequests.Update(leaveRequest);

            // Create a notification if the status is accepted or rejected
            if (status == LeaveRequestStatus.Approved || status == LeaveRequestStatus.Rejected)
            {
                // 🔹 Fetch the student's full name
                string studentName = "your child";
                int? schoolId = null;

                if (leaveRequest.StudentId != null)
                {
                    var student = await _context.Students
                        .Where(s => s.StudentId == leaveRequest.StudentId)
                        .Select(s => new
                        {
                            s.FirstName,
                            s.MiddelName,
                            s.LastName,
                            s.SchoolId
                        })
                        .FirstOrDefaultAsync();

                    if (student != null)
                    {
                        studentName = $"{student.FirstName} {student.MiddelName} {student.LastName}".Replace("  ", " ").Trim();
                        schoolId = student.SchoolId;
                    }
                }
                //  Include student name in the message
                //string message = $"Your leave request for {studentName} from {leaveRequest.FromDate:dd MMM yyyy} to {leaveRequest.ToDate:dd MMM yyyy} has been {status.ToString().ToLower()}.";

                // 🔹 Check Notification Control for "Leave Approval/Rejection"
                string notificationName = "Leave Approval/Rejection";
                string normalizedName = notificationName.Trim().ToLower();

                var notifControl = await _context.Notificationcontrols
                    .Include(n => n.NotificationChannels)
                    .Where(n => n.Enable == true &&
                                n.NotificationName.Trim().ToLower() == normalizedName &&
                                n.SchoolId == schoolId)
                    .FirstOrDefaultAsync();

                if (notifControl != null)
                {
                    var tableChannels = notifControl.NotificationChannels
                        .Where(nc => nc.UserType.Equals("Parent", StringComparison.OrdinalIgnoreCase))
                        .Select(nc => nc.NotificationChannelName.ToLower())
                        .Distinct()
                        .ToList();

                    bool sendPush = tableChannels.Contains("pushnotification");
                    bool saveToDb = tableChannels.Contains("notification");

                    string message = $"Your leave request for {studentName} from {leaveRequest.FromDate:dd MMM yyyy} to {leaveRequest.ToDate:dd MMM yyyy} has been {status.ToString().ToLower()}.";

                    // Save DB notification
                    if (saveToDb)
                    {
                        var notification = new Notification
                        {
                            Title = "Leave Request Status Update",
                            Message = message,
                            Sender = leaveRequest.TeacherId ?? "System",
                            ParentId = leaveRequest.ParentId
                        };

                        await _context.Notifications.AddAsync(notification);
                        await _context.SaveChangesAsync();
                    }

                    // Push Notification
                    if (sendPush)
                    {
                        var deviceIds = await _context.UserDevices
                            .Where(d => d.UserId == leaveRequest.ParentId)
                            .Select(d => d.DeviceId)
                            .Distinct()
                            .ToListAsync();

                        await _pushService.SendPushNotificationAsync("Leave Request Status Update", message, deviceIds);
                    }
                }
            }
            await _context.SaveChangesAsync();
            return true;

            }

        public async Task<List<StudentLeaveParentDTO>> GetStudentsWithLeaveFlagAsync(int classId, int divisionId, int academicyearId)
        {
            var today = DateTime.Today;

            var result = await _context.Students
                .Where(s => s.ClassId == classId
                         && s.DivisionId == divisionId
                         && s.AcademicYearId == academicyearId
                         && s.IsDeleted == false)
                .Select(s => new StudentLeaveParentDTO
                {
                    StudentId = s.StudentId,
                    StudentImage = s.ProfileImageName,
                    Gender=s.Gender,
                    RollNo = s.RollNo,
                    Name = s.FirstName + " " + (s.MiddelName ?? "") + " " + s.LastName,
                    classId = s.Class.ClassId,
                    ClassName = s.Class.Name,
                    divisionId = s.Division.DivisionId,
                    divisionName = s.Division.Name,

                    LeaveStatus = _context.LeaveRequests
                        .Any(lr => lr.StudentId == s.StudentId
                                && today >= lr.FromDate
                                && today <= lr.ToDate
                                && lr.Status == LeaveRequestStatus.Applied)
                        ? "On Leave"
                        : null,

                    LeaveCount = _context.LeaveRequests
                        .Count(lr => lr.StudentId == s.StudentId
                                  && lr.Status == LeaveRequestStatus.Applied),

                    //  Get the correct parent from ParentStudents table (the actual linked parent)
                    ParentId = _context.ParentStudents
                        .Where(ps => ps.StudentId == s.StudentId && ps.Parent.isParentLoginRequired == true)
                        .Select(ps => ps.ParentId)
                        .FirstOrDefault(),

                    ParentName = _context.ParentStudents
                        .Where(ps => ps.StudentId == s.StudentId && ps.Parent.isParentLoginRequired == true)
                        .Select(ps => ps.Parent.FirstName + " " + ps.Parent.LastName)
                        .FirstOrDefault()
                })
                .ToListAsync();

            //  Second step: ensure ParentId matches the same one used in the LeaveRequest (if available)
            foreach (var student in result)
            {
                var leaveParentId = await _context.LeaveRequests
                    .Where(lr => lr.StudentId == student.StudentId)
                    .OrderByDescending(lr => lr.CreatedDate)
                    .Select(lr => lr.ParentId)
                    .FirstOrDefaultAsync();

                if (leaveParentId != null)
                    student.ParentId = leaveParentId;
            }

            return result;
        }


        public async Task<List<LeaveRequest>> GetLeavesByTeacherAndOptionalFiltersAsync(string teacherId, DateOnly date, int? classId = null, int? divisionId = null)
        {
            var query = _context.LeaveRequests
                .Include(l => l.Student)
                    .ThenInclude(s => s.Class)
                .Include(l => l.Student)
                    .ThenInclude(s => s.Division)
                .Where(l =>
                    l.TeacherId == teacherId &&
                    l.CreatedDate.HasValue &&
                    DateOnly.FromDateTime(l.CreatedDate.Value) == date
                );

            if (classId.HasValue)
                query = query.Where(l => l.Student.ClassId == classId.Value);

            if (divisionId.HasValue)
                query = query.Where(l => l.Student.DivisionId == divisionId.Value);

            return await query.ToListAsync();
        }


    }
}
