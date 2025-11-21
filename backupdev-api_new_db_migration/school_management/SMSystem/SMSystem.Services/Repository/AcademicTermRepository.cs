using Humanizer;
using Microsoft.EntityFrameworkCore;
using Razorpay.Api;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.Models.FeeManagementModels;
using SMSystem.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Repository
{
    public class AcademicTermRepository : IAcademicTermRepository
    {
        private readonly ApplicationDbContext _context;

        public AcademicTermRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<AcademicTerm> AddAsync(AcademicTerm entity)
        {

            entity.DueDate = entity.EndDate.AddDays(entity.DueDay);
            entity.OverDueDate = entity.DueDate.AddDays(entity.GracePeriod);
            
            _context.AcademicTermSet.Add(entity);
            await _context.SaveChangesAsync();

            entity.AcademicYear = await _context.AcademicYear
            .FirstOrDefaultAsync(y => y.AcademicYearId == entity.AcademicYearId);

            entity.School = await _context.Schools
            .FirstOrDefaultAsync(y => y.Id == entity.SchoolId);

            return entity;
        }

        public async Task<AcademicTerm> UpdateAsync(AcademicTerm updatedEntity)
        {
            // Get the existing AcademicTerm including related entities
            var existing = await _context.AcademicTermSet
                .Include(at => at.AcademicYear)
                .Include(at => at.School)
                .FirstOrDefaultAsync(at => at.Id == updatedEntity.Id && !at.IsDeleted);

            if (existing == null)
                return null;

            // Update scalar properties
            existing.AcademicYearId = updatedEntity.AcademicYearId;
            existing.TermName = updatedEntity.TermName;
            existing.StartDate = updatedEntity.StartDate;
            existing.EndDate = updatedEntity.EndDate;
            existing.DueDay = updatedEntity.DueDay;
            existing.GracePeriod = updatedEntity.GracePeriod;
            existing.DueDate = updatedEntity.EndDate.AddDays(updatedEntity.DueDay);
            existing.OverDueDate = updatedEntity.DueDate.AddDays(updatedEntity.GracePeriod);
            await _context.SaveChangesAsync();

            // Reload AcademicYear for mapping purposes
            existing.AcademicYear = await _context.AcademicYear
                .FirstOrDefaultAsync(y => y.AcademicYearId == existing.AcademicYearId);

            existing.School = await _context.Schools
                .FirstOrDefaultAsync(y => y.Id == existing.SchoolId);

            return existing;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            // Fetch the AcademicTerm with its Terms
            var existing = await _context.AcademicTermSet
                .FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted);

            if (existing == null)
                return false;

            // Soft delete the AcademicTerm
            existing.IsDeleted = true;
            existing.DeletedDate = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return true;
        }


        


        public async Task<AcademicTerm> GetByIdAsync(int id)
        {
            return await _context.AcademicTermSet
                .Include(at => at.AcademicYear)
                .Include(at => at.School)
                .FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted);
        }

        public async Task<AcademicTerm> GetByAcademicYearIdAsync(int id)
        {
            return await _context.AcademicTermSet
                .Include(at => at.AcademicYear)
                .Include(at => at.School)
                .FirstOrDefaultAsync(x => x.AcademicYearId == id && !x.IsDeleted);
        }

        public async Task<List<AcademicTerm>> GetAllAsync(int schoolId, int academicYearId)
        {
            return await _context.AcademicTermSet
                .Include(at => at.AcademicYear)
                .Include(at => at.School)
                .Where(at => at.SchoolId == schoolId &&
                            at.AcademicYearId == academicYearId &&
                            !at.IsDeleted)
                .ToListAsync();
        }
        

        
        public async Task<bool> ExistsAsync(int schoolId, int academicYearId)
        {
            return await _context.AcademicTermSet
                .AnyAsync(x => !x.IsDeleted &&
                               x.SchoolId == schoolId &&
                               x.AcademicYearId == academicYearId);
        }

        public async Task<bool> ExistsAsync(int schoolId, int academicYearId, int? excludeId = null)
        {
            return await _context.AcademicTermSet
                .AnyAsync(x => !x.IsDeleted &&
                               x.SchoolId == schoolId &&
                               x.AcademicYearId == academicYearId &&
                               (excludeId == null || x.Id != excludeId));
        }

        public async Task<bool> ExistsByNameWithYearAsync(string termName, int schoolId, int academicYearId)
        {
            var normalized = termName.Trim().ToLower();

            return await _context.AcademicTermSet
                .Where(c =>
                    !c.IsDeleted &&
                    c.SchoolId == schoolId &&
                    c.AcademicYearId == academicYearId)
                .AnyAsync(c =>
                    c.TermName.Trim().ToLower() == normalized);
        }



        public Task<bool> ExistsByNameAsync(string termName, int schoolId, int academicYearId, int excludeId = 0)
        {
            var normalizedName = termName.Trim().ToLower();

            return _context.AcademicTermSet
                .Where(c =>
                    !c.IsDeleted &&
                    c.SchoolId == schoolId &&
                    c.AcademicYearId == academicYearId &&
                    c.Id != excludeId)
                .AnyAsync(c =>
                    c.TermName.Trim().ToLower() == normalizedName);
        }

        public async Task<bool> ExistsOverlappingTermAsync(int schoolId, int academicYearId, DateOnly startDate, DateOnly endDate)
        {
            return await _context.AcademicTermSet.AnyAsync(c =>
                !c.IsDeleted &&
                c.SchoolId == schoolId &&
                c.AcademicYearId == academicYearId &&
                (
                    (startDate <= c.EndDate && endDate >= c.StartDate)
                )
            );
        }
        public async Task<bool> HasTermsAsync(int academicYearId)
        {
            return await _context.AcademicTermSet.AnyAsync(t => t.AcademicYearId == academicYearId);
        }

    }
}
