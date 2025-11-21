using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using SMSystem.Services.Interfaces;
using SMSystem.Services.Repository.Finance;
using SMSystem.Services.Service.pushnotificationservices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Service.FeeServices
{
    public class FeeDueNotificationScheduler : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;


        public FeeDueNotificationScheduler(IServiceProvider serviceProvider)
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
                var scheduledTime = new DateTime(now.Year, now.Month, now.Day, 10, 0, 0); // 10 AM

                if (now > scheduledTime)
                    scheduledTime = scheduledTime.AddDays(1);

                var delay = scheduledTime - now;
                Console.WriteLine($"[FeeDueScheduler] Waiting {delay} until next run at {scheduledTime}");
                await Task.Delay(delay, stoppingToken);

                using (var scope = _serviceProvider.CreateScope())
                {
                    var notificationService = scope.ServiceProvider.GetRequiredService<INotificationRepository>();
                    try
                    {
                        Console.WriteLine("[FeeDueScheduler] Running Fee Due Notifications...");
                        await notificationService.SendStudentFeeDueNotificationsAsync();
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"[FeeDueScheduler] Error: {ex.Message}");
                    }
                }
            }
        }
    }
}
