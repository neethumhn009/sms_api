using Microsoft.EntityFrameworkCore;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.ModelDTO.StudentFeeFineDTO;
using SMSystem.Entity.Models.FeeManagementModels;
using SMSystem.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Repository
{
    public class StudentFeeFineRepository : IStudentFeeFineRepository
    {
        private readonly ApplicationDbContext _context;

        public StudentFeeFineRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<StudentFeeFine> AddAsync(StudentFeeFine entity)
        {
            _context.StudentFeeFineSet.Add(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task<IEnumerable<StudentFeeFine>> GetAllAsync(StudentFeeFineFilterDto filter)
        {
            var query = _context.StudentFeeFineSet
                .Include(sf => sf.AcademicYear)
                .Include(sf => sf.School)
                .Where(x => !x.IsDeleted)
                .AsQueryable();

            // Required filters
            query = query.Where(x => x.SchoolId == filter.SchoolId && x.AcademicYearId == filter.AcademicYearId);

            // Optional filters
            if (filter.Id.HasValue)
                query = query.Where(x => x.Id == filter.Id.Value);

            if (filter.Mode.HasValue)
                query = query.Where(x => x.Mode == filter.Mode.Value);

            if (filter.IsActive.HasValue)
                query = query.Where(x => x.IsActive == filter.IsActive.Value);

            return await query.ToListAsync();
        }



        public async Task<StudentFeeFine?> GetByIdAsync(int id)
        {
            return await _context.StudentFeeFineSet
                .Include(sf => sf.AcademicYear)
                .Include(sf => sf.School)
                .FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted);
        }

        public async Task<bool> UpdateAsync(StudentFeeFine entity)
        {
            _context.StudentFeeFineSet.Update(entity);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var entity = await _context.StudentFeeFineSet.FindAsync(id);
            if (entity == null) return false;

            entity.IsDeleted = true;
            entity.DeletedDate = DateTime.UtcNow;

            _context.StudentFeeFineSet.Update(entity);
            await _context.SaveChangesAsync();
            return true;
        }
        public async Task<IEnumerable<StudentFeeFine>> GetByAcademicYearAndIdsAsync(int academicYearId, List<int> fineIds)
        {
            return await _context.StudentFeeFineSet
                .Where(f => f.AcademicYearId == academicYearId && fineIds.Contains(f.Id))
                .ToListAsync();
        }

        public async Task AddRangeAsync(IEnumerable<StudentFeeFine> entities)
        {
            await _context.StudentFeeFineSet.AddRangeAsync(entities);
            await _context.SaveChangesAsync();
        }
    }
}
