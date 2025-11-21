using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SMSystem.Entity.Models;

namespace SMSystem.Services.Interfaces
{
    public interface IDriverNotificationRepository
    {
        Task AddDriverNotificationAsync(DriverNotification driverNotification);
        Task<IEnumerable<DriverNotification>> GetAllByDriverIdAsync(string parentId);
        Task<DriverNotification> GetByIdAsync(int id);
        Task<bool> MarkAsReadAsync(int driverNotificationId);
        Task<int> GetUnreadCountAsync(string driverId);
        Task<bool> DeleteAsync(int id, string driverId);
        Task<bool> DeleteAllByParentIdAsync(string driverId);

    }
}
