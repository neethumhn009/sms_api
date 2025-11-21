using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Service.FeeServices
{
    public class FeeFineAdjustmentExpiryScheduler : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger<FeeFineAdjustmentExpiryScheduler> _logger;
        private readonly TimeSpan _scheduleTime = new TimeSpan(10, 0, 0); // 10:00 AM IST

        public FeeFineAdjustmentExpiryScheduler(IServiceProvider serviceProvider,
                                                ILogger<FeeFineAdjustmentExpiryScheduler> logger)
        {
            _serviceProvider = serviceProvider;
            _logger = logger;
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

                // Schedule next run at 10:00 AM IST
                var scheduledTime = now.Date.Add(_scheduleTime);
                if (now > scheduledTime)
                    scheduledTime = scheduledTime.AddDays(1);

                var delay = scheduledTime - now;
                _logger.LogInformation("[FeeFineAdjustmentExpiryScheduler] Waiting {Delay} until next run at {ScheduledTime}", delay, scheduledTime);

                await Task.Delay(delay, stoppingToken);

                try
                {
                    using var scope = _serviceProvider.CreateScope();
                    var repository = scope.ServiceProvider.GetRequiredService<IFeePaymentRepository>();

                    _logger.LogInformation("[FeeFineAdjustmentExpiryScheduler] Running soft delete for expired adjustments and fines at {Time}", DateTime.UtcNow);

                    await repository.SoftDeleteAdjustmentTransactionsAsync(DateTime.UtcNow, stoppingToken);
                    await repository.SoftDeleteFineTransactionsAsync(DateTime.UtcNow, stoppingToken);

                    _logger.LogInformation("[FeeFineAdjustmentExpiryScheduler] Completed soft delete successfully.");
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "[FeeFineAdjustmentExpiryScheduler] Error occurred during soft delete.");
                }
            }
        }
    }
}
