using Microsoft.EntityFrameworkCore;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.Models;
using SMSystem.Services.Interfaces;

namespace SMSystem.Services.Repository
{
    public class ExtraCurricularRespository : IExtraCurricular
    {
        private ApplicationDbContext _context;
        public ExtraCurricularRespository(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<ExtraCurricular> CreateExtraCurricular(ExtraCurricular extraCurricular)
        {
            await _context.ExtraCurriculars.AddAsync(extraCurricular);
            await _context.SaveChangesAsync();
            return extraCurricular;
        }

        public async Task<ExtraCurricular?> DeleteExtraCurricularByIdAsync(int Id)
        {
            var Ecurricular = await _context.ExtraCurriculars.FirstOrDefaultAsync(e => e.Id == Id);

            if (Ecurricular == null) return null;

            _context.Remove(Ecurricular);
            await _context.SaveChangesAsync();
            return Ecurricular;
        }

        public async Task<List<ExtraCurricular>> GetAllAsync(int schoolId)
        {
            return await _context.ExtraCurriculars.Where(e => e.schoolId == schoolId).ToListAsync();
        }

        public async Task<ExtraCurricular?> GetExtraCurricularByIdAsync(int Id)
        {
            var Ecurricular = await _context.ExtraCurriculars.FirstOrDefaultAsync(e => e.Id == Id);
            Console.WriteLine($"Data: {Ecurricular}");
            if (Ecurricular == null) return null;

            return Ecurricular;
        }

        public async Task<ExtraCurricular?> UpdateExtraCurricularAsync(int Id, ExtraCurricular extraCurricular)
        {
            var Ecurricular = await _context.ExtraCurriculars.FirstOrDefaultAsync(e => e.Id == Id);

            if (Ecurricular == null) return null;
            Ecurricular.Name = extraCurricular.Name;
            Ecurricular.schoolId = extraCurricular.schoolId;

            await _context.SaveChangesAsync();

            return Ecurricular;
        }
    }
}
