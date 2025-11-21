using Microsoft.EntityFrameworkCore;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.Models;
using SMSystem.Services.Interfaces;

namespace SMSystem.Services.Repository
{
    public class SkillRepository : ISkill
    {
        private readonly ApplicationDbContext _context;
        public SkillRepository(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<Skill> CreateSkillAsync(Skill skill)
        {
            var school = await _context.Schools.FirstOrDefaultAsync(s => s.Id == skill.SchoolId);
            if (school == null) return null;
            
            await _context.Skills.AddAsync(skill);
            await _context.SaveChangesAsync();
            return skill;
        }

        public async Task<Skill?> DeleteSkillAsync(int Id)
        {
            var skill = await _context.Skills.FirstOrDefaultAsync(s => s.Id == Id);
            if (skill is null) return null;

            _context.Skills.Remove(skill);
            await _context.SaveChangesAsync();
            return skill;
        }

        public async Task<List<Skill>> GetAllAsync(int schoolId)
        {
            return await _context.Skills.Where(s => s.SchoolId == schoolId).ToListAsync();
        }

        public async Task<Skill?> GetSkillByIdAsync(int Id)
        {
            var skill = await _context.Skills.FirstOrDefaultAsync(s => s.Id == Id);
            if (skill is null) return null;
            return skill;

        }

        public async Task<Skill?> UpdateSkillAsync(int Id, Skill skill)
        {
            var dbskill = await _context.Skills.FirstOrDefaultAsync(s => s.Id == Id);
            if (dbskill is null) return null;

            dbskill.Name = skill.Name;

            await _context.SaveChangesAsync();
            return dbskill;
        }
    }
}
