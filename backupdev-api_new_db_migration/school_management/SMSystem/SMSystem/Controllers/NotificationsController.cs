using Microsoft.AspNetCore.Mvc;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Services.Interfaces;
using SMSystem.Entity.Models;
using SMSystem.Services.Repository;
using NuGet.Protocol.Core.Types;

namespace SMSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class NotificationsController : ControllerBase
    {
        private readonly NotificationcontrolInterface _Interface;
        private readonly ApplicationDbContext _context;
        public NotificationsController(NotificationcontrolInterface Interface, ApplicationDbContext context)
        {
            _Interface = Interface;
            _context = context;
        }
        [HttpPost("add-notification-category")]
        public async Task<IActionResult> AddNotificationCategory([FromBody] CreateNotificationCategoryDTO dto)
        {
            if (string.IsNullOrWhiteSpace(dto.NotificationName))
                return BadRequest(new { message = "Notification name is required." });

            var result = await _Interface.AddNotificationCategoryAsync(dto);
            if (result == null)
                return Conflict(new { message = "Notification category with the same name already exists." });
            return Ok(new { message = "Notification category added successfully." });
        }
        [HttpPut("update-notification-category")]
        public async Task<IActionResult> UpdateNotificationCategory([FromBody] UpdateNotificationCategoryDTO dto)
        {
            var updated = await _Interface.UpdateNotificationCategoryAsync(dto);
            if (!updated)
                return NotFound(new { message = "No matching notifications found." });

            return Ok(new { message = "Notification categories updated successfully." });
        }


        [HttpPost("create-notification-control")]
        public async Task<IActionResult> UpdateNotificationChannels([FromBody] UpdateNotificationChannelsDTO dto)
        {
            var updatedNotification = await _Interface.UpdateNotificationChannelsAsync(dto);

            if (updatedNotification == null)
                return NotFound("Notification not found.");

            return Ok(updatedNotification);
        }
        [HttpGet("notification-control-by-school/{schoolId}")]
        public async Task<IActionResult> GetNotificationsBySchoolId(int schoolId)
        {
            var result = await _Interface.GetNotificationsBySchoolIdAsync(schoolId);
            if (result == null || !result.Any())
            {
                return NotFound($"No notifications found for SchoolId {schoolId}");
            }
            return Ok(result);
        }
        [HttpDelete("delete-notification/{id}")]
        public async Task<IActionResult> DeleteNotification(int id)
        {
            var result = await _Interface.DeleteNotificationAsync(id);

            if (!result)
                return NotFound(new { message = "Notification not found." });

            return Ok(new { message = "Notification deleted successfully." });
        }

    }
}


      
    


