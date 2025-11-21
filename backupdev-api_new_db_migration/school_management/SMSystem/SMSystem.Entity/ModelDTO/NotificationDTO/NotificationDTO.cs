using Humanizer;
using SMSystem.Entity.Models.LibraryManagement;
using System.ComponentModel.DataAnnotations;

using System.ComponentModel.DataAnnotations;

public class NotificationDTO
{
    public int Id { get; set; }
    public string Title { get; set; }
    public string Message { get; set; }
    public string Sender { get; set; }
    public string TimeAgo { get; set; }
    public string ParentId { get; set; }
    public bool IsRead { get; set; }
}
public class AdminNotificationDTO
{
    public int Id { get; set; }
    public string Title { get; set; }
    public string Message { get; set; }
    public string adminName { get; set; }
    public string adminId { get; set; }
    public string TimeAgo { get; set; }
    public bool IsRead { get; set; }
}


public class ChannelDetailDTO
{
    public bool notify { get; set; }
    public List<string> channels { get; set; }
}

public class UpdateNotificationChannelsDTO : IValidatableObject
{
    public int NotificationId { get; set; }

    public ChannelDetailDTO parent { get; set; }
    public ChannelDetailDTO teacher { get; set; }
    public ChannelDetailDTO driver { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        var allowedChannels = new HashSet<string> { "notification", "pushnotification", "sms", "whatsapp", "email" };

        foreach (var (role, detail) in new[] {
            ("Parent", parent),
            ("Teacher", teacher),
            ("Driver", driver)
        })
        {
            if (detail != null)
            {
                var cleanChannels = detail.channels?.Where(c => !string.IsNullOrWhiteSpace(c)).ToList();

                if (!detail.notify && cleanChannels != null && cleanChannels.Any())
                {
                    yield return new ValidationResult(
                        $"{role} cannot have channels if notify is false.",
                        new[] { $"{role.ToLower()}.channels" });
                    continue;
                }

                if (detail.notify && (cleanChannels == null || !cleanChannels.Any()))
                {
                    yield return new ValidationResult(
                        $"{role} must have at least one channel if notify is true.",
                        new[] { $"{role.ToLower()}.channels" });
                    continue;
                }

                if (cleanChannels != null)
                {
                    foreach (var ch in cleanChannels)
                    {
                        if (!allowedChannels.Contains(ch.ToLower()))
                        {
                            yield return new ValidationResult(
                                $"Invalid channel '{ch}' for {role}. Allowed: notification, pushnotification, sms, whatsapp, email.",
                                new[] { $"{role.ToLower()}.channels" });
                        }
                    }
                }
            }
        }
    }
}

public class GetNotifyDTO
    { public bool? NotificationEnable { get; set; }
        public int NotificationId { get; set; }
        public string NotificationName { get; set; }
        public string? NotificationDescription { get; set; }

        public bool? parentnotify { get; set; }
        public List<string> parentChannels { get; set; }

        public bool? teachernotify { get; set; }
        public List<string> teacherChannels { get; set; }

        public bool? drivernotify { get; set; }
        public List<string> driverChannels { get; set; }
    public bool? Superadminnotify { get; set; }
    public List<string> superadminchannels { get; set; }
    public bool? adminnotify { get; set; }
    public List<string> adminchannels { get; set; }
    public bool? hrmsadminnotify { get; set; }
    public List<string> hrmsadminchannels { get; set; }
    public bool? libraryadminnotify { get; set; }
    public List<string> libraryadminchannels { get; set; }
    public List<string> AvailableChannels { get; set; }
    public List<string?> AvailableReceipents { get; set; }


    public int SchoolId { get; set; }
    }
public class CreateNotificationCategoryDTO
{
    public string NotificationName { get; set; }
    public string?Notificationdescription{get;set;}
    public int SchoolId { get; set; }
}
public class UpdateNotificationCategoryDTO
{
    public List<NotificationUpdateItem> Notifications { get; set; } = new();
}

public class NotificationUpdateItem
{
    public int NotificationId { get; set; }
    public bool Enablenotification { get; set; }
    public bool? ParentNotify { get; set; }
    public bool? TeacherNotify { get; set; }
    public bool? DriverNotify { get; set; }
    public bool? SuperAdminNotify { get; set; }
    public bool? AdminNotify { get; set; }
    public bool? HrmsAdminNotify { get; set; }
    public bool? LibraryAdminNotify { get; set; }

    public List<string> Channels { get; set; }
    

}

public class GetNotifyedDTO
{
    public int NotificationId { get; set; }
    public string NotificationName { get; set; }
    public string NotificationDescription { get; set; }
    public int SchoolId { get; set; }

    public bool? parentnotify { get; set; }
    public bool? teachernotify { get; set; }
    public bool? drivernotify { get; set; }

    public List<string> parentChannels { get; set; }
    public List<string> teacherChannels { get; set; }
    public List<string> driverChannels { get; set; }

   
}







