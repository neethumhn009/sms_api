using Microsoft.EntityFrameworkCore;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.ModelDTO.ExpenseCategoryDTO;
using SMSystem.Entity.Models;
using SMSystem.Entity.Models.FeeManagementModels;
using SMSystem.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Repository
{
    public class ExpenseCategoryRepository : IExpenseCategoryRepository
    {
        private readonly ApplicationDbContext _context;

        public ExpenseCategoryRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<ExpenseCategory> AddAsync(ExpenseCategory entity)
        {
            _context.ExpenseCategorySet.Add(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task<List<ExpenseCategory>> GetAllAsync(
        int schoolId,                     
        ExpenseCategoryFilter filter = null)  
        {
            var query = _context.ExpenseCategorySet
                .Include(c => c.AcademicYear)
                .Where(c => !c.IsDeleted && c.SchoolId == schoolId) 
                .AsQueryable();

            if (filter != null)
            {
                if (filter.Id.HasValue)
                    query = query.Where(x => x.Id == filter.Id.Value);

                if (filter.AcademicYearId.HasValue)
                    query = query.Where(x => x.AcademicYearId == filter.AcademicYearId.Value);

                if (!string.IsNullOrWhiteSpace(filter.CategoryName))
                    query = query.Where(x => x.CategoryName.Contains(filter.CategoryName));

                if (filter.IsActive.HasValue)
                    query = query.Where(x => x.IsActive == filter.IsActive.Value);
            }

            return await query.AsNoTracking().ToListAsync();
        }

        public async Task<ExpenseCategory> UpdateAsync(ExpenseCategory entity)
        {
            _context.ExpenseCategorySet.Update(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var existing = await _context.ExpenseCategorySet
            .FirstOrDefaultAsync(c => c.Id == id && !c.IsDeleted); 
            if (existing == null)
                return false;

            // Soft delete
            existing.IsDeleted = true;
            _context.ExpenseCategorySet.Update(existing);
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> ExistsByNameWithYearAsync(string categoryName, int academicYearId)
        {
            var normalizedName = categoryName.Trim().ToLower();
            return await _context.ExpenseCategorySet
                .Where(c => !c.IsDeleted && c.AcademicYearId == academicYearId)
                .AnyAsync(c => c.CategoryName.Trim().ToLower() == normalizedName);
        }

        public async Task<ExpenseCategory> GetByIdAsync(int id)
        {
            return await _context.ExpenseCategorySet
                .Include(c => c.AcademicYear)
                .Where(c => !c.IsDeleted)
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<bool> ExistsByNameAsync(string categoryName, int academicYearId, int excludeId = 0)
        {
            var normalizedName = categoryName.Trim().ToLower();
            return await _context.ExpenseCategorySet
                .Where(c => !c.IsDeleted &&
                            c.AcademicYearId == academicYearId &&
                            c.Id != excludeId)
                .AnyAsync(c => c.CategoryName.Trim().ToLower() == normalizedName);
        }

    }
}
