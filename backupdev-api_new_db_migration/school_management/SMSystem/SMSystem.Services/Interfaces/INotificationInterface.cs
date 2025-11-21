    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using System.Threading.Tasks;
    using SMSystem.Entity.Models;

namespace SMSystem.Services.Interfaces
{
    public interface INotificationRepository
    {
        Task<IEnumerable<Notification>> GetAllByParentIdAsync(string parentId);
        Task<IEnumerable<Adminnotification>> GetAllByAdminIdAsync(string adminId);
        Task<IEnumerable<Superadminnotification>> GetAllBysuperAdminIdAsync(string adminId);

        Task<Notification> GetByIdAsync(int id);
        Task AddAsync(Notification notification);
        Task<bool> DeleteAsync(int id, string parentId);
        Task<bool> DeleteAllByParentIdAsync(string parentId);
        Task<bool> MarkAsReadAsync(int notificationId);
        Task<bool> MarkAsReadAdminAsync(int notificationId);
        Task<bool> MarkAsReadSuperadminAsync(int notificationId);
        Task<int> GetUnreadCountAsync(string parentId);
        Task<int> GetUnreadCountAdminAsync(string adminId);
        Task<int> GetUnreadCountSuperadminAsync(string superadminId);
        Task SendTeacherBirthdayNotificationsAsync();
        Task SendStudentBirthdayNotificationsAsync();
        Task SendTestNotification();
        Task SendHomeworkReminderNotificationsAsync();
        Task SendMeetingReminderNotificationsAsync();
        Task SendStudentFeeDueNotificationsAsync();
        Task SendNotificationAsync(int studentId, string message, string type);

    }
}
