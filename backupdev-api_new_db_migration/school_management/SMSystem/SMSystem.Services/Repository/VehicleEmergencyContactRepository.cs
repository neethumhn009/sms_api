using Microsoft.EntityFrameworkCore;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.Models.TransportationModels;
using SMSystem.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Repository
{
    public class VehicleEmergencyContactRepository : IVehicleEmergencyContactInterface
    {
        private readonly ApplicationDbContext _context;

        public VehicleEmergencyContactRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<VehicleEmergencyContact> CreateAsync(VehicleEmergencyContact contact)
        {
            _context.VehicleEmergencyContacts.Add(contact);
            await _context.SaveChangesAsync();

            return await _context.VehicleEmergencyContacts
                .Include(c => c.School)
                .FirstOrDefaultAsync(c => c.Id == contact.Id)
                   ?? contact; // fallback in case include fails
        }

        public async Task<IEnumerable<VehicleEmergencyContact>> GetAllAsync(int schoolId)
        {
            return await _context.VehicleEmergencyContacts
                .Include(c => c.School)
                .Where(c => !c.IsDeleted && c.SchoolId == schoolId)
                .ToListAsync();

        }

        public async Task<VehicleEmergencyContact?> GetByIdAsync(int id)
        {
            return await _context.VehicleEmergencyContacts
                .Include(c => c.School)
                .FirstOrDefaultAsync(c => c.Id == id && !c.IsDeleted);
        }

        public async Task<VehicleEmergencyContact?> UpdateAsync(VehicleEmergencyContact contact)
        {
            _context.VehicleEmergencyContacts.Update(contact);
            await _context.SaveChangesAsync();

            return await _context.VehicleEmergencyContacts
                .Include(c => c.School)
                .FirstOrDefaultAsync(c => c.Id == contact.Id)
                   ?? contact; // fallback in case include fails
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var contact = await _context.VehicleEmergencyContacts.FindAsync(id);
            if (contact == null || contact.IsDeleted)
                return false;

            contact.IsDeleted = true;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ExistsByNumberAsync(string number, int schoolId)
        {
            return await _context.VehicleEmergencyContacts
                .AnyAsync(c => c.Number == number && c.SchoolId == schoolId && !c.IsDeleted);
        }

        public async Task<bool> ExistsByNumberAsync(string number, int schoolId, int? excludeId = null)
        {
            return await _context.VehicleEmergencyContacts
                .AnyAsync(c =>
                    c.Number == number &&
                    c.SchoolId == schoolId &&
                    !c.IsDeleted &&
                    (!excludeId.HasValue || c.Id != excludeId.Value)
                );
        }

    }
}
