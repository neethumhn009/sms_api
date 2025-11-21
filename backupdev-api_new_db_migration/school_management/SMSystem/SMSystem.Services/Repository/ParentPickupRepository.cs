using Microsoft.EntityFrameworkCore;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.Models;
using SMSystem.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Repository
{
    public class ParentPickupRepository:ParentPickupInterface
    {
        private readonly ApplicationDbContext _context;
        public ParentPickupRepository(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<ParentPickup> CreateParentPickupAsync(ParentPickup ParentPickup)
        {
            await _context.ParentPickup.AddAsync(ParentPickup);
            await _context.SaveChangesAsync();
            return ParentPickup;
        }

        public async Task<List<ParentPickup>> GetParentPickupAsync()
        {
            return await _context.ParentPickup
                 .Include(c => c.BusRoutes)
                .Include(c => c.PickupPoint)
                .ToListAsync();
        }

        public async Task<ParentPickup?> GetParentPickupByIdAsync(int attendanceId)
        {
            var des = await _context.ParentPickup
                .Include(c => c.BusRoutes)
                .Include(c => c.PickupPoint)
                .FirstOrDefaultAsync(d => d.ParentPickupId == attendanceId);
            if (des == null) return null;

            return des;

        }

        public async Task<ParentPickup?> DeleteParentPickupAsync(int id)
        {
            var des = await _context.ParentPickup.FirstOrDefaultAsync(d => d.ParentPickupId == id);
            if (des == null) return null;
            _context.ParentPickup.Remove(des);
            await _context.SaveChangesAsync();
            return des;

        }
        public async Task<ParentPickup?> UpdateParentPickupAsync(int id, ParentPickup _des)
        {
            var des = await _context.ParentPickup.FirstOrDefaultAsync(d => d.ParentPickupId == id);
            if (des is null) return null;
            des.Address = _des.Address;
            des.RouteId = _des.RouteId;
            des.PickupId = _des.PickupId;



            await _context.SaveChangesAsync();

            return _des;
        }
       
    }
}
