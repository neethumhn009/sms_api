using Microsoft.AspNetCore.Mvc;
using SMSystem.Entity.DatabaseContext;
//using SMSystem.Entity.Migrations;
using SMSystem.Entity.ModelDTO.NotificationDTO;
using SMSystem.Entity.Models;
using SMSystem.Services.Interfaces;
using SMSystem.Services.Repository;
using System.Net.Http.Headers;
using System.Text;
using Microsoft.EntityFrameworkCore;
using SMSystem.Entity.ModelDTO.Homwork;
using SMSystem.Entity.ModelDTO.UserDTO;
using SMSystem.Services.Common.Types;



namespace SMSystem.Controllers
{
    [ApiController]
    [Route("api/notifications")]
    public class NotificationController : ControllerBase
    {
        private readonly INotificationRepository _repository;
        private readonly ApplicationDbContext _context;

        public NotificationController(INotificationRepository repository,ApplicationDbContext context)
        {
            _repository = repository;
            _context = context;
        }

        [HttpPost]
        public async Task<IActionResult> CreateNotification([FromBody] NotificationDTO notificationDto)
        {
            if (notificationDto == null)
            {
                return BadRequest("Invalid data.");
            }

            var notification = new Notification
            {
                Title = notificationDto.Title,
                Message = notificationDto.Message,
                Sender = notificationDto.Sender,
                CreatedAt = DateTime.UtcNow,
                IsRead = false,
                ParentId = notificationDto.ParentId
            };

            try
            {
                await _repository.AddAsync(notification);
                return CreatedAtAction(nameof(GetNotificationsByParentId), new { parentId = notification.ParentId }, notification);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("parent/{parentId}")]
        public async Task<ActionResult<IEnumerable<NotificationDTO>>> GetNotificationsByParentId(string parentId)
        {    
            var notifications = await _repository.GetAllByParentIdAsync(parentId);
            var notificationDtos = notifications.Select(n => new NotificationDTO
            {
                Id = n.Id,
                Title = n.Title,
                Message = n.Message,
                Sender = n.Sender,
                TimeAgo = GetTimeAgo(n.CreatedAt),
                ParentId = n.ParentId,
                IsRead = n.IsRead
            });

            return Ok(notificationDtos);
        }

        [HttpPut("mark-as-read/{id:int}")]
        public async Task<IActionResult> MarkAsRead(int id)
        {
            var result = await _repository.MarkAsReadAsync(id);
            if (!result)
            {
                return NotFound($"Notification with ID {id} not found.");
            }

            return Ok("Notification marked as read.");
        }
        [HttpPut("Admin-notification-mark-as-read/{id:int}")]
        public async Task<IActionResult> MarkAsReadAdmin(int id)
        {
            var result = await _repository.MarkAsReadAdminAsync(id);
            if (!result)
            {
                return NotFound($"Notification with ID {id} not found.");
            }

            return Ok("Notification marked as read.");
        }

        [HttpPut("SuperAdmin-notification-mark-as-read/{id:int}")]
        public async Task<IActionResult> MarkAsReadSuperAdmin(int id)
        {
            var result = await _repository.MarkAsReadSuperadminAsync(id);
            if (!result)
            {
                return NotFound($"Notification with ID {id} not found.");
            }

            return Ok("Notification marked as read.");
        }



        [HttpGet("unread-count/{parentId}")]
        public async Task<ActionResult<int>> GetUnreadNotificationsCount(string parentId)
        {
            int count = await _repository.GetUnreadCountAsync(parentId);
            return Ok(count);
        }

        [HttpGet("unread-count-admin/{adminId}")]
        public async Task<ActionResult<int>> GetUnreadNotificationsAdminCount(string adminId)
        {
            int count = await _repository.GetUnreadCountAdminAsync(adminId);
            return Ok(count);
        }
        [HttpGet("unread-count-superadmin/{superadminId}")]
        public async Task<ActionResult<int>> GetUnreadNotificationssuperadminCount(string superadminId)
        {
            int count = await _repository.GetUnreadCountSuperadminAsync(superadminId);
            return Ok(count);
        }
        [HttpDelete("{id}/parent/{parentId}")]
        public async Task<IActionResult> DeleteNotification(int id, string parentId)
        {
            if (await _repository.DeleteAsync(id, parentId))
            {
                return Ok(new { message = $"Notification with ID {id} deleted successfully." });
            }
            return NotFound("Notification not found or not authorized to delete.");
        }
        [HttpDelete("parent/{parentId}")]
        public async Task<IActionResult> DeleteAllNotifications(string parentId)
        {
            bool isDeleted = await _repository.DeleteAllByParentIdAsync(parentId);
            if (isDeleted)
            {
                return Ok(new { message = $"All notifications for Parent ID {parentId} deleted successfully." });
            }
            return NotFound("No notifications found for the given Parent ID.");
        }


        private string GetTimeAgo(DateTime dateTime)
        {
            var now = DateTime.UtcNow;
            var timeSpan = now - dateTime;

            if (timeSpan.TotalMinutes < 1)
                return "Just now";

            if (timeSpan.TotalHours < 1)
                return $"{(int)timeSpan.TotalMinutes}m ago";

            if (now.Date == dateTime.Date)
                return $"{(int)timeSpan.TotalHours}h ago";

            if (now.Date.AddDays(-1) == dateTime.Date)
                return "Yesterday";

            return dateTime.ToString("MMM dd, yyyy");
        }
        [HttpGet("get-admin-notifications")]
        public async Task<ActionResult<IEnumerable<AdminNotificationDTO>>> GetNotificationsByAdminId(string adminId)
        {
            var notifications = await _repository.GetAllByAdminIdAsync(adminId);

            if (!notifications.Any())
                return NotFound("No notifications found for this admin.");

            var notificationDtos = notifications.Select(n => new AdminNotificationDTO
            {
                Id = n.Id,
                Title = n.Title,
                Message = n.Message,
                adminName = n.Applicationuser?.FirstName,
                adminId = n.ReceiverId,
                TimeAgo = GetTimeAgo(n.CreatedAt),
                IsRead = n.IsRead
            });

            return Ok(notificationDtos);
        }
        [HttpGet("get-superadmin-notifications")]
        public async Task<ActionResult<IEnumerable<AdminNotificationDTO>>> GetNotificationsBysuperAdminId(string adminId)
        {
            var notifications = await _repository.GetAllBysuperAdminIdAsync(adminId);

            if (!notifications.Any())
                return NotFound("No notifications found for this admin.");

            var notificationDtos = notifications.Select(n => new AdminNotificationDTO
            {
                Id = n.Id,
                Title = n.Title,
                Message = n.Message,
                adminName = n.Applicationuser?.FirstName,
                adminId = n.ReceiverId,
                TimeAgo = GetTimeAgo(n.CreatedAt),
                IsRead = n.IsRead
            });

            return Ok(notificationDtos);
        }
        [HttpGet("get-users-by-role/{roleName}")]
        public async Task<ActionResult<Result<IEnumerable<UserResponse>>>> GetUsersByRole(string roleName)
        {
            var users = await (from user in _context.Users
                               join userRole in _context.UserRoles on user.Id equals userRole.UserId
                               join role in _context.Roles on userRole.RoleId equals role.Id
                               where role.Name == roleName
                               select new UserResponse
                               {
                                   Id = Guid.Parse(user.Id),          //  Use 'user.Id' not 'User.Id'
                                   Email = user.Email,
                                   FirstName = user.FirstName
                               }).ToListAsync();

            return Ok(new Result<IEnumerable<UserResponse>>
            {
                Success = true,
                Data = users,
                Message = $"Users with role {roleName} retrieved successfully"
            });
        }
        [HttpPost("create-notification")]
        public async Task<ActionResult<Result<string>>> CreateNotification([FromBody] Hrmsadminnotification notification)
        {
            if (notification == null || string.IsNullOrEmpty(notification.ReceiverId))
                return BadRequest(new { Message = "Invalid notification data" });

            _context.Hrmsadminnotification.Add(notification);
            await _context.SaveChangesAsync();

            return Ok(new Result<string>
            {
                Success = true,
                Data = "Notification saved successfully",
                Message = "Notification created"
            });
        }



        //[HttpPost("driver-notification")]
        //public async Task<IActionResult> CreateDriverNotification([FromBody] DriverNotificationDTO driverNotificationDto)
        //{
        //    if (driverNotificationDto == null)
        //    {
        //        return BadRequest("Invalid data.");
        //    }

        //    var notification = new DriverNotification
        //    {
        //        Title = driverNotificationDto.Title,
        //        Message = driverNotificationDto.Message,
        //        Sender = driverNotificationDto.Sender,
        //        CreatedAt = DateTime.UtcNow,
        //        IsRead = false,
        //        DriverId = driverNotificationDto.DriverId
        //    };

        //    try
        //    {
        //        await _repository.AddDriverNotificationAsync(notification);

        //        var response = new
        //        {
        //            notification.Id,
        //            notification.Title,
        //            notification.Message,
        //            notification.Sender,
        //            notification.CreatedAt,
        //            notification.IsRead,
        //            notification.DriverId
        //        };

        //        return Created(string.Empty, response);
        //    }
        //    catch (Exception ex)
        //    {
        //        return BadRequest(new { message = ex.Message });
        //    }
        //}
        [HttpPost("test-student-birthday")]
        public async Task<IActionResult> SendStudentBirthdayNotification()
        {
            await _repository.SendStudentBirthdayNotificationsAsync();
            return Ok("Student birthday notifications sent.");
        }
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ParentDevice>>> GetParentDevices()
        {
            var devices = await _context.ParentDevices
                .Include(p => p.Parent) // Optional: include related Parent
                .ToListAsync();

            return Ok(devices);
        }

        [HttpPost("test-student-homework")]
        public async Task<IActionResult> homeworkalert()
        {
            await _repository.SendHomeworkReminderNotificationsAsync();
            return Ok("Student homework Alert notifications sent.");
        }
        [HttpPost("test-student-meeting")]
        public async Task<IActionResult> alert()
        {
            await _repository.SendMeetingReminderNotificationsAsync();
            return Ok("meeting Alert notifications sent.");
        }



        [HttpPost("send-test-notification")]
        public async Task<IActionResult> SendTestNotification()
        {
            await _repository.SendTestNotification(); // or create an instance directly
            return Ok("Notification Sent");
        }
    }
}



