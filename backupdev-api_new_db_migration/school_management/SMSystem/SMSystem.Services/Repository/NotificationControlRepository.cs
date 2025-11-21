using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Services.Interfaces;
using SMSystem.Entity.Models;
using Microsoft.EntityFrameworkCore;


namespace SMSystem.Services.Repository
{
    public class NotificationControlRepository : NotificationcontrolInterface
    {
        private readonly ApplicationDbContext _context;
        //constructor
        public NotificationControlRepository(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<Notificationcontrol> AddNotificationCategoryAsync(CreateNotificationCategoryDTO dto)
        {
            var exists = await _context.Notificationcontrols
        .AnyAsync(n => n.NotificationName.ToLower() == dto.NotificationName.ToLower()
                    && n.SchoolId == dto.SchoolId);

            if (exists)
            {
                return null; // or throw new Exception("Duplicate entry")
            }
            var category = new Notificationcontrol
            {
                NotificationName = dto.NotificationName,
                Notificationdescription=dto.Notificationdescription,
                SchoolId = dto.SchoolId
            };

            _context.Notificationcontrols.Add(category);
            await _context.SaveChangesAsync();
            return category;
        }
        public async Task<bool> UpdateNotificationCategoryAsync(UpdateNotificationCategoryDTO dto)
        {
            var ids = dto.Notifications.Select(n => n.NotificationId).ToList();

            var notifications = await _context.Notificationcontrols
                .Include(n => n.NotificationChannels)
                .Where(n => ids.Contains(n.NotificationId))
                .ToListAsync();

            if (notifications.Count == 0)
                return false;

            foreach (var notification in notifications)
            {
                var updateItem = dto.Notifications.First(x => x.NotificationId == notification.NotificationId);

                
                // UPDATE ALL FLAGS
                
                notification.Enable = updateItem.Enablenotification;
                notification.parentnotify = updateItem.ParentNotify;
                notification.teachernotify = updateItem.TeacherNotify;
                notification.drivernotify = updateItem.DriverNotify;
                notification.SuperAdminNotify = updateItem.SuperAdminNotify;
                notification.Adminnotify = updateItem.AdminNotify;
                notification.HrmsAdminNotify = updateItem.HrmsAdminNotify;
                notification.libraryadminNotify = updateItem.LibraryAdminNotify;


                if (updateItem.Channels != null)
                {
                    // All valid user groups in the system
                    string[] allUserTypes = {
                "Parent", "Teacher", "Driver",
                "Admin", "SuperAdmin", "HrmsAdmin", "LibraryAdmin"
            };

                    foreach (var userType in allUserTypes)
                    {
                        var existingChannels = notification.NotificationChannels
                            .Where(c => c.UserType == userType)
                            .Select(c => c.NotificationChannelName)
                            .ToList();

                        // Remove channels that are no longer selected
                        var channelsToRemove = existingChannels
                            .Where(c => !updateItem.Channels.Contains(c))
                            .ToList();

                        foreach (var ch in channelsToRemove)
                        {
                            var entity = notification.NotificationChannels
                                .First(c => c.NotificationChannelName == ch && c.UserType == userType);

                            _context.notificationChannels.Remove(entity);
                        }

                        // Add new channels
                        var channelsToAdd = updateItem.Channels
                            .Where(c => !existingChannels.Contains(c))
                            .ToList();

                        foreach (var ch in channelsToAdd)
                        {
                            notification.NotificationChannels.Add(new NotificationChannel
                            {
                                NotificationId = notification.NotificationId,
                                NotificationChannelName = ch,
                                UserType = userType
                            });
                        }
                    }
                }
            }

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<GetNotifyedDTO?> UpdateNotificationChannelsAsync(UpdateNotificationChannelsDTO dto)
        {
            var notification = await _context.Notificationcontrols
                .Include(n => n.NotificationChannels)
                .FirstOrDefaultAsync(n => n.NotificationId == dto.NotificationId );

            if (notification == null)
                return null;

            // Remove existing channels
            _context.notificationChannels.RemoveRange(notification.NotificationChannels);

            var newChannels = new List<NotificationChannel>();

            // Handle Parent
            if (dto.parent != null && dto.parent.notify)
            {
                notification.parentnotify = true;
                foreach (var ch in dto.parent.channels)
                {
                    newChannels.Add(new NotificationChannel
                    {
                        NotificationId = dto.NotificationId,
                        NotificationChannelName = ch,
                        UserType = "Parent"
                    });
                }
            }
            else
            {
                notification.parentnotify = false;
            }

            // Handle Teacher
            if (dto.teacher != null && dto.teacher.notify)
            {
                notification.teachernotify = true;
                foreach (var ch in dto.teacher.channels)
                {
                    newChannels.Add(new NotificationChannel
                    {
                        NotificationId = dto.NotificationId,
                        NotificationChannelName = ch,
                        UserType = "Teacher"
                    });
                }
            }
            else
            {
                notification.teachernotify = false;
            }

            // Handle Driver
            if (dto.driver != null && dto.driver.notify)
            {
                notification.drivernotify = true;
                foreach (var ch in dto.driver.channels)
                {
                    newChannels.Add(new NotificationChannel
                    {
                        NotificationId = dto.NotificationId,
                        NotificationChannelName = ch,
                        UserType = "Driver"
                    });
                }
            }
            else
            {
                notification.drivernotify = false;
            }

            await _context.notificationChannels.AddRangeAsync(newChannels);
            await _context.SaveChangesAsync();

            // Return full updated data
            return new GetNotifyedDTO
            {
                NotificationId = notification.NotificationId,
                NotificationName = notification.NotificationName,
                NotificationDescription = notification.Notificationdescription,
                SchoolId = notification.SchoolId,
                parentnotify = notification.parentnotify,
                teachernotify = notification.teachernotify,
                drivernotify = notification.drivernotify,
                parentChannels = newChannels
                    .Where(c => c.UserType == "Parent")
                    .Select(c => c.NotificationChannelName)
                    .ToList(),
                teacherChannels = newChannels
                    .Where(c => c.UserType == "Teacher")
                    .Select(c => c.NotificationChannelName)
                    .ToList(),
                driverChannels = newChannels
                    .Where(c => c.UserType == "Driver")
                    .Select(c => c.NotificationChannelName)
                    .ToList(),
            };
        }

        public async Task<List<GetNotifyDTO>> GetNotificationsBySchoolIdAsync(int schoolId)
        {
            // Get default channels based on notification name
           
            var notifications = await _context.Notificationcontrols
                .Include(n => n.NotificationChannels)
                .Where(n => n.SchoolId == schoolId)
                .ToListAsync();

            return notifications.Select(n =>
            {
            // Get default channels based on notification name
            var defaultChannels = DefaultNotificationChannels.ContainsKey(n.NotificationName.ToLower().Trim())
                ? DefaultNotificationChannels[n.NotificationName.ToLower().Trim()]
                : new List<string>();
                var defaultRecipients = DefaultRecipients.ContainsKey(n.NotificationName)
    ? DefaultRecipients[n.NotificationName]
    : new List<string>();

                return new GetNotifyDTO
            {

                NotificationEnable = n.Enable,
                NotificationId = n.NotificationId,
                NotificationName = n.NotificationName,
                NotificationDescription = n.Notificationdescription,
                SchoolId = n.SchoolId,
                parentnotify = n.parentnotify,
                teachernotify = n.teachernotify,
                drivernotify = n.drivernotify,
                Superadminnotify = n.SuperAdminNotify,
                adminnotify = n.Adminnotify,
                hrmsadminnotify = n.HrmsAdminNotify,
                libraryadminnotify = n.libraryadminNotify,
                parentChannels = n.NotificationChannels
                    .Where(c => !string.IsNullOrEmpty(c.UserType) && c.UserType.ToLower() == "parent")
                    .Select(c => c.NotificationChannelName)
                    .ToList(),
                teacherChannels = n.NotificationChannels
                    .Where(c => !string.IsNullOrEmpty(c.UserType) && c.UserType.ToLower() == "teacher")
                    .Select(c => c.NotificationChannelName)
                    .ToList(),
                driverChannels = n.NotificationChannels
                    .Where(c => !string.IsNullOrEmpty(c.UserType) && c.UserType.ToLower() == "driver")
                    .Select(c => c.NotificationChannelName)
                    .ToList(),
                superadminchannels = n.NotificationChannels
                    .Where(c => !string.IsNullOrEmpty(c.UserType) && c.UserType.ToLower() == "superadmin")
                    .Select(c => c.NotificationChannelName)
                    .ToList(),
                adminchannels = n.NotificationChannels
                    .Where(c => !string.IsNullOrEmpty(c.UserType) && c.UserType.ToLower() == "admin")
                    .Select(c => c.NotificationChannelName)
                    .ToList(),
                hrmsadminchannels = n.NotificationChannels
                    .Where(c => !string.IsNullOrEmpty(c.UserType) && c.UserType.ToLower() == "hrmsadmin")
                    .Select(c => c.NotificationChannelName)
                    .ToList(),
                libraryadminchannels = n.NotificationChannels
                    .Where(c => !string.IsNullOrEmpty(c.UserType) && c.UserType.ToLower() == "libraryadmin")
                    .Select(c => c.NotificationChannelName)
                    .ToList(),
                AvailableChannels = defaultChannels,
                AvailableReceipents=defaultRecipients
            };
            }).ToList();
       
        }


        public async Task<bool> DeleteNotificationAsync(int notificationId)
        {
            var notification = await _context.Notificationcontrols
                .Include(n => n.NotificationChannels)
                .FirstOrDefaultAsync(n => n.NotificationId == notificationId);

            if (notification == null)
                return false;

            // Remove related NotificationChannels
            _context.notificationChannels.RemoveRange(notification.NotificationChannels);

            // Remove main Notificationcontrol
            _context.Notificationcontrols.Remove(notification);

            await _context.SaveChangesAsync();
            return true;
        }
        private static readonly Dictionary<string, List<string>> DefaultNotificationChannels =
       new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase)
   {
    { "Vehicle Departure/Arrival", new List<string> { "Notification", "Pushnotification" , "SMS" } },
    { "Student Leave Request", new List<string> { "Notification", "Pushnotification", "SMS" } },
    { "Exam Schedule Published", new List<string> { "Notification", "Pushnotification", "SMS" } },
    { "Exam Result Published", new List<string> { "Notification", "Pushnotification", "SMS" } },
      { "School Event Notification", new List<string> { "Notification", "Pushnotification", "SMS" } },
            { "New Message From Teacher/Admin", new List<string> { "Notification", "Pushnotification", "SMS" } },
                  { "New Message from Parent", new List<string> { "Notification", "Pushnotification", "SMS" } },
                        { "Live Meeting Scheduled", new List<string> { "Notification", "Pushnotification", "SMS" } },
                              { "Homework Assigned", new List<string> { "Notification", "Pushnotification", "SMS" } },
                                    { "School Notice Notification", new List<string> { "Notification", "Pushnotification", "SMS" } },
                                          { "Birthday", new List<string> { "Notification", "Pushnotification", "SMS" } },
                                                 { "New E-Book to Library Collection", new List<string> { "Notification", "SMS" } },
                                                            { "New Physical to Library Collection", new List<string> { "Notification", "Pushnotification", "SMS" } },
                                                               { "E-Book requests", new List<string> { "Notification", "Pushnotification", "SMS" } },
                                                                    { "Book-Reservation Requests", new List<string> { "Notification", "SMS" } },
                                                                    { "Leave Apply From Staff", new List<string> { "Notification", "SMS" } },
                                                                  { "Resignation From Staff", new List<string> { "Notification", "SMS" } },
   };
        private static readonly Dictionary<string, List<string>> DefaultRecipients =
    new(StringComparer.OrdinalIgnoreCase)
{
    { "Vehicle Departure/Arrival", new List<string> { "parent", "superadmin", "admin" } },

    { "Student Leave Request", new List<string> { "teacher" } },

    { "Exam Schedule Published", new List<string> { "parent", "teacher", "superadmin" } },

    { "Exam Result Published", new List<string> { "parent", "superadmin", "admin" } },

    { "School Event Notification", new List<string> { "parent", "teacher", "superadmin", "admin" } },

    { "New Message From Teacher/Admin", new List<string> { "parent", "teacher", "superadmin" } },

    { "New Message from Parent", new List<string> { "teacher", "superadmin" } },

    { "Live Meeting Scheduled", new List<string> { "parent", "teacher", "superadmin", "admin" } },

    { "Homework Assigned", new List<string> { "parent", "teacher" } },

    { "School Notice Notification", new List<string> { "parent", "teacher", "superadmin", "admin" } },

    { "Birthday", new List<string> { "parent", "teacher" } },

    { "New E-Book to Library Collection", new List<string> { "libraryadmin" } },

    { "New Physical to Library Collection", new List<string> { "libraryadmin" } },

    { "E-Book requests", new List<string> { "libraryadmin" } },

    { "Book-Reservation Requests", new List<string> { "libraryadmin" } },

    { "Leave Apply From Staff", new List<string> { "hrmsadmin" } },

    { "Resignation From Staff", new List<string> { "superadmin", "hrmsadmin" } }
};



    }
}


