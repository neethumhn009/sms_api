using Microsoft.EntityFrameworkCore;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.ModelDTO.FeeAdjustTypeDTO;
using SMSystem.Entity.Models.FeeManagementModels;
using SMSystem.Entity.Models.Shared;
using SMSystem.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using StudentFeeAdjustmentType = SMSystem.Entity.Models.FeeManagementModels.StudentFeeAdjustmentType;

namespace SMSystem.Services.Repository
{
    public class FeeAdjustmentTypeRepository : IFeeAdjustmentTypeRepository
    {
        private readonly ApplicationDbContext _context;

        public FeeAdjustmentTypeRepository(ApplicationDbContext context)
        {
            _context = context;
        }



        public async Task<IEnumerable<StudentFeeAdjustmentType>> GetAllAsync(FeeAdjustmentTypeFilterDto filter)
        {
            var query = _context.FeeAdjustmentTypeSet
                .Where(f => !f.IsDeleted) 
                .AsQueryable();

            if (filter.Id.HasValue)
                query = query.Where(f => f.Id == filter.Id.Value);

            if (filter.Type.HasValue)
                query = query.Where(f => f.FeeAdjustType == filter.Type.Value);

            if (filter.IsActive.HasValue)
                query = query.Where(f => f.IsActive == filter.IsActive.Value);

            return await query.ToListAsync();
        }



        public async Task<StudentFeeAdjustmentType> AddAsync(StudentFeeAdjustmentType entity)
        {
            _context.FeeAdjustmentTypeSet.Add(entity);
            await _context.SaveChangesAsync();
            return entity;
        }


        public async Task<bool> DeleteAsync(int id)
        {
            var entity = await _context.FeeAdjustmentTypeSet
                .Where(fd => fd.Id == id && !fd.IsDeleted)
                .FirstOrDefaultAsync();

            if (entity == null) return false;

            entity.IsDeleted = true;
            entity.DeletedDate = DateTime.UtcNow;

            _context.FeeAdjustmentTypeSet.Update(entity);
            await _context.SaveChangesAsync();

            return true;
        }


    }
}
