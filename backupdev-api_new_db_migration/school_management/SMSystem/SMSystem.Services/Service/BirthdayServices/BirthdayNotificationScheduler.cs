using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using SMSystem.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Service.BirthdayServices
{
    public class BirthdayNotificationScheduler : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;

        public BirthdayNotificationScheduler(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            var istZone = TimeZoneInfo.FindSystemTimeZoneById(
          RuntimeInformation.IsOSPlatform(OSPlatform.Windows)
              ? "India Standard Time"
              : "Asia/Kolkata");
            while (!stoppingToken.IsCancellationRequested)
            {
                var now = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, istZone);

                // Schedule 10:00 AM IST
                var scheduledTime = new DateTime(now.Year, now.Month, now.Day, 10, 0, 0);


                if (now > scheduledTime)
                    scheduledTime = scheduledTime.AddDays(1);

                var delay = scheduledTime - now;
                Console.WriteLine($"[Scheduler] Waiting {delay} until next run at {scheduledTime}");
                await Task.Delay(delay, stoppingToken);

                using (var scope = _serviceProvider.CreateScope())
                {
                    var notificationService = scope.ServiceProvider.GetRequiredService<INotificationRepository>();
                    //await notificationService.SendTeacherBirthdayNotificationsAsync();
                    //await notificationService.SendStudentBirthdayNotificationsAsync(); 
                    try
                    {
                        Console.WriteLine("[Scheduler] Running Homework Notifications...");
                        await notificationService.SendHomeworkReminderNotificationsAsync();

                        Console.WriteLine("[Scheduler] Running Birthday Notifications...");
                        await notificationService.SendTeacherBirthdayNotificationsAsync();
                        await notificationService.SendStudentBirthdayNotificationsAsync();

                        Console.WriteLine("[Scheduler] Running Meeting Notifications...");
                        await notificationService.SendMeetingReminderNotificationsAsync();
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"[Scheduler] Error: {ex.Message}");
                    }
                }
            }
            }
        }

    }


