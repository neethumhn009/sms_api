using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.ModelDTO.FeeCategoryDTO;
using SMSystem.Entity.Models.FeeManagementModels;
using SMSystem.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Repository
{
    public class FeeCategoryRepository : IFeeCategoryRepository
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<FeeCategoryRepository> _logger; 

        public FeeCategoryRepository(ApplicationDbContext context,
            ILogger<FeeCategoryRepository> logger)

        {
            _context = context;
            _logger = logger;
        }

        public async Task<FeeCategory> AddAsync(FeeCategory entity)
        {
            _context.FeeCategorySet.Add(entity);
            await _context.SaveChangesAsync();
            _logger.LogInformation("FeeCategory created with Id {Id}", entity.Id);

            return entity;
        }

        public async Task<List<FeeCategory>> GetAllAsync(
            int schoolId,
            FeeCategoryFilter filter = null)
        {
            var query = _context.FeeCategorySet
                .Include(c => c.School)
                .Where(c => c.SchoolId == schoolId && !c.IsDeleted)
                .AsQueryable();

            if (filter.Id.HasValue)
            {
                query = query.Where(x => x.Id == filter.Id.Value);
            }

            if (filter.Optional.HasValue)
            {
                query = query.Where(x => x.Optional == filter.Optional.Value);
            }

            if (filter.FeeCategoryType.HasValue)
            {
                query = query.Where(x => x.CategoryType == filter.FeeCategoryType.Value);
            }

            if (!string.IsNullOrWhiteSpace(filter.CategoryName))
            {
                query = query.Where(x => x.CategoryName.Contains(filter.CategoryName));
            }

            if (filter.IsActive.HasValue)
            {
                query = query.Where(x => x.IsActive == filter.IsActive.Value);
            }

            var list = await query.AsNoTracking().ToListAsync();

            _logger.LogInformation("Fetched {Count} FeeCategories for SchoolId {Id}", list.Count, schoolId);
            return list;
        }

        public async Task<FeeCategory> GetByIdAsync(int id)
        {
            return await _context.FeeCategorySet
                .Include(c => c.School)
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.Id == id && !c.IsDeleted);       
        }


        public async Task<FeeCategory> UpdateAsync(FeeCategory updatedEntity)
        {
            var existing = await _context.FeeCategorySet
                .FirstOrDefaultAsync(c => c.Id == updatedEntity.Id && !c.IsDeleted);

            if (existing == null)
            {
                _logger.LogWarning("FeeCategory not found for update Id {Id}", updatedEntity.Id);
                return null;
            }

            // Update main category fields
            existing.CategoryName = updatedEntity.CategoryName;
            existing.CategoryType = updatedEntity.CategoryType;
            existing.Description = updatedEntity.Description;
            existing.SchoolId = updatedEntity.SchoolId;
            existing.IsActive = updatedEntity.IsActive;
            existing.Optional = updatedEntity.Optional;
            await _context.SaveChangesAsync();
            _logger.LogInformation("FeeCategory updated Id {Id}", existing.Id);

            return existing;
        }



        public async Task<bool> DeleteAsync(int id)
        {
            var existing = await _context.FeeCategorySet
                .FirstOrDefaultAsync(c => c.Id == id && !c.IsDeleted);

            if (existing == null)
            {
                _logger.LogWarning("FeeCategory not found for delete Id {Id}", id);
                return false;
            }

            existing.IsDeleted = true;
            existing.DeletedDate = DateTime.UtcNow;

            
            _context.FeeCategorySet.Update(existing);
            await _context.SaveChangesAsync();
            _logger.LogInformation("FeeCategory soft-deleted Id {Id}", id);

            return true;
        }

        public async Task<bool> ExistsByNameWithYearAsync(string categoryName, int schoolId)
        {
            var normalized = categoryName.Trim().ToLower();

            return await _context.FeeCategorySet
                .Where(c =>
                    !c.IsDeleted &&
                    c.SchoolId == schoolId)  
                .AnyAsync(c =>
                    c.CategoryName.Trim().ToLower() == normalized);
        }


        public Task<bool> ExistsByNameAsync(string categoryName, int schoolId, int excludeId = 0)
        {
            var normalizedName = categoryName.Trim().ToLower();

            return _context.FeeCategorySet
                .Where(c =>
                    !c.IsDeleted &&
                    c.SchoolId == schoolId &&   
                    c.Id != excludeId)
                .AnyAsync(c =>
                    c.CategoryName.Trim().ToLower() == normalizedName);
        }


    }
}
