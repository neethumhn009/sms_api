using Humanizer;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using NuGet.DependencyResolver;
using NuGet.Packaging;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.ModelDTO.Homwork;
using SMSystem.Entity.ModelDTO.LiveMeetingDTO;
using SMSystem.Entity.Models;
using SMSystem.Entity.Security;
using SMSystem.Services.Interfaces;
using SMSystem.Services.Mappers;
using SMSystem.Services.Service.pushnotificationservices;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using static SMSystem.Entity.ModelDTO.LiveMeetingDTO.CreateByClassLiveMeetingDTO;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace SMSystem.Services.Repository
{
    public class LiveMeetingRepository : ILiveMeetingInterface
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<Applicationuser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly StaffInterface _staffInterface;
        private readonly IParentStudent _parentStudent;
        private readonly ClassInterface _cls;
        private readonly DivisionInterface _division;
        private readonly PushNotificationService _pushservice;
        private readonly NotificationService _service;

        public LiveMeetingRepository(ApplicationDbContext context,
            UserManager<Applicationuser> userManager,
            StaffInterface staffInterface,
            IParentStudent parentStudent,
            ClassInterface cls,
            DivisionInterface division,
            RoleManager<IdentityRole> roleManager, PushNotificationService pushservice, NotificationService service)
        {
            _context = context;
            _userManager = userManager;
            _staffInterface = staffInterface;
            _parentStudent = parentStudent;
            _cls = cls;
            _division = division;
            _roleManager = roleManager;
            _pushservice = pushservice;
            _service = service;
        }

        public async Task<GetLiveMeetingDTO> CreateLiveMeetingAsync(CreateLiveMeetingDTO meetingDTO)
        {
            if (meetingDTO == null)
            {
                throw new ArgumentNullException(nameof(meetingDTO));
            }
            var academicYear = await _context.AcademicYear.FindAsync(meetingDTO.AcademicYearId);
            if (academicYear == null)
                throw new KeyNotFoundException("Invalid Academic Year");

            var newMeeting = meetingDTO.ToCreateLiveMeeting();
            SetClassAndDivision(newMeeting, meetingDTO.ClassId, meetingDTO.DivisionId);
            DateTime referenceDate = new DateTime(2000, 1, 1);
            DateTime startDateTime = referenceDate.Add(newMeeting.StartTime.ToTimeSpan());
            DateTime endDateTime = referenceDate.Add(newMeeting.EndTime.ToTimeSpan());

            ValidateMeetingTime(startDateTime, endDateTime);

            if (meetingDTO.IncludeTeachers || meetingDTO.IncludeParents)
            {
                newMeeting.MeetingLink = GenerateMeetingLink(newMeeting);
            }

            var teacherIds = meetingDTO.IncludeTeachers ? await GetRoleUsersAsync("teacher_academic_admin") : new List<string>();
            var parentIds = (meetingDTO.ClassId == 0 && meetingDTO.DivisionId == 0)
                ? await GetAllParentIdsAsync()
                : await GetFilteredParentIdsAsync(meetingDTO.ClassId, meetingDTO.DivisionId);
            if (meetingDTO.IncludeParents && parentIds.Count == 0)
            {
                throw new KeyNotFoundException("No parents found for the selected class and division.");
            }

            int participantCount = teacherIds.Count + parentIds.Count;

            if (participantCount == 0)
            {
                throw new KeyNotFoundException("Cannot create a meeting with no participants.");
            }
            if (parentIds.Count == 0 && teacherIds.Count == 0)
            {
                throw new KeyNotFoundException("No parents or teachers found for the selected class and division.");
            }
            if (parentIds.Count == 0 && teacherIds.Count > 0)
            {
                Console.WriteLine("No parent participants found. Teachers have been added to the meeting.");
            }

            await _context.LiveMeetings.AddAsync(newMeeting);
            await _context.SaveChangesAsync();

            var liveMeeting = await _context.LiveMeetings
                .Include(l => l.Class)
                .Include(l => l.Division)
                .FirstOrDefaultAsync(l => l.MeetingId == newMeeting.MeetingId);

            var participant = new MeetingParticipants
            {
                MeetingId = newMeeting.MeetingId,
                UserId = string.IsNullOrWhiteSpace(teacherIds.FirstOrDefault()) ? Guid.NewGuid().ToString() : teacherIds.First(),
                TeacherIds = meetingDTO.IncludeTeachers ? teacherIds : new List<string>(),
                ParentIds = meetingDTO.IncludeParents ? parentIds : new List<string>(),
            };

            await _context.MeetingParticipants.AddAsync(participant);
            await _context.SaveChangesAsync();

            var notificationControl = await _context.Notificationcontrols
                .Include(nc => nc.NotificationChannels)
                .FirstOrDefaultAsync(nc =>
                    nc.NotificationName == "Live Meeting Scheduled" &&
                    nc.SchoolId == newMeeting.SchoolId);

            if (notificationControl != null && notificationControl.Enable == true)
            {
                bool sendToParents = notificationControl.parentnotify == true && meetingDTO.IncludeParents;
                bool sendToTeachers = notificationControl.teachernotify == true && meetingDTO.IncludeTeachers;

                var allowedChannels = notificationControl.NotificationChannels
                    .Select(ch => ch.NotificationChannelName?.Trim().ToLower())
                    .Distinct()
                    .ToList();

                if (sendToParents)
                {
                    foreach (var parentId in parentIds)
                    {
                        var studentNames = await _context.ParentStudents
                            .Include(ps => ps.Student)
                            .Where(ps => ps.ParentId == parentId &&
                                         ps.Parent.isParentLoginRequired == true &&
                                         ps.Student.ClassId == newMeeting.ClassId &&
                                         ps.Student.DivisionId == newMeeting.DivisionId)
                            .Select(ps => ps.Student.FirstName +
                                          (string.IsNullOrWhiteSpace(ps.Student.MiddelName) ? " " : " " + ps.Student.MiddelName + " ") +
                                          ps.Student.LastName)
                            .ToListAsync();

                        var studentNameText = studentNames.Any()
                            ? string.Join(", ", studentNames)
                            : "your child";

                        if (allowedChannels.Contains("notification"))
                        {
                            var notification = new Notification
                            {
                                Title = "New Live Meeting Scheduled",
                                Message = $"A live meeting is scheduled for {studentNameText} on {newMeeting.Date:dd MMM yyyy} " +
                                          $"from {newMeeting.StartTime} to {newMeeting.EndTime}. " +
                                          $"Meeting Link: {newMeeting.MeetingLink}",
                                Sender = newMeeting.CreatedBy,
                                ParentId = parentId,
                                CreatedAt = DateTime.UtcNow
                            };
                            await _context.Notifications.AddAsync(notification);
                        }

                        if (allowedChannels.Contains("pushnotification"))
                        {
                            var deviceIds = await _context.UserDevices
                                .Where(pd => pd.UserId == parentId)
                                .Select(pd => pd.DeviceId)
                                .Distinct()
                                .ToListAsync();

                            if (deviceIds.Any())
                            {
                                await _pushservice.SendPushNotificationAsync(
                                    "New Live Meeting Scheduled",
                                    "A live meeting has been scheduled. Check the app for details.",
                                    deviceIds);
                            }
                        }
                    }

                    await _context.SaveChangesAsync();
                }

                if (sendToTeachers)
                {
                    await _context.Entry(newMeeting).Reference(m => m.Class).LoadAsync();

                    //var teachersIds = await _context.Users
                    //    .Where(t => t.SchoolId == newMeeting.SchoolId)
                    //    .Select(t => t.Id)
                    //    .ToListAsync();
                    // 🔹 Step 1: Get Teacher IDs from TeacherAllocation table
                    var allocatedTeacherIds = await _context.TeacherAllocations
                        .Where(t =>
                            t.ClassId == newMeeting.ClassId &&
                            t.DivisionId == newMeeting.DivisionId &&
                            t.IsActive == true)
                        .Select(t => t.TeacherId)
                        .ToListAsync();

                    // 🔹 Step 2: Get Teacher IDs from AssignTeacher table
                    var assignedTeacherIds = await _context.Assignteachers
                        .Where(a =>
                            a.class_id == newMeeting.ClassId &&
                            a.div_id == newMeeting.DivisionId)
                        .Select(a => a.teacher_id)
                        .ToListAsync();

                    // 🔹 Step 3: Combine & remove duplicates
                    var uniqueTeacherIds = allocatedTeacherIds
                        .Union(assignedTeacherIds)
                        .Distinct()
                        .ToList();

                    // 🔹 Step 4: Handle case where no teachers are found
                    if (!uniqueTeacherIds.Any())
                    {
                        throw new KeyNotFoundException("No teachers assigned to this class and division.");
                    }

                    string teacherMessage =
                        $"A live meeting for class {newMeeting.Class?.Name ?? "N/A"} " +
                        $"is scheduled on {newMeeting.Date:dd MMM yyyy} " +
                        $"from {newMeeting.StartTime} to {newMeeting.EndTime}. " +
                        $"Meeting Link: {newMeeting.MeetingLink ?? "Not Available"}";

                    if (allowedChannels.Contains("notification"))
                    {
                        await _service.SaveTeacherNotificationsAsync(
                             uniqueTeacherIds,
                            "New Live Meeting Scheduled",
                            teacherMessage,
                            newMeeting.CreatedBy
                        );
                    }

                    if (allowedChannels.Contains("pushnotification"))
                    {
                        var teacherPlayerIds = await _context.UserDevices
                            .Where(d => uniqueTeacherIds.Contains(d.UserId))
                            .Select(d => d.DeviceId)
                            .ToListAsync();

                        if (teacherPlayerIds.Any())
                        {
                            await _pushservice.SendPushNotificationTeacherAsync(
                                "New Live Meeting Scheduled",
                                teacherMessage,
                                teacherPlayerIds
                            );
                        }
                    }
                }
                // 🔹 SUPERADMIN NOTIFICATION SECTION
                var superAdminControl = await _context.Notificationcontrols
                    .Include(nc => nc.NotificationChannels)
                    .FirstOrDefaultAsync(nc =>
                        nc.NotificationName.ToLower().Trim() == "live meeting scheduled" &&
                        nc.SchoolId == newMeeting.SchoolId);

                if (superAdminControl != null && superAdminControl.Enable == true)
                {
                    // Fetch all SuperAdmins in system
                    var superAdminIds = await (
                        from user in _context.Users
                        join userRole in _context.UserRoles on user.Id equals userRole.UserId
                        join role in _context.Roles on userRole.RoleId equals role.Id
                        where role.Name.ToLower() == "super_admin"
                        select user.Id
                    ).Distinct().ToListAsync();

                    if (superAdminIds.Any())
                    {
                        // Check channels for superadmin
                        var superAdminChannels = superAdminControl.NotificationChannels
                            .Where(ch => ch.UserType.Equals("SuperAdmin", StringComparison.OrdinalIgnoreCase))
                            .Select(ch => ch.NotificationChannelName?.Trim().ToLower())
                            .Distinct()
                            .ToList();

                        bool saveToDbSuperAdmin = superAdminChannels.Contains("notification");
                        bool sendPushToSuperAdmin = superAdminChannels.Contains("pushnotification");

                        // Build message
                        string superAdminMessage =
                            $"A new live meeting has been scheduled on {newMeeting.Date:dd MMM yyyy} " +
                            $"from {newMeeting.StartTime} to {newMeeting.EndTime}.\n" +
                            $"Class: {newMeeting.Class?.Name ?? "N/A"} | Division: {newMeeting.Division?.Name ?? "N/A"}\n" +
                            $"Meeting Link: {newMeeting.MeetingLink ?? "Not Available"}";

                        // ✅ Save to DB using your existing notification service
                        if (saveToDbSuperAdmin)
                        {
                            await _service.SavesuperadminNotificationsAsync(
                                superAdminIds,
                                "New Live Meeting Scheduled",
                                superAdminMessage,
                                newMeeting.CreatedBy
                            );
                        }

                        //  Send push notifications (if channel allows)
                        //if (sendPushToSuperAdmin)
                        //{
                        //    var superAdminPlayerIds = await _context.UserDevices
                        //        .Where(d => superAdminIds.Contains(d.UserId))
                        //        .Select(d => d.DeviceId)
                        //        .Distinct()
                        //        .ToListAsync();

                        //    if (superAdminPlayerIds.Any())
                        //    {
                        //        await _pushservice.SendPushNotificationSuperAdminAsync(
                        //            "New Live Meeting Scheduled",
                        //            superAdminMessage,
                        //            superAdminPlayerIds
                        //        );
                        //    }
                        }
                    }
                }

            

            return newMeeting.ToGetLiveMeeting();
        }

        private void ValidateMeetingTime(DateTime startTime, DateTime endTime)
        {
            if (startTime >= endTime)
            {
                throw new KeyNotFoundException("Start time must be before end time.");
            }
        }

        private async Task<List<string>> GetAllParentIdsAsync()
        {
            return await _context.ParentStudents.Select(p => p.ParentId).ToListAsync();
        }

        public void SetClassAndDivision(LiveMeeting meeting, int classId, int divisionId)
        {
            if (classId == 0 && divisionId == 0)
            {
                meeting.ClassId = null;
                meeting.DivisionId = null;
            }
            else
            {
                meeting.ClassId = classId;
                meeting.DivisionId = divisionId;
            }
        }

        private async Task<List<string>> GetRoleUsersAsync(string role)
        {
            var usersInRole = await _userManager.GetUsersInRoleAsync(role);
            return usersInRole.Select(u => u.Id).ToList();
        }

        public async Task<GetLiveMeetingDTO> GetLiveMeetingByIdAsync(int meetingId)
        {
            var liveMeeting = await _context.LiveMeetings
                 .Include(lm => lm.Class)
                 .Include(lm => lm.Division)
                 .Include(lm => lm.MeetingParticipants)
                 .FirstOrDefaultAsync(lm => lm.MeetingId == meetingId);

            return liveMeeting.ToGetLiveMeeting();
        }

        public async Task<List<GetLiveMeetingDTO>> GetAllLiveMeetingsAsync(int schoolId, int? academicYearId = null)
        {
            var query = _context.LiveMeetings
                .Where(lm => lm.SchoolId == schoolId);

            if (academicYearId.HasValue)
            {
                query = query.Where(lm => lm.AcademicYearId == academicYearId.Value);
            }

            var liveMeetings = await query
                .Include(lm => lm.Class)
                .Include(lm => lm.Division)
                .ToListAsync();

            return liveMeetings.Select(lm => lm.ToGetLiveMeeting()).ToList();
        }

        public async Task<List<GetLiveMeetingDTO>> GetLiveMeetingsByTeacherIdAsync(string teacherId, int? academicYearId = null)
        {
            var query = _context.LiveMeetings
                .Include(lm => lm.Class)
                .Include(lm => lm.Division)
                .Include(lm => lm.MeetingParticipants)
                .Where(lm => lm.MeetingParticipants.Any(mp =>
                    mp.TeacherIds != null &&
                    mp.TeacherIds.Contains(teacherId)));

            if (academicYearId.HasValue)
            {
                query = query.Where(lm => lm.AcademicYearId == academicYearId.Value);
            }

            var liveMeetings = await query.ToListAsync();

            return liveMeetings.Select(lm => lm.ToGetLiveMeeting()).ToList();
        }

        public async Task<List<GetLiveMeetingDTO>> GetLiveMeetingsByParentIdAsync(string parentId, int? academicYearId = null)
        {
            var query = _context.LiveMeetings
                .Include(lm => lm.Class)
                .Include(lm => lm.Division)
                .Include(lm => lm.MeetingParticipants)
                .Where(lm => lm.MeetingParticipants.Any(mp =>
                    mp.ParentIds != null &&
                    mp.ParentIds.Contains(parentId)));

            if (academicYearId.HasValue)
            {
                query = query.Where(lm => lm.AcademicYearId == academicYearId.Value);
            }

            var liveMeetings = await query.ToListAsync();

            return liveMeetings.Select(lm => lm.ToGetLiveMeeting()).ToList();
        }

        private async Task<List<int>> GetTeacherIdsByClassAndDivisionAsync(int classId, int divisionId)
        {
            List<int> teacherIds = await _context.Assignteachers
                                                  .Where(t => t.class_id == classId && t.div_id == divisionId)
                                                  .Select(t => t.assign_teacherId)
                                                  .ToListAsync();

            return teacherIds;
        }

        private async Task<List<string>> GetFilteredParentIdsAsync(int? classId, int? divisionId)
        {
            var parentIds = await _context.Students
                .Where(s => s.ClassId == classId && s.DivisionId == divisionId)
                .SelectMany(s => s.ParentStudents.Select(ps => ps.ParentId))
                .Distinct()
                .ToListAsync();

            return parentIds;
        }

        public async Task<GetLiveMeetingDTO> UpdateLiveMeetingAsync(UpdateLiveMeetingDTO meetingDTO)
        {
            if (meetingDTO == null)
            {
                throw new ArgumentNullException(nameof(meetingDTO));
            }

            // ✅ FIXED: Validate participants selection early
            if (!meetingDTO.IncludeTeachers && !meetingDTO.IncludeParents)
            {
                throw new InvalidOperationException(
                    "Cannot update meeting: At least one participant type (Teachers or Parents) must be selected.");
            }

            var existingMeeting = await _context.LiveMeetings
                .Include(l => l.Class)
                .Include(l => l.Division)
                .FirstOrDefaultAsync(l => l.MeetingId == meetingDTO.MeetingId);

            if (existingMeeting == null)
            {
                throw new KeyNotFoundException($"Meeting with ID {meetingDTO.MeetingId} not found.");
            }

            var oldStatus = existingMeeting.MeetingStatus;
            // Detect updates BEFORE overwriting values
            bool isUpdated =
                   existingMeeting.Title != meetingDTO.Title ||
                   existingMeeting.MeetingLink != meetingDTO.MeetingLink ||
                   existingMeeting.StartTime != meetingDTO.StartTime ||
                   existingMeeting.EndTime != meetingDTO.EndTime ||
                   existingMeeting.Date != meetingDTO.Date ||
                   existingMeeting.ClassId != meetingDTO.ClassId ||
                   existingMeeting.DivisionId != meetingDTO.DivisionId;


            // Validate parents exist if Include Parents is checked
            var lparentIds = (meetingDTO.ClassId == 0 && meetingDTO.DivisionId == 0)
                ? await GetAllParentIdsAsync()
                : await GetFilteredParentIdsAsync(meetingDTO.ClassId, meetingDTO.DivisionId);
            
            if (meetingDTO.IncludeParents && lparentIds.Count == 0)
            {
                throw new KeyNotFoundException(
                    "No parents found for the selected class and division. " +
                    "Please select a valid class/division or uncheck 'Include Parents'.");
            }

            // Update meeting properties
            existingMeeting.Title = meetingDTO.Title;
            existingMeeting.MeetingLink = meetingDTO.MeetingLink;
            existingMeeting.StartTime = meetingDTO.StartTime;
            existingMeeting.EndTime = meetingDTO.EndTime;
            existingMeeting.CreatedBy = meetingDTO.CreatedBy;
            existingMeeting.IncludeTeachers = meetingDTO.IncludeTeachers;
            existingMeeting.IncludeParents = meetingDTO.IncludeParents;
            existingMeeting.ClassId = meetingDTO.ClassId;
            existingMeeting.DivisionId = meetingDTO.DivisionId;
            existingMeeting.MeetingStatus = meetingDTO.MeetingStatus;
            existingMeeting.AcademicYearId = meetingDTO.AcademicYearId;
            existingMeeting.Date = meetingDTO.Date;

            SetClassAndDivision(existingMeeting, meetingDTO.ClassId, meetingDTO.DivisionId);

            // Generate or clear meeting link
            if (meetingDTO.IncludeTeachers || meetingDTO.IncludeParents)
            {
                existingMeeting.MeetingLink = GenerateMeetingLink(existingMeeting);
            }
            else
            {
                existingMeeting.MeetingLink = null;
            }

            // Get participant IDs
            var teacherIds = new List<string>();
            var parentIds = new List<string>();

            if (meetingDTO.IncludeTeachers)
            {
                teacherIds.AddRange(await GetRoleUsersAsync("teacher_academic_admin"));
            }

            if (meetingDTO.IncludeParents)
            {
                if (meetingDTO.ClassId == 0 && meetingDTO.DivisionId == 0)
                {
                    parentIds.AddRange(await GetAllParentIdsAsync());
                }
                else
                {
                    parentIds.AddRange(await GetFilteredParentIdsAsync(meetingDTO.ClassId, meetingDTO.DivisionId));
                }
            }

            int participantCount = teacherIds.Count + parentIds.Count;

            // ✅ FIXED: Better error message with actionable information
            if (participantCount == 0)
            {
                string errorMsg = "Cannot update meeting: No participants found. ";
                
                if (meetingDTO.IncludeTeachers && teacherIds.Count == 0)
                    errorMsg += "No teachers exist in the system. ";
                
                if (meetingDTO.IncludeParents && parentIds.Count == 0)
                    errorMsg += "No parents enrolled for the selected class/division. ";
                
                errorMsg += "Please ensure participants exist or adjust your selection.";
                
                throw new InvalidOperationException(errorMsg);
            }

            // Update or create MeetingParticipants record
            var participant = await _context.MeetingParticipants
                .FirstOrDefaultAsync(mp => mp.MeetingId == existingMeeting.MeetingId);

            if (participant == null)
            {
                participant = new MeetingParticipants
                {
                    MeetingId = existingMeeting.MeetingId,
                    UserId = !string.IsNullOrEmpty(teacherIds.FirstOrDefault()) 
                        ? teacherIds.First() 
                        : Guid.NewGuid().ToString(),
                    TeacherIds = teacherIds,
                    ParentIds = parentIds,
                };
                await _context.MeetingParticipants.AddAsync(participant);
            }
            else
            {
                participant.TeacherIds = teacherIds;
                participant.ParentIds = parentIds;
            }

            await _context.SaveChangesAsync();

            //  NOTIFICATION SECTION
            // 

            // Common message parts
            // Detect if any details were updated
            

            // Determine status text for notification
            string meetingStatusText;

            if (isUpdated && existingMeeting.MeetingStatus == Status.Scheduled)
            {
                meetingStatusText = "has been updated";
            }
            else
            {
                meetingStatusText = existingMeeting.MeetingStatus switch
                {
                    Status.Scheduled => "has been scheduled",
                    Status.Completed => "has been completed",
                    Status.Canceled => "has been canceled",
                    _ => "has been updated"
                };
            }

            string messageBody =
                $"The live meeting titled '{existingMeeting.Title}' {meetingStatusText}.\n" +
                $" Date: {existingMeeting.Date:dd MMM yyyy}\n" +
                $" Time: {existingMeeting.StartTime} - {existingMeeting.EndTime}\n" +
                $" Class: {existingMeeting.Class?.Name ?? "N/A"} | Division: {existingMeeting.Division?.Name ?? "N/A"}\n" +
                $" Link: {existingMeeting.MeetingLink ?? "Not Available"}";

            // 1️⃣ Notify Teachers
            if (meetingDTO.IncludeTeachers && teacherIds.Any())
            {
                var teacherControl = await _context.Notificationcontrols
                    .Include(n => n.NotificationChannels)
                    .FirstOrDefaultAsync(n =>
                        n.NotificationName.ToLower().Trim() == "live meeting scheduled" &&
                        n.SchoolId == existingMeeting.SchoolId);

                if (teacherControl != null && teacherControl.Enable == true)
                {
                    var teacherChannels = teacherControl.NotificationChannels
                        .Where(ch => ch.UserType.Equals("Teacher", StringComparison.OrdinalIgnoreCase))
                        .Select(ch => ch.NotificationChannelName?.Trim().ToLower())
                        .ToList();

                    if (teacherChannels.Contains("notification"))
                    {
                        await _service.SaveTeacherNotificationsAsync(
                            teacherIds,
                            $"Live Meeting {meetingStatusText}",
                            messageBody,
                            existingMeeting.CreatedBy
                        );
                    }

                    if (teacherChannels.Contains("pushnotification"))
                    {
                        var teacherPlayerIds = await _context.UserDevices
                            .Where(d => teacherIds.Contains(d.UserId))
                            .Select(d => d.DeviceId)
                            .Distinct()
                            .ToListAsync();

                        if (teacherPlayerIds.Any())
                            await _pushservice.SendPushNotificationTeacherAsync(
                                $"Live Meeting {meetingStatusText}",
                                messageBody,
                                teacherPlayerIds
                            );
                    }
                }
            }

            // 2️⃣ Notify Parents
            if (meetingDTO.IncludeParents && parentIds.Any())
            {
                var parentControl = await _context.Notificationcontrols
                    .Include(n => n.NotificationChannels)
                    .FirstOrDefaultAsync(n =>
                        n.NotificationName.ToLower().Trim() == "live meeting scheduled" &&
                        n.SchoolId == existingMeeting.SchoolId);

                if (parentControl != null && parentControl.Enable == true)
                {
                    var parentChannels = parentControl.NotificationChannels
                        .Where(ch => ch.UserType.Equals("Parent", StringComparison.OrdinalIgnoreCase))
                        .Select(ch => ch.NotificationChannelName?.Trim().ToLower())
                        .ToList();

                    if (parentChannels.Contains("notification"))
                    {
                        await _service.SaveParentNotificationsAsync(
                            parentIds,
                            $"Live Meeting {meetingStatusText}",
                            messageBody,
                            existingMeeting.CreatedBy
                        );
                    }

                    if (parentChannels.Contains("pushnotification"))
                    {
                        var parentPlayerIds = await _context.UserDevices
                            .Where(d => parentIds.Contains(d.UserId))
                            .Select(d => d.DeviceId)
                            .Distinct()
                            .ToListAsync();

                        if (parentPlayerIds.Any())
                            await _pushservice.SendPushNotificationAsync(
                                $"Live Meeting {meetingStatusText}",
                                messageBody,
                                parentPlayerIds
                            );
                    }
                }
            }

            // 3️⃣ Notify SuperAdmins
            var superAdminIds = await (
                from user in _context.Users
                join ur in _context.UserRoles on user.Id equals ur.UserId
                join role in _context.Roles on ur.RoleId equals role.Id
                where role.Name.ToLower() == "super_admin"
                select user.Id
            ).Distinct().ToListAsync();

            if (superAdminIds.Any())
            {
                var superAdminControl = await _context.Notificationcontrols
                    .Include(n => n.NotificationChannels)
                    .FirstOrDefaultAsync(n =>
                        n.NotificationName.ToLower().Trim() == "live meeting scheduled" &&
                        n.SchoolId == existingMeeting.SchoolId);

                if (superAdminControl != null && superAdminControl.Enable == true)
                {
                    var superAdminChannels = superAdminControl.NotificationChannels
                        .Where(ch => ch.UserType.Equals("SuperAdmin", StringComparison.OrdinalIgnoreCase))
                        .Select(ch => ch.NotificationChannelName?.Trim().ToLower())
                        .ToList();

                    if (superAdminChannels.Contains("notification"))
                    {
                        await _service.SavesuperadminNotificationsAsync(
                            superAdminIds,
                            $"Live Meeting {meetingStatusText}",
                            messageBody,
                            existingMeeting.CreatedBy
                        );
                    }

                    //if (superAdminChannels.Contains("pushnotification"))
                    //{
                    //    var superAdminPlayerIds = await _context.UserDevices
                    //        .Where(d => superAdminIds.Contains(d.UserId))
                    //        .Select(d => d.DeviceId)
                    //        .Distinct()
                    //        .ToListAsync();

                    //    if (superAdminPlayerIds.Any())
                    //    {
                    //        await _pushservice.SendPushNotificationSuperAdminAsync(
                    //            $"Live Meeting {meetingStatusText}",
                    //            messageBody,
                    //            superAdminPlayerIds
                    //        );
                    //    }
                    //}
                }
            }
            return existingMeeting.ToGetLiveMeeting();
        }

        public async Task<bool> DeleteLiveMeetingAsync(int meetingId)
        {
            try
            {
                var meeting = await _context.LiveMeetings.FindAsync(meetingId);

                if (meeting == null)
                {
                    return false;
                }

                _context.LiveMeetings.Remove(meeting);

                await _context.SaveChangesAsync();

                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        private string GenerateMeetingLink(LiveMeeting meeting)
        {
            return $"{meeting.MeetingLink}";
        }

        public async Task<List<GetLiveMeetingDTO>> SearchLiveMeetingsAsyncByAdmin(
      int schoolId,
       int? academicYearId,
      string title = null,
      TimeOnly? startTime = null,
      TimeOnly? endTime = null,
      int? classId = null,
      DateTime? date = null,
      string status = null,
      string searchTerm = null,
      string orderBy = null,
      bool ascending = true)
        {
            var query = _context.LiveMeetings
                .Include(lm => lm.Class)
                .Include(lm => lm.Division)
                .Include(lm => lm.School)
                .Where(lm => lm.SchoolId == schoolId);

            if (!string.IsNullOrEmpty(title))
            {
                query = query.Where(lm => lm.Title.Contains(title));
            }

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                string searchTermLower = searchTerm.ToLowerInvariant();

                bool isValidMeetingStatus = Enum.TryParse<Status>(searchTermLower, true, out var meetingStatus);

                if (isValidMeetingStatus)
                {
                    query = query.Where(h =>
                        h.Title.Contains(searchTermLower) ||
                        h.StartTime.ToString().Contains(searchTermLower) ||
                        h.EndTime.ToString().Contains(searchTermLower) ||
                        h.Class.Name.Contains(searchTermLower) ||
                        h.MeetingId.ToString().Contains(searchTermLower) ||
                        h.MeetingStatus == meetingStatus);
                }
                else
                {
                    query = query.Where(h =>
                        h.Title.Contains(searchTermLower) ||
                        h.StartTime.ToString().Contains(searchTermLower) ||
                        h.EndTime.ToString().Contains(searchTermLower) ||
                        h.Class.Name.Contains(searchTermLower) ||
                        h.MeetingId.ToString().Contains(searchTermLower));
                }
            }

            if (startTime.HasValue)
            {
                query = query.Where(lm => lm.StartTime == startTime.Value);
            }
            if (academicYearId.HasValue)
                query = query.Where(m => m.AcademicYearId == academicYearId.Value);

            if (endTime.HasValue)
            {
                query = query.Where(lm => lm.EndTime == endTime.Value);
            }

            if (classId.HasValue)
            {
                query = query.Where(lm => lm.ClassId == classId.Value);
            }

            if (date.HasValue)
            {
                var targetDate = date.Value.Date;
                query = query.Where(lm => lm.Date.Date == targetDate);
            }

            if (!string.IsNullOrEmpty(status))
            {
                if (Enum.TryParse<Status>(status, true, out var meetingStatus))
                {
                    query = query.Where(lm => lm.MeetingStatus == meetingStatus);
                }
            }

            if (!string.IsNullOrEmpty(orderBy))
            {
                switch (orderBy.ToLower())
                {
                    case "title":
                        query = ascending ? query.OrderBy(lm => lm.Title) : query.OrderByDescending(lm => lm.Title);
                        break;
                    case "starttime":
                        query = ascending ? query.OrderBy(lm => lm.StartTime) : query.OrderByDescending(lm => lm.StartTime);
                        break;
                    case "endtime":
                        query = ascending ? query.OrderBy(lm => lm.EndTime) : query.OrderByDescending(lm => lm.EndTime);
                        break;
                    case "date":
                        query = ascending ? query.OrderBy(lm => lm.Date) : query.OrderByDescending(lm => lm.Date);
                        break;
                    case "status":
                        query = ascending ? query.OrderBy(lm => lm.MeetingStatus) : query.OrderByDescending(lm => lm.MeetingStatus);
                        break;
                    default:
                        break;
                }
            }

            var liveMeetings = await query
                .Select(h => new GetLiveMeetingDTO
                {
                    MeetingId = h.MeetingId,
                    IncludeParents = h.IncludeParents,
                    IncludeTeachers = h.IncludeTeachers,
                    Title = h.Title,
                    Date = h.Date,
                    StartTime = h.StartTime,
                    EndTime = h.EndTime,
                    CreatedBy = h.CreatedBy,
                    MeetingStatus = h.MeetingStatus,
                    MeetingLink = h.MeetingLink,
                    ClassId = h.ClassId,
                    ClassName = h.Class.Name,
                    DivisionId = h.DivisionId,
                    DivisionName = h.Division.Name,
                    SchoolId = h.SchoolId,
                    AcademicYearId = h.AcademicYearId,

                })
                .ToListAsync();

            return liveMeetings;
        }

        public async Task<List<LiveMeetingDto>> GetLiveMeetingsForTeacherAsync(string teacherId, int academicYearId)
        {
            if (string.IsNullOrWhiteSpace(teacherId) || academicYearId <= 0)
                return new List<LiveMeetingDto>();

            // Get teacher's school to filter meetings
            var teacher = await _context.Users.FirstOrDefaultAsync(t => t.Id == teacherId);
            if (teacher == null)
                return new List<LiveMeetingDto>();

            // Get teacher's assigned classes/divisions
            var teacherAssignments = await _context.TeacherAllocations
                .Where(ta => ta.TeacherId == teacherId && ta.AcademicYearId == academicYearId)
                .Select(ta => new { ta.ClassId, ta.DivisionId })
                .ToListAsync();

            // Also check if teacher is a class teacher
            var classTeacherAssignments = await _context.Assignteachers
                .Where(at => at.teacher_id == teacherId)
                .Select(at => new { ClassId = at.class_id, DivisionId = at.div_id })
                .ToListAsync();

            // Combine both assignment types
            var allAssignments = teacherAssignments
                .Select(ta => new { ta.ClassId, ta.DivisionId })
                .Union(classTeacherAssignments.Select(at => new { at.ClassId, at.DivisionId }))
                .Distinct()
                .ToList();

            var liveMeetingsQuery = _context.LiveMeetings
          .Include(m => m.MeetingParticipants)
          .Include(m => m.Class)
          .Include(m => m.Division)
          .Where(m => m.AcademicYearId == academicYearId &&
                      m.SchoolId == teacher.SchoolId &&
                      m.IncludeTeachers == true);

            var liveMeetings = await liveMeetingsQuery.ToListAsync();

            // Now filter in memory
            liveMeetings = liveMeetings.Where(m =>
                (m.ClassId.HasValue && m.DivisionId.HasValue &&
                 allAssignments.Any(a => a.ClassId == m.ClassId && a.DivisionId == m.DivisionId))
                ||
                (!m.ClassId.HasValue && !m.DivisionId.HasValue)
                ||
                (m.MeetingParticipants.Any(mp =>
                    mp.TeacherIds != null && mp.TeacherIds.Contains(teacherId)))
            ).ToList();

            var meetingDtos = liveMeetings.Select(m =>
            {
                var participant = m.MeetingParticipants.FirstOrDefault();

                var participantsList = new List<string>();
                if (participant?.TeacherIds?.Any() == true)
                    participantsList.Add("Teacher");
                if (participant?.ParentIds?.Any() == true)
                    participantsList.Add("Parent");

                return new LiveMeetingDto
                {
                    MeetingId = m.MeetingId,
                    Title = m.Title,
                    Date = m.Date,
                    StartTime = m.StartTime.ToString("hh:mm tt"),
                    EndTime = m.EndTime.ToString("hh:mm tt"),
                    Participants = string.Join(", ", participantsList),
                    meetinglink = m.MeetingLink,
                    ClassName = m.Class?.Name,
                    DivisionName = m.Division?.Name
                };
            }).ToList();

            return meetingDtos;
        }
    }
}
