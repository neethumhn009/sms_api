using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.Models;
using Microsoft.EntityFrameworkCore;
using SMSystem.Services.Interfaces;

namespace SMSystem.Services.Repository
{
    public class TimeSlotRepository:TimeSlotInterface
    {
        private readonly ApplicationDbContext _context;

        // Constructor
        public TimeSlotRepository(ApplicationDbContext context)
        {
            _context = context;
        }



        public async Task<TimeSlot> CreateTimeSlotAsync(TimeSlot timeSlot)
        {
            School? school = await _context.Schools.FindAsync(timeSlot.SchoolId);
            if (school == null) throw new KeyNotFoundException("School Not Found");

            // Check if provided ClassIds exist
            var classIds = timeSlot.TimeSlotClasses.Select(tc => tc.ClassId).ToList();
            var classes = await _context.Classes.Where(c => classIds.Contains(c.ClassId)).ToListAsync();

            if (classes.Count != classIds.Count)
                throw new KeyNotFoundException("One or more ClassIds are invalid");

            // Add TimeSlot
            await _context.TimeSlot.AddAsync(timeSlot);
            await _context.SaveChangesAsync();
            return timeSlot;
        }


        public async Task<string?> DeleteTimeSlotAsync(int id)
        {
            var cls = await _context.TimeSlot
                .Include(c => c.School)
                .FirstOrDefaultAsync(c => c.TimeSlotId == id);

            if (cls is null)
            {
                return "TimeSlot not found.";
            }

            // Safe to delete the TimeSlot
            _context.TimeSlot.Remove(cls);
            await _context.SaveChangesAsync();

            return "TimeSlot deleted successfully.";
        }


        public async Task<List<TimeSlot>> GetAllAsync(int schoolId)
        {

            return await _context.TimeSlot

                                .Include(c => c.School!)
                                .Include(c => c.TimeSlotClasses!)
                                .Where(c => c.SchoolId == schoolId)
                                .ToListAsync();

        }

        public async Task<TimeSlot?> GetTimeSlotByIdAsync(int id)
        {
            var cls = await _context.TimeSlot
                .Include(c => c.TimeSlotClasses!)
                .FirstOrDefaultAsync(c => c.TimeSlotId == id);

            if (cls == null) return null;

            return cls;

        }

        public async Task<TimeSlot?> UpdateTimeSlotAsync(int id, TimeSlot _TimeSlot)
        {
            School? school = await _context.Schools.FindAsync(_TimeSlot.SchoolId);
            if (school == null) throw new KeyNotFoundException("School Not found");
            var cls = await _context.TimeSlot.FirstOrDefaultAsync(c => c.TimeSlotId == id);
            if (cls is null) return null;
            // Check if a TimeSlot with the new name already exists and is not the current TimeSlot
            cls.PeriodName = _TimeSlot.PeriodName;
            cls.TimeFrom = _TimeSlot.TimeFrom;
            cls.SchoolId = _TimeSlot.SchoolId;
            cls.TimeTo = _TimeSlot.TimeTo;
            cls.Description = _TimeSlot.Description;
            cls.AcademicyearId = _TimeSlot.AcademicyearId;

            await _context.SaveChangesAsync();

            return cls;

        }
    }
}
