using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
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
    public class StoreCategoryRepository : IStoreCategoryInterface
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<StoreCategoryRepository> _logger;

        public StoreCategoryRepository(ApplicationDbContext context, ILogger<StoreCategoryRepository> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<IEnumerable<StoreCategory>> GetAllCategoriesAsync()
        {
            return await _context.StoreCategories
                .Include(c => c.Products)
                .Where(c => c.IsActive)
                .ToListAsync();
        }

        public async Task<StoreCategory?> GetCategoryByIdAsync(int id)
        {
            return await _context.StoreCategories
                .Include(c => c.Products)
                .FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task<StoreCategory?> GetCategoryByNameAsync(string name)
        {
            return await _context.StoreCategories
                .Include(c => c.Products)
                .FirstOrDefaultAsync(c => c.Name.ToLower() == name.ToLower());
        }

        public async Task<StoreCategory> CreateCategoryAsync(StoreCategory category)
        {
            _context.StoreCategories.Add(category);
            await _context.SaveChangesAsync();
            _logger.LogInformation("Category created with ID {CategoryId}", category.Id);
            return category;
        }

        public async Task<StoreCategory?> UpdateCategoryAsync(int id, StoreCategory category)
        {
            var existing = await _context.StoreCategories.FindAsync(id);
            if (existing == null)
            {
                _logger.LogWarning("Category with ID {CategoryId} not found for update", id);
                return null;
            }

            _context.Entry(existing).CurrentValues.SetValues(category);
            await _context.SaveChangesAsync();
            _logger.LogInformation("Category with ID {CategoryId} updated", id);
            return existing;
        }

        public async Task<bool> DeleteCategoryAsync(int id)
        {
            var category = await _context.StoreCategories.FindAsync(id);
            if (category == null)
            {
                _logger.LogWarning("Category with ID {CategoryId} not found for deletion", id);
                return false;
            }

            _context.StoreCategories.Remove(category);
            await _context.SaveChangesAsync();
            _logger.LogInformation("Category with ID {CategoryId} deleted", id);
            return true;
        }

        public async Task<bool> CategoryExistsAsync(int id)
        {
            return await _context.StoreCategories.AnyAsync(c => c.Id == id);
        }

        public async Task<int> GetProductCountByCategoryAsync(int categoryId)
        {
            return await _context.StoreProducts.CountAsync(p => p.CategoryId == categoryId);
        }

        public async Task<IEnumerable<StoreCategory>> GetCategoriesWithProductsAsync()
        {
            return await _context.StoreCategories
                .Include(c => c.Products)
                .Where(c => c.Products.Any())
                .ToListAsync();
        }

    }
}

