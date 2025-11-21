using Microsoft.Extensions.Options;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using SMSystem.Services.Service.OtpServices;


namespace SMSystem.Services.Service.pushnotificationservices
{
   public class Handlenotificationservices
    {
        private readonly PushNotificationService _pushService;
        private readonly NotificationService _notificationService;
        private readonly ApplicationDbContext _context;
        private readonly OtpService _otp;

        public Handlenotificationservices(PushNotificationService pushService,NotificationService notificationService,ApplicationDbContext context,OtpService otp)
        {
            _pushService = pushService;
            _notificationService = notificationService;
            _context = context;
            _otp = otp;

        }
        public async Task HandleNotificationsAsync(
            int schoolId,
            string eventName,
            string title,
            string message,
            List<string> teacherUserIds,
            List<string> parentUserIds,
            List<string> superAdminUserIds)
        {
            // ...

            var notifControl = await _context.Notificationcontrols
                //.Include(n => n.NotificationChannels) // Remove if NotificationChannels is not a navigation property
                .Where(n => n.Enable == true
                            && n.NotificationName.Trim().ToLower() == eventName.ToLower()
                            && n.SchoolId == schoolId)
                .FirstOrDefaultAsync();

            if (notifControl == null)
                return;

            // If NotificationChannels is a navigation property, manually load it if lazy loading is not enabled
            if (notifControl.NotificationChannels == null)
            {
                notifControl.NotificationChannels = _context.Entry(notifControl)
                    .Collection("NotificationChannels")
                    .Query()
                    .Cast<NotificationChannel>()
                    .ToList();
            }

            // Group channels by UserType
            var channelsByUserType = notifControl.NotificationChannels
                .GroupBy(x => x.UserType?.ToLower() ?? string.Empty)
                .ToDictionary(
                    g => g.Key,
                    g => g.Select(c => c.NotificationChannelName.ToLower()).ToList()
                );
            //string smsMessage = $"{message} - Edship Technologies";

            // ---------------- TEACHERS ----------------
            if (teacherUserIds != null && teacherUserIds.Any())
            {
                if (channelsByUserType.TryGetValue("teacher", out var teacherChannels))
                {
                    // Problem 2: Convert int userIds to string
                    var teacherUserIdStrings = teacherUserIds.Select(id => id.ToString()).ToList();

                    if (teacherChannels.Contains("notification"))
                    {
                        await _notificationService.SaveTeacherNotificationsAsync(
                            teacherUserIdStrings, title, message, "Admin");
                    }

                    if (teacherChannels.Contains("pushnotification"))
                    {
                        // Problem 3: UserDevice.UserId is string, teacherUserIds is int
                        var deviceIds = await _context.UserDevices
                            .Where(d => teacherUserIdStrings.Contains(d.UserId))
                            .Select(d => d.DeviceId)
                            .ToListAsync();

                        if (deviceIds.Any())
                            await _pushService.SendPushNotificationTeacherAsync(title, message, deviceIds);
                    }
                    // 3️⃣ SMS Notification
                    //if (teacherChannels.Contains("sms"))
                    //{
                    //    var teacherPhones = await _context.Users
                    //        .Where(t => teacherUserIdStrings.Contains(t.Id))
                    //        .Select(t => t.PhoneNumber)
                    //        .Where(p => p != null)
                    //        .ToListAsync();

                    //    foreach (var phone in teacherPhones)
                    //        await _otp.SendSmsAsync(phone, smsMessage);
                    //}

                }
            }

            // ---------------- PARENTS ----------------
            if (parentUserIds != null && parentUserIds.Any())
            {
                if (channelsByUserType.TryGetValue("parent", out var parentChannels))
                {
                    // Problem 4: Convert int userIds to string
                    var parentUserIdStrings = parentUserIds.Select(id => id.ToString()).ToList();

                    if (parentChannels.Contains("notification"))
                    {
                        await _notificationService.SaveParentNotificationsAsync(
                            parentUserIdStrings, title, message, "Admin");
                    }

                    if (parentChannels.Contains("pushnotification"))
                    {
                        // Problem 5: UserDevice.UserId is string, parentUserIds is int
                        var deviceIds = await _context.UserDevices
                            .Where(d => parentUserIdStrings.Contains(d.UserId))
                            .Select(d => d.DeviceId)
                            .ToListAsync();

                        if (deviceIds.Any())
                            await _pushService.SendPushNotificationAsync(title, message, deviceIds);
                    }
                    // 3️⃣ SMS Notification
                    //if (parentChannels.Contains("sms"))
                    //{
                    //    var parentPhones = await _context.Parents
                    //        .Where(p => parentUserIdStrings.Contains(p.Id))
                    //        .Select(p => p.PhoneNumber)
                    //        .Where(p => p != null)
                    //        .ToListAsync();

                    //    foreach (var phone in parentPhones)
                    //        await _otp.SendSmsAsync(phone, smsMessage);
                    //}
                }
            }

            // ---------------- SUPER ADMIN ----------------
            if (superAdminUserIds != null && superAdminUserIds.Any())
            {
                if (channelsByUserType.TryGetValue("superadmin", out var superAdminChannels))
                {
                    // Problem 6: Convert int userIds to string
                    var superAdminUserIdStrings = superAdminUserIds.Select(id => id.ToString()).ToList();

                    if (superAdminChannels.Contains("notification"))
                    {
                        await _notificationService.SavesuperadminNotificationsAsync(
                            superAdminUserIdStrings, title, message, "Admin");
                    }
                    // 2️⃣ SMS Notification
                    //if (superAdminChannels.Contains("sms"))
                    //{
                    //    var superAdminPhones = await _context.Users
                    //        .Where(u => superAdminUserIdStrings.Contains(u.Id))
                    //        .Select(u => u.PhoneNumber)
                    //        .Where(p => p != null)
                    //        .ToListAsync();

                    //    foreach (var phone in superAdminPhones)
                    //        await _otp.SendSmsAsync(phone, smsMessage);
                    //}
                }

            }

        }

    }
}
