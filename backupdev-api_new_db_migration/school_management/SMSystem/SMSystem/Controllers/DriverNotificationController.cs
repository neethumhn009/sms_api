using Microsoft.AspNetCore.Mvc;
using SMSystem.Entity.ModelDTO.NotificationDTO;
using SMSystem.Entity.Models;
using SMSystem.Services.Interfaces;

namespace SMSystem.Controllers
{
    [Route("api/driverNotification")]
    [ApiController]
    public class DriverNotificationController : ControllerBase
    {
        private readonly IDriverNotificationRepository _driverNotificationRepository;

        public DriverNotificationController(IDriverNotificationRepository driverNotificationRepository)
        {
            _driverNotificationRepository = driverNotificationRepository;
        }

        [HttpPost("sent")]
        public async Task<IActionResult> CreateDriverNotification([FromBody] PostDriverNotificationRequestDto driverNotificationDto)
        {
            if (driverNotificationDto == null)
            {
                return BadRequest("Invalid data.");
            }

            var notification = new DriverNotification
            {
                Title = driverNotificationDto.Title,
                Message = driverNotificationDto.Message,
                Sender = driverNotificationDto.Sender,
                CreatedAt = DateTime.UtcNow,
                IsRead = false,
                DriverId = driverNotificationDto.DriverId
            };

            try
            {
                await _driverNotificationRepository.AddDriverNotificationAsync(notification);

                var response = new
                {
                    notification.Id,
                    notification.Title,
                    notification.Message,
                    notification.Sender,
                    notification.CreatedAt,
                    notification.IsRead,
                    notification.DriverId
                };

                return Created(string.Empty, response);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { message = ex.Message });
            }
        }

        [HttpGet("driver/{driverId}")]
        public async Task<ActionResult<IEnumerable<DriverNotificationDTO>>> GetNotificationsByDriverId(string driverId)
        {
            var notifications = await _driverNotificationRepository.GetAllByDriverIdAsync(driverId);
            var notificationDtos = notifications.Select(n => new DriverNotificationDTO
            {
                Id = n.Id,
                Title = n.Title,
                Message = n.Message,
                Sender = n.Sender,
                DriverId = n.DriverId
            });

            return Ok(notificationDtos);
        }

        [HttpPut("mark-as-read/{id:int}")]
        public async Task<IActionResult> MarkAsRead(int id)
        {
            var result = await _driverNotificationRepository.MarkAsReadAsync(id);
            if (!result)
            {
                return NotFound($"Notification with ID {id} not found.");
            }

            return Ok("Notification marked as read.");
        }

        [HttpGet("unread-count/{driverId}")]
        public async Task<ActionResult<int>> GetUnreadNotificationsCount(string driverId)
        {
            int count = await _driverNotificationRepository.GetUnreadCountAsync(driverId);
            return Ok(count);
        }

        [HttpDelete("{id}/driver/{driverId}")]
        public async Task<IActionResult> DeleteNotification(int id, string driverId)
        {
            if (await _driverNotificationRepository.DeleteAsync(id, driverId))
            {
                return Ok(new { message = $"Notification with ID {id} deleted successfully." });
            }
            return NotFound("Notification not found or not authorized to delete.");
        }

        [HttpDelete("driver/{driverId}")]
        public async Task<IActionResult> DeleteAllNotifications(string driverId)
        {
            bool isDeleted = await _driverNotificationRepository.DeleteAllByParentIdAsync(driverId);
            if (isDeleted)
            {
                return Ok(new { message = $"All notifications for Driver ID {driverId} deleted successfully." });
            }
            return NotFound("No notifications found for the given Driver ID.");
        }
    }
}
