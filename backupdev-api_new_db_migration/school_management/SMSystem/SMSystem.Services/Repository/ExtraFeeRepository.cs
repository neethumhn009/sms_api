using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.Models;
using Microsoft.EntityFrameworkCore;
using SMSystem.Services.Interfaces;

namespace SMSystem.Services.Repository
{
    public class ExtraFeeRepository : ExtraFeeInterface
    {
        private readonly ApplicationDbContext _context;

        // Constructor
        public ExtraFeeRepository(ApplicationDbContext context)
        {
            _context = context;
        }



        public async Task<ExtraFee> CreateExtraFeeAsync(ExtraFee _ExtraFee)
        {
            FeeType? school = await _context.FeeType.FindAsync(_ExtraFee.FeeTypeId);
            if (school == null) throw new KeyNotFoundException("School Not found");
            // Check if the ExtraFee with the same name already exists for the same school
            var ExtraFeeExists = await _context.ExtraFee
                .AnyAsync(c => c.FeeName == _ExtraFee.FeeName && c.FeeTypeId == _ExtraFee.FeeTypeId);


            if (ExtraFeeExists)
            {
                // Throw a KeyNotFoundException with a custom message
                throw new KeyNotFoundException($"ExtraFee '{_ExtraFee.FeeName}' already exists for this school.");
            }

            await _context.ExtraFee.AddAsync(_ExtraFee);
            await _context.SaveChangesAsync();
            return _ExtraFee;
        }

        public async Task<string?> DeleteExtraFeeAsync(int id)
        {
            var cls = await _context.ExtraFee
                .Include(c => c.FeeType)
                .FirstOrDefaultAsync(c => c.ExtraFeeId == id);

            if (cls is null)
            {
                return "ExtraFee not found.";
            }

            // Safe to delete the ExtraFee
            _context.ExtraFee.Remove(cls);
            await _context.SaveChangesAsync();

            return "ExtraFee deleted successfully.";
        }


        public async Task<List<ExtraFee>> GetAllAsync(int FeeTypeId)
        {

            return await _context.ExtraFee

                                .Include(c => c.FeeType!)
                                .Where(c => c.FeeTypeId == FeeTypeId)
                                .ToListAsync();

        }

        public async Task<ExtraFee?> GetExtraFeeByIdAsync(int id)
        {
            var cls = await _context.ExtraFee.FirstOrDefaultAsync(c => c.ExtraFeeId == id);

            if (cls == null) return null;

            return cls;

        }

        public async Task<ExtraFee?> UpdateExtraFeeAsync(int id, ExtraFee _ExtraFee)
        {
            FeeType? school = await _context.FeeType.FindAsync(_ExtraFee.FeeTypeId);
            if (school == null) throw new KeyNotFoundException("FeeType Not found");
            var cls = await _context.ExtraFee.FirstOrDefaultAsync(c => c.ExtraFeeId == id);
            if (cls is null) return null;
            // Check if a ExtraFee with the new name already exists and is not the current ExtraFee
            var existingExtraFee = await _context.ExtraFee
                .AnyAsync(c => c.FeeName == _ExtraFee.FeeName && c.ExtraFeeId != id);

            // If such a ExtraFee exists, throw an exception
            if (existingExtraFee)
            {
                throw new KeyNotFoundException("A ExtraFee with this Name already exists.");
            }
            cls.FeeName = _ExtraFee.FeeName;
            cls.FeeAmount = _ExtraFee.FeeAmount;
            cls.Description = _ExtraFee.Description;
            cls.FeeTypeId = _ExtraFee.FeeTypeId;


            await _context.SaveChangesAsync();

            return cls;

        }
    }
}
