using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using SMSystem.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Service
{
    public class HomeworkNotificationScheduler : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;

        public HomeworkNotificationScheduler(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            TimeZoneInfo istZone = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");
            while (!stoppingToken.IsCancellationRequested)
            {
                var now = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, istZone);

                // Schedule for 10:00 AM IST
                var scheduledTime = new DateTime(now.Year, now.Month, now.Day, 10, 0, 0);
                if (now > scheduledTime)
                    scheduledTime = scheduledTime.AddDays(1);

                var delay = scheduledTime - now;
                await Task.Delay(delay, stoppingToken);

                using (var scope = _serviceProvider.CreateScope())
                {
                    var notificationService = scope.ServiceProvider.GetRequiredService<INotificationRepository>();
                    await notificationService.SendHomeworkReminderNotificationsAsync();
                }
            }
        }
    }
}
