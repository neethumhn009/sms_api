using Microsoft.EntityFrameworkCore;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.ModelDTO.FeeAdjustmentRuleDTO;
using SMSystem.Entity.Models.FeeManagementModels;
using SMSystem.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Repository
{
    public class FeeAdjustmentRuleRepository : IFeeAdjustmentRuleRepository
    {
        private readonly ApplicationDbContext _context;

        public FeeAdjustmentRuleRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<StudentFeeAdjustmentRule?> GetByIdAsync(int id)
        {
            return await _context.FeeAdjustmentRuleSet
            .Include(fa => fa.School)
            .Include(fa => fa.AcademicYear)
            .Include(fa => fa.FeeAdjustmentType)
                .Where(f => !f.IsDeleted && f.Id == id)
                .FirstOrDefaultAsync();
        }

        public async Task<IEnumerable<StudentFeeAdjustmentRule>> GetAllAsync(FeeAdjustmentRuleFilterDto filter)
        {
            var query = _context.FeeAdjustmentRuleSet
                .Include(fa => fa.School)
                .Include(fa => fa.AcademicYear)
                .Include(fa => fa.FeeAdjustmentType)
                .Where(f => !f.IsDeleted)
                .AsQueryable();

            // Required filters
            query = query.Where(f => f.SchoolId == filter.SchoolId && f.AcademicYearId == filter.AcademicYearId);

            // Optional filters
            if (filter.Id.HasValue)
                query = query.Where(f => f.Id == filter.Id.Value);

            if (filter.Mode.HasValue)
                query = query.Where(f => f.Mode == filter.Mode.Value);

            if (filter.IsActive.HasValue)
                query = query.Where(f => f.IsActive == filter.IsActive.Value);


            if (filter.AdjustmentTypeId.HasValue)
                query = query.Where(f => f.FeeAdjustmentTypeId == filter.AdjustmentTypeId.Value);

            return await query.ToListAsync();
        }


        public async Task<StudentFeeAdjustmentRule> AddAsync(StudentFeeAdjustmentRule entity)
        {
            _context.FeeAdjustmentRuleSet.Add(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task<StudentFeeAdjustmentRule> UpdateAsync(StudentFeeAdjustmentRule entity)
        {
            _context.FeeAdjustmentRuleSet.Update(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var entity = await _context.FeeAdjustmentRuleSet
                .Where(f => !f.IsDeleted && f.Id == id)
                .FirstOrDefaultAsync();

            if (entity == null) return false;

            entity.IsDeleted = true;
            entity.DeletedDate = DateTime.UtcNow;

            _context.FeeAdjustmentRuleSet.Update(entity);
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<IEnumerable<StudentFeeAdjustmentRule>> GetByAcademicYearAndIdsAsync(int academicYearId, List<int> ruleIds)
        {
            return await _context.FeeAdjustmentRuleSet
                .Where(r => r.AcademicYearId == academicYearId && ruleIds.Contains(r.Id))
                .ToListAsync();
        }

        public async Task AddRangeAsync(IEnumerable<StudentFeeAdjustmentRule> entities)
        {
            await _context.FeeAdjustmentRuleSet.AddRangeAsync(entities);
            await _context.SaveChangesAsync();
        }
    }
}
