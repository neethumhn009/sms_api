using Microsoft.EntityFrameworkCore;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.Models;
using SMSystem.Services.Interfaces;

namespace SMSystem.Services.Repository
{
    public class SportsRepository : ISports
    {
        private readonly ApplicationDbContext _context;
        public SportsRepository(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<Sport> CreateSportAsync(Sport sport)
        {
            var school = await _context.Schools.FirstOrDefaultAsync(s => s.Id == sport.SchoolId);
            if (school == null) return null;

            await _context.Sports.AddAsync(sport);
            await _context.SaveChangesAsync();
            return sport;
        }

        public async Task<Sport?> DeleteSportAsync(int Id)
        {
            var sport = await _context.Sports.FirstOrDefaultAsync(s => s.Id == Id);
            if (sport is null) return null;

            _context.Sports.Remove(sport);
            await _context.SaveChangesAsync();
            return sport;
        }

        public async Task<IEnumerable<Sport>> GetAllSportsAsync(int schoolId)
        {
            return await _context.Sports.Where(s => s.SchoolId == schoolId).ToListAsync();
        }

        public async Task<Sport?> GetSportByIdAsync(int Id)
        {
            var sport = await _context.Sports.FirstOrDefaultAsync(s => s.Id == Id);
            if (sport is null) return null;
            return sport;
        }

        public async Task<Sport?> UpdateSportAsync(int Id, Sport sport)
        {
            var dbSport = await _context.Sports.FirstOrDefaultAsync(s => s.Id == Id);
            if (dbSport is null) return null;

            dbSport.Name = sport.Name;

            await _context.SaveChangesAsync();

            return dbSport;

        }
    }
}
