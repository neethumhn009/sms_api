using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.Models;
using SMSystem.Entity.Models.TransportationModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Service.pushnotificationservices
{
   public class NotificationService
    {
        private readonly ApplicationDbContext _context;
        public NotificationService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task SaveParentNotificationsAsync(
        List<string> parentIds,
        string title,
        string message,
        string senderId)
        {
            if (parentIds == null || !parentIds.Any()) return;

            var notifications = parentIds.Select(parentId => new Notification
            {
                Title = title,
                Message = message,
                CreatedAt = DateTime.UtcNow,
                IsRead = false,
                ParentId = parentId,
                Sender = senderId
            });

            await _context.Notifications.AddRangeAsync(notifications);
            await _context.SaveChangesAsync();
        }

        public async Task SaveTeacherNotificationsAsync(
    List<string> teacherIds,
    string title,
    string message,
    string senderId, int? studentId = null
    )
        {
            if (teacherIds == null || !teacherIds.Any()) return;

            var notifications = teacherIds.Select(teacherId => new TeacherNotification
            {
                Title = title,
                Message = message,
                CreatedAt = DateTime.UtcNow,
                IsRead = false,
                RecipientUserId = teacherId,
                 SenderUserId = senderId,
                StudentId = studentId,// optional if you want to track who sent
            }).ToList();

            await _context.TeacherNotifications.AddRangeAsync(notifications);
            await _context.SaveChangesAsync();
        }
        public async Task SaveadminNotificationsAsync(
     List<string> adminIds,
     string title,
     string message,
     string senderId)
        {
            if (adminIds == null || !adminIds.Any()) return;

            var notifications = adminIds.Select(adminId => new Adminnotification
            {
                Title = title,
                Message = message,
                CreatedAt = DateTime.UtcNow,
                IsRead = false,
                ReceiverId =adminId
                
              
            });

            await _context.Adminnotifications.AddRangeAsync(notifications);
            await _context.SaveChangesAsync();
        }
        public async Task SavesuperadminNotificationsAsync(
     List<string> adminIds,
     string title,
     string message,
     string senderId)
        {
            if (adminIds == null || !adminIds.Any()) return;

            var notifications = adminIds.Select(adminId => new Superadminnotification
            {
                Title = title,
                Message = message,
                CreatedAt = DateTime.UtcNow,
                IsRead = false,
                ReceiverId = adminId


            });

            await _context.Superadminnotifications.AddRangeAsync(notifications);
            await _context.SaveChangesAsync();
        }


    }
}

