using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NuGet.Protocol.Core.Types;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.ModelDTO.EventDto;
using SMSystem.Entity.Models;
using SMSystem.Services.Interfaces;
using SMSystem.Services.Mappers;
using SMSystem.Services.Repository;
using SMSystem.Services.Service.pushnotificationservices;

namespace SMSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EventController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly EventInterface _EventInterface;
        private readonly NotificationService _notificationservice;
        private readonly PushNotificationService _push;
        public EventController(ApplicationDbContext context, EventInterface EventInterface, NotificationService notificationservice, PushNotificationService push)
        {
            _context = context;
            _EventInterface = EventInterface;
            _notificationservice = notificationservice;
            _push = push;
        }

        // GET: api/Events
        [HttpGet("get-all-event/{schoolId:int}")]
        public async Task<IActionResult> GetEvents([FromRoute] int schoolId, [FromQuery] DateOnly? startDate = null, [FromQuery] DateOnly? endDate = null)
        {
            var events = await _EventInterface.GetAllAsync(schoolId, startDate, endDate);

            if (events == null || !events.Any())
                return NotFound(new { message = "No events found" });

            var sortedEvents = events.OrderBy(e => e.Date).ToList(); // Sort by Date in ascending order
            var eventDTO = sortedEvents.Select(c => c.ToGetEventDTO());

            return Ok(eventDTO);
        }





        // GET: api/Events/5
        [HttpGet("get-event-by-id/{id:int}")]
        public async Task<IActionResult> GetEvent(int id)
        {
            /*
             * @ symbol before an identifier is used as an "identifier escape" to allow the use of keywords or other reserved identifiers as variable names, method names, etc.
             * This can be particularly useful when interacting with code or data that uses names that are otherwise reserved in C#
             */
            var @Event = await _EventInterface.GetEventByIdAsync(id);
            if (@Event == null)
            {
                return NotFound(new { message = "No data found" });
            }
            var EventDTO = @Event.ToGetEventDTO();

            return Ok(EventDTO);
        }

        // POST: api/Classes
        [HttpPost("create-event")]
        public async Task<IActionResult> CreateEvent([FromBody] CreateEventDTO EventDto)
        {
            // Convering the response data into DTO for overposting or restricting the data for client
            // return tuype of the ToCreateClassesDTO Mapper is Class(Model)
            var EventModel = EventDto.ToCreateEventDTO();

            await _EventInterface.CreateEventAsync(EventModel); // Passing the converted model into ClassRepository
                                                                // 🔹 STEP 1: Check NotificationControl for "School Event Notification"
            var acceptedNames = new[] { "school event notification" };

            var notifControls = await _context.Notificationcontrols
                .Include(n => n.NotificationChannels)
                .Where(n =>
                    n.Enable == true &&
                    acceptedNames.Contains(n.NotificationName.Trim().ToLower()) &&
                    n.SchoolId == EventModel.SchoolId &&
                    n.parentnotify == true
                )
                .ToListAsync();

            var notifControl = notifControls
                .OrderBy(n => Array.IndexOf(acceptedNames, n.NotificationName.Trim().ToLower()))
                .FirstOrDefault();

            if (notifControl != null)
            {
                var tableChannels = notifControl.NotificationChannels
                    .Where(nc => nc.UserType.Equals("Parent", StringComparison.OrdinalIgnoreCase))
                    .Select(nc => nc.NotificationChannelName.ToLower())
                    .Distinct()
                    .ToList();
                var teacherChannels = notifControl.NotificationChannels
           .Where(nc => nc.UserType.Equals("Teacher", StringComparison.OrdinalIgnoreCase))
           .Select(nc => nc.NotificationChannelName.ToLower())
           .Distinct()
           .ToList();

                bool sendPush = tableChannels.Contains("pushnotification");
                bool saveToDb = tableChannels.Contains("notification");

                bool sendPushToTeachers = teacherChannels.Contains("pushnotification");
                bool saveToDbTeachers = teacherChannels.Contains("notification");
                // 🔹 SUPERADMIN CHANNELS
                var superAdminChannels = notifControl.NotificationChannels
                    .Where(nc => nc.UserType.Equals("SuperAdmin", StringComparison.OrdinalIgnoreCase))
                    .Select(nc => nc.NotificationChannelName.ToLower())
                    .Distinct()
                    .ToList();

                bool sendPushToSuperAdmin = superAdminChannels.Contains("pushnotification");
                bool saveToDbSuperAdmin = superAdminChannels.Contains("notification");

                string eventMessage = $"New Event: {EventModel.Title} on {EventModel.Date:dd MMM yyyy} at {EventModel.Time}";


                if (saveToDb)
                {
                    var studentParentIds = await _context.Students
                        .Where(s => s.SchoolId == EventModel.SchoolId)
                        .SelectMany(s => s.ParentStudents
                            .Where(ps => ps.Parent.isParentLoginRequired == true)
                            .Select(ps => ps.Parent.Id))
                        .Distinct()
                        .ToListAsync();

                    await _notificationservice.SaveParentNotificationsAsync(
                        studentParentIds,
                        "School Event Notification",
                        $"New Event: {EventModel.Title} on {EventModel.Date:dd MMM yyyy} at {EventModel.Time}",
                        "Admin"
                    );

                    if (sendPush)
                    {
                        var playerIds = await _context.UserDevices
                            .Where(d => studentParentIds.Contains(d.UserId))
                            .Select(d => d.DeviceId)
                            .ToListAsync();

                        await _push.SendPushNotificationAsync(
                            "School Event Notification",
                            $"New Event: {EventModel.Title} on {EventModel.Date:dd MMM yyyy} at {EventModel.Time}",
                            playerIds
                        );
                    }

                }
                // 🔹 TEACHERS
                if (saveToDbTeachers || sendPushToTeachers)
                {
                    var teacherIds = await _context.Users
                        .Where(t => t.SchoolId == EventModel.SchoolId)
                        .Select(t => t.Id)
                        .Distinct()
                        .ToListAsync();

                    if (saveToDbTeachers)
                    {
                        await _notificationservice.SaveTeacherNotificationsAsync(
                            teacherIds,
                            "School Event Notification",
                            eventMessage,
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
                            "School Event Notification",
                            eventMessage,
                            teacherPlayerIds
                        );
                    }
                }
                // 🔸 SUPERADMINS (Users in “SuperAdmin” Role)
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
                            "School Event Notification",
                            eventMessage,
                            "Admin"
                        );
                    }

                    //if (sendPushToSuperAdmins)
                    //{
                    //    var superAdminPlayerIds = await _context.UserDevices
                    //        .Where(d => superAdminIds.Contains(d.UserId))
                    //        .Select(d => d.DeviceId)
                    //        .ToListAsync();

                    //    await _push.SendPushNotificationSuperAdminAsync(
                    //        "School Event Notification",
                    //        eventMessage,
                    //        superAdminPlayerIds
                    //    );

                    //}

                }
            }





            return Ok(EventModel.ToGetEventDTO()); //return the Created Object
        }

        // PUT: api/Classes/5
        [HttpPut("update-event/{id:int}")]
        public async Task<IActionResult> UpdateEvent(int id, CreateEventDTO @Event)
        {
            // for both update and create Using the same body format 
            var clsModel = @Event.ToCreateEventDTO();
            var clas = await _EventInterface.UpdateEventAsync(id, clsModel);
            if (clas == null) return NotFound(new { message = "No data found" });
            string updateMessage = $"Updated Event: {clas.Title} on {clas.Date:dd MMM yyyy} at {clas.Time}";

            // 🔹 Call the same notification logic as CreateEvent, but with `updateMessage`
            await SendEventNotifications(clas, updateMessage);

            return Ok(clas.ToGetEventDTO());

        }
        // DELETE: api/Classes/5
        [HttpDelete("delete-event/{id:int}")]
        public async Task<IActionResult> DeleteEvent(int id)
        {
            var deletedEvent = await _EventInterface.DeleteEventAsync(id);
            if (deletedEvent is null)
                return NotFound(new { message = "No data found" });
            // 🔹 STEP 1: Check NotificationControl for "School Event Notification"
            var acceptedNames = new[] { "school event notification" };

            var notifControls = await _context.Notificationcontrols
                .Include(n => n.NotificationChannels)
                .Where(n =>
                    n.Enable == true &&
                    acceptedNames.Contains(n.NotificationName.Trim().ToLower()) &&
                    n.SchoolId == deletedEvent.SchoolId &&
                    n.parentnotify == true
                )
                .ToListAsync();

            var notifControl = notifControls
                .OrderBy(n => Array.IndexOf(acceptedNames, n.NotificationName.Trim().ToLower()))
                .FirstOrDefault();

            if (notifControl != null)
            {
                var parentChannels = notifControl.NotificationChannels
                    .Where(nc => nc.UserType.Equals("Parent", StringComparison.OrdinalIgnoreCase))
                    .Select(nc => nc.NotificationChannelName.ToLower())
                    .Distinct()
                    .ToList();

                var teacherChannels = notifControl.NotificationChannels
                    .Where(nc => nc.UserType.Equals("Teacher", StringComparison.OrdinalIgnoreCase))
                    .Select(nc => nc.NotificationChannelName.ToLower())
                    .Distinct()
                    .ToList();

                bool sendPushParents = parentChannels.Contains("pushnotification");
                bool saveToDbParents = parentChannels.Contains("notification");

                bool sendPushTeachers = teacherChannels.Contains("pushnotification");
                bool saveToDbTeachers = teacherChannels.Contains("notification");

                string deleteMessage = $"Event Cancelled: {deletedEvent.Title} originally scheduled on {deletedEvent.Date:dd MMM yyyy} at {deletedEvent.Time}";

                // 🔹 Notify Parents
                if (saveToDbParents || sendPushParents)
                {
                    var parentIds = await _context.Students
                        .Where(s => s.SchoolId == deletedEvent.SchoolId)
                        .SelectMany(s => s.ParentStudents
                            .Where(ps => ps.Parent.isParentLoginRequired == true)
                            .Select(ps => ps.Parent.Id))
                        .Distinct()
                        .ToListAsync();

                    if (saveToDbParents)
                    {
                        await _notificationservice.SaveParentNotificationsAsync(
                            parentIds,
                            "School Event Notification",
                            deleteMessage,
                            "Admin"
                        );
                    }

                    if (sendPushParents)
                    {
                        var playerIds = await _context.UserDevices
                            .Where(d => parentIds.Contains(d.UserId))
                            .Select(d => d.DeviceId)
                            .ToListAsync();

                        await _push.SendPushNotificationAsync(
                            "School Event Notification",
                            deleteMessage,
                            playerIds
                        );
                    }
                }

                // 🔹 Notify Teachers
                if (saveToDbTeachers || sendPushTeachers)
                {
                    var teacherIds = await _context.Teacher
                        .Where(t => t.SchoolId == deletedEvent.SchoolId)
                        .Select(t => t.Id)
                        .Distinct()
                        .ToListAsync();

                    if (saveToDbTeachers)
                    {
                        await _notificationservice.SaveTeacherNotificationsAsync(
                            teacherIds,
                            "School Event Notification",
                            deleteMessage,
                            "Admin"
                        );
                    }

                    if (sendPushTeachers)
                    {
                        var teacherPlayerIds = await _context.UserDevices
                            .Where(d => teacherIds.Contains(d.UserId))
                            .Select(d => d.DeviceId)
                            .ToListAsync();

                        await _push.SendPushNotificationTeacherAsync(
                            "School Event Notification",
                            deleteMessage,
                            teacherPlayerIds
                        );
                    }
                }
            }
            return Ok(new { message = "Data deleted" });
        }
        [HttpGet("get-upcoming-events/{schoolId:int}")]
        public async Task<IActionResult> GetUpcomingEvents([FromRoute] int schoolId)
        {
            DateOnly currentDate = DateOnly.FromDateTime(DateTime.Now);

            var upcomingEvents = await _EventInterface.GetUpcomingEventsAsync(schoolId, currentDate, 10);
            var sortedUpcomingEvents = upcomingEvents.OrderBy(e => e.Date).ToList(); // Sort by Date in ascending order
            var eventDTOs = sortedUpcomingEvents.Select(e => e.ToGetEventDTO());

            return Ok(eventDTOs);
        }
        [HttpGet("active-events")]
        public async Task<IActionResult> GetActiveEventCount(int schoolId)
        {
            var result = await _EventInterface.GetActiveEventCountAsync(schoolId);
            return Ok(result);
        }
        [HttpGet("get-event-with-status-school/{schoolId}")]
        public async Task<IActionResult> GetEventsBySchool(int schoolId)
        {
            var result = await _EventInterface.GetEventsBySchoolIdAsync(schoolId);
            return Ok(result);
        }
        private async Task SendEventNotifications(Event eventModel, string message)
        {
            var acceptedNames = new[] { "school event notification" };

            var notifControls = await _context.Notificationcontrols
                .Include(n => n.NotificationChannels)
                .Where(n =>
                    n.Enable == true &&
                    acceptedNames.Contains(n.NotificationName.Trim().ToLower()) &&
                    n.SchoolId == eventModel.SchoolId &&
                    n.parentnotify == true
                )
                .ToListAsync();

            var notifControl = notifControls.FirstOrDefault();
            if (notifControl == null) return;

            var parentChannels = notifControl.NotificationChannels
                .Where(nc => nc.UserType.Equals("Parent", StringComparison.OrdinalIgnoreCase))
                .Select(nc => nc.NotificationChannelName.ToLower())
                .ToList();

            var teacherChannels = notifControl.NotificationChannels
                .Where(nc => nc.UserType.Equals("Teacher", StringComparison.OrdinalIgnoreCase))
                .Select(nc => nc.NotificationChannelName.ToLower())
                .ToList();

            bool saveToDb = parentChannels.Contains("notification");
            bool sendPush = parentChannels.Contains("pushnotification");
            bool saveToDbTeachers = teacherChannels.Contains("notification");
            bool sendPushToTeachers = teacherChannels.Contains("pushnotification");
            // Super Admin channels
            var superAdminChannels = notifControl.NotificationChannels
                .Where(nc => nc.UserType.Equals("SuperAdmin", StringComparison.OrdinalIgnoreCase))
                .Select(nc => nc.NotificationChannelName.ToLower())
                .Distinct()
                .ToList();

            bool sendPushToSuperAdmin = superAdminChannels.Contains("pushnotification");
            bool saveToDbSuperAdmin = superAdminChannels.Contains("notification");


            // Parents
            if (saveToDb || sendPush)
            {
                var parentIds = await _context.Students
                    .Where(s => s.SchoolId == eventModel.SchoolId)
                    .SelectMany(s => s.ParentStudents
                        .Where(ps => ps.Parent.isParentLoginRequired == true)
                        .Select(ps => ps.Parent.Id))
                    .Distinct()
                    .ToListAsync();

                if (saveToDb)
                {
                    await _notificationservice.SaveParentNotificationsAsync(
                        parentIds,
                        "School Event Notification",
                        message,
                        "Admin"
                    );
                }

                if (sendPush)
                {
                    var playerIds = await _context.UserDevices
                        .Where(d => parentIds.Contains(d.UserId))
                        .Select(d => d.DeviceId)
                        .ToListAsync();

                    await _push.SendPushNotificationAsync("School Event Notification", message, playerIds);
                }
            }

            // Teachers
            if (saveToDbTeachers || sendPushToTeachers)
            {
                var teacherIds = await _context.Users
                    .Where(t => t.SchoolId == eventModel.SchoolId)
                    .Select(t => t.Id)
                    .Distinct()
                    .ToListAsync();

                if (saveToDbTeachers)
                {
                    await _notificationservice.SaveTeacherNotificationsAsync(
                        teacherIds,
                        "School Event Notification",
                        message,
                        "Admin"
                    );
                }

                if (sendPushToTeachers)
                {
                    var teacherPlayerIds = await _context.UserDevices
                        .Where(d => teacherIds.Contains(d.UserId))
                        .Select(d => d.DeviceId)
                        .ToListAsync();

                    await _push.SendPushNotificationTeacherAsync("School Event Notification", message, teacherPlayerIds);
                }
            }
            // 🔸 SUPER ADMINS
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
                        "School Event Notification",
                        message,
                        "Admin"
                    );
                }
            }

        }

    }
}
