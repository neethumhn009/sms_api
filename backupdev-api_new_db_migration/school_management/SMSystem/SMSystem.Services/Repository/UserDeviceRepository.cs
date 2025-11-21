using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.Models;
using SMSystem.Services.Interfaces;

namespace SMSystem.Services.Repository
{

    public class UserDeviceRepository : IUserDeviceRepository
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<UserDeviceRepository> _logger;

        public UserDeviceRepository(ApplicationDbContext context, ILogger<UserDeviceRepository> logger)
        {
            _context = context;
            _logger = logger;
        }

        /// <summary>
        /// Track device login for any user - fire and forget pattern
        /// </summary>
        public async Task TrackDeviceAsync(string userId, string deviceId, CancellationToken cancellationToken)
        {
            try
            {
                _logger.LogInformation("Attempting to track device {DeviceId} for user {UserId}", deviceId, userId);

                // Check if device already exists for this user
                var existingDevice = await _context.UserDevices
                    .FirstOrDefaultAsync(d => d.UserId == userId && d.DeviceId == deviceId, cancellationToken);

                if (existingDevice == null)
                {
                    _logger.LogInformation("Creating new device record for user {UserId} and device {DeviceId}", userId, deviceId);

                    // Create new device record
                    var newDevice = new UserDevice
                    {
                        UserId = userId,
                        DeviceId = deviceId,
                        CreatedAt = DateTime.UtcNow
                    };

                    _context.UserDevices.Add(newDevice);
                    await _context.SaveChangesAsync(cancellationToken);

                    _logger.LogInformation("Successfully saved device record for user {UserId} and device {DeviceId}", userId, deviceId);
                }
                else
                {
                    _logger.LogInformation("Device {DeviceId} already exists for user {UserId}, skipping", deviceId, userId);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to track device {DeviceId} for user {UserId}: {Error}", deviceId, userId, ex.Message);
                // Don't throw exceptions to avoid breaking the login flow
            }
        }

        /// <summary>
        /// Check if device is already registered for user
        /// </summary>
        public async Task<bool> IsDeviceRegisteredAsync(string userId, string deviceId, CancellationToken cancellationToken)
        {
            try
            {
                _logger.LogInformation("Checking if device {DeviceId} is registered for user {UserId}", deviceId, userId);

                return await _context.UserDevices
                    .AnyAsync(d => d.UserId == userId && d.DeviceId == deviceId, cancellationToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error checking device registration for user {UserId} and device {DeviceId}: {Error}", userId, deviceId, ex.Message);
                return false; // Return false on error to be safe
            }
        }
    }
}