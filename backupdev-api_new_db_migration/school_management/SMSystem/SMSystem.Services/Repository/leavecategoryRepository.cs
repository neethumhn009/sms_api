using Microsoft.EntityFrameworkCore;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.Models;
using SMSystem.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Repository
{
    public class leavecategoryRepository:leavecategoryInterface
    {
        private readonly ApplicationDbContext _context;

        // Constructor
        public leavecategoryRepository(ApplicationDbContext context)
        {
            _context = context;
        }


        public async Task<LeaveCategory> CreateleavecategoryAsync(LeaveCategory _category)
        {
        
            await _context.categories.AddAsync(_category);
            await _context.SaveChangesAsync();
            return _category;
        }

        public async Task<LeaveCategory?> DeleteleavecategoryAsync(int id)
        {
            var cat = await _context.categories.FirstOrDefaultAsync(c => c.categoryId == id);
            if (cat is null) return null;

            _context.categories.Remove(cat);
            await _context.SaveChangesAsync();
            return cat;

        }

        public async Task<List<LeaveCategory>> GetAllAsync()
        {

            return await _context.categories.ToListAsync();

        }

        public async Task<LeaveCategory?> GetleavecategoryByIdAsync(int id)
        {
            var cat = await _context.categories.FirstOrDefaultAsync(c => c.categoryId == id);

            if (cat == null) return null;

            return cat;

        }

        public async Task<LeaveCategory?> UpdateleavecategoryAsync(int id, LeaveCategory _leavecategory)
        {
            var cat = await _context.categories.FirstOrDefaultAsync(c => c.categoryId == id);
            if (cat is null) return null;
            cat.name = _leavecategory.name;

            await _context.SaveChangesAsync();

            return cat;

        }

    }
}
