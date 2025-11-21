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
    public class Examcategoryrepository:ExamcategoryInterface
    {
        private readonly ApplicationDbContext _context;

        // Constructor
        public Examcategoryrepository(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<ExamCategory> CreateCategoryAsync(ExamCategory _category)
        {
            School? school = await _context.Schools.FindAsync(_category.SchoolId);
            if (school == null) throw new KeyNotFoundException("School Not found");

            // Check if the category with the same name already exists for the same school
            var categoryExists = await _context.examCategories
                .AnyAsync(c => c.Examcategory == _category.Examcategory && c.SchoolId == _category.SchoolId);


            if (categoryExists)
            {
                // Throw a KeyNotFoundException with a custom message
                throw new KeyNotFoundException($"examcategory already exists for this school.");
            }

            await _context.examCategories.AddAsync(_category);
            await _context.SaveChangesAsync();
            return _category;
        }
        public async Task<ExamCategory?> GetCategoryByIdAsync(int id)
        {
            var catgories = await _context.examCategories.FirstOrDefaultAsync(c => c.Id == id);

            if (catgories == null) return null;

            return catgories;

        }

        public async Task<List<ExamCategory>> GetAllAsync(int schoolId)
        {

            return await _context.examCategories.Where(c => c.SchoolId == schoolId).ToListAsync();

        }
        public async Task<ExamCategory?> UpdateexamcategoryAsync(int id, ExamCategory _category)
        {
            School? school = await _context.Schools.FindAsync(_category.SchoolId);
            if (school == null) throw new KeyNotFoundException("School Not found");
            var cat = await _context.examCategories
    .Include(c => c.school)

    .FirstOrDefaultAsync(c => c.Id == id);

            if (cat is null) return null;
            // Check if a class with the new name already exists and is not the current class
            var categoryExists = await _context.examCategories
               .AnyAsync(c => c.Examcategory == _category.Examcategory );


            // If such a class exists, throw an exception
            if (categoryExists)
            {
                throw new KeyNotFoundException("A examcategory with this name already exists.");
            }


            await _context.SaveChangesAsync();

            return cat;

        }
        public async Task<ExamCategory?> DeleteCategoryAsync(int id)
        {
            var cat = await _context.examCategories.FirstOrDefaultAsync(c => c.Id == id);
            if (cat is null) return null;

            _context.examCategories.Remove(cat);
            await _context.SaveChangesAsync();
            return cat;

        }


    }
}
