using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.Models;
using SMSystem.Services.Interfaces;

namespace SMSystem.Services.Repository
{
    public class DriverNotificationRepository : IDriverNotificationRepository
    {
        private readonly ApplicationDbContext _context;

        public DriverNotificationRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task AddDriverNotificationAsync(DriverNotification driverNotification)
        {
            var driverExists = await _context.Users.AnyAsync(p => p.Id == driverNotification.DriverId);
            if (!driverExists)
            {
                throw new Exception("Driver not found.");
            }

            await _context.DriverNotification.AddAsync(driverNotification);
            await _context.SaveChangesAsync();
        }
        public async Task<IEnumerable<DriverNotification>> GetAllByDriverIdAsync(string driverId)
        {
            return await _context.DriverNotification
                .Where(n => n.DriverId == driverId)
                .OrderByDescending(n => n.CreatedAt)
                .ToListAsync();
        }
        public async Task<DriverNotification> GetByIdAsync(int id)
        {
            return await _context.DriverNotification.FindAsync(id);
        }
        public async Task<bool> MarkAsReadAsync(int driverNotificationId)
        {
            var notification = await _context.DriverNotification.FindAsync(driverNotificationId);
            if (notification == null)
            {
                return false;
            }

            notification.IsRead = true;
            _context.DriverNotification.Update(notification);
            await _context.SaveChangesAsync();
            return true;
        }
        public async Task<int> GetUnreadCountAsync(string driverId)
        {
            return await _context.DriverNotification.CountAsync(n => !n.IsRead && n.DriverId == driverId);
        }
        public async Task<bool> DeleteAllByParentIdAsync(string driverId)
        {
            var notifications = await _context.DriverNotification.Where(n => n.DriverId == driverId).ToListAsync();

            if (!notifications.Any())
                return false;

            _context.DriverNotification.RemoveRange(notifications);
            await _context.SaveChangesAsync();

            return true;
        }
        public async Task<bool> DeleteAsync(int id, string driverId)
        {
            var notification = await _context.DriverNotification.FirstOrDefaultAsync(n => n.Id == id && n.DriverId == driverId);
            if (notification != null)
            {
                _context.DriverNotification.Remove(notification);
                await _context.SaveChangesAsync();
                return true;
            }
            return false;
        }
    }
}
