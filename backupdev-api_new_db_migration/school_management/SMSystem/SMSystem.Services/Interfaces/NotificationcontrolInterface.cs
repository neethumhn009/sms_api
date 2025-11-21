using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SMSystem.Entity.Models;

namespace SMSystem.Services.Interfaces
{
    public interface NotificationcontrolInterface
    {
        Task<Notificationcontrol> AddNotificationCategoryAsync(CreateNotificationCategoryDTO dto);
        Task<bool> UpdateNotificationCategoryAsync(UpdateNotificationCategoryDTO dto);

        Task<GetNotifyedDTO?> UpdateNotificationChannelsAsync(UpdateNotificationChannelsDTO dto);
        Task<List<GetNotifyDTO>> GetNotificationsBySchoolIdAsync(int schoolId);
        Task<bool> DeleteNotificationAsync(int notificationId);

    }
}
