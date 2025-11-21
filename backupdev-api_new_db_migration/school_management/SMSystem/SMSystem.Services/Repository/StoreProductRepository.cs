using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.Extensions.Logging;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.ModelDTO.StoreProductDTO;
using SMSystem.Entity.Models;
using SMSystem.Entity.Models.Shared;
using SMSystem.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Repository
{
    public class StoreProductRepository : IStoreProductInterface
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<StoreProductRepository> _logger;

        public StoreProductRepository(ApplicationDbContext context,
            ILogger<StoreProductRepository> logger)
        {
            _context = context;
            _logger = logger;
        }



        public async Task<IEnumerable<StoreProduct>> GetAllProductsAsync()
        {
            var products = await _context.StoreProducts
                .Include(p => p.Category)
                .OrderByDescending(p => p.CreatedAt)
                .ToListAsync();
            _logger.LogInformation("{Count} products fetched.", products.Count);
            return products;
        }

        public async Task<StoreProduct?> GetProductByIdAsync(int id)
        {
            var product = await _context.StoreProducts
                .Include(p => p.Category)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (product == null)
                _logger.LogWarning("Product with ID {ProductId} not found.", id);
            return product;
        }

        /*public async Task<IEnumerable<StoreProduct>> GetProductsByCategoryAsync(int categoryId)
        {
            return await _context.StoreProducts
                .Include(p => p.Category)
                .Where(p => p.CategoryId == categoryId && p.IsActive)
                .ToListAsync();
        }*/

        public async Task<IEnumerable<StoreProduct>> GetProductsByCategoryAsync(int categoryId, ProductFilterDto filter)
        {
            var query = _context.StoreProducts
                .Include(p => p.Category)
                .Where(p => p.CategoryId == categoryId && p.IsActive)
                .AsQueryable();

            if (!string.IsNullOrEmpty(filter.Size))
                query = query.Where(p => p.Size == filter.Size);

            if (filter.Gender.HasValue)
                query = query.Where(p => p.Gender == filter.Gender.Value);

            if (!string.IsNullOrEmpty(filter.Color))
                query = query.Where(p => p.Color == filter.Color);

            if (!string.IsNullOrEmpty(filter.Material))
                query = query.Where(p => p.Material == filter.Material);

            if (filter.MinPrice.HasValue)
                query = query.Where(p => p.Price >= filter.MinPrice.Value);

            if (filter.MaxPrice.HasValue)
                query = query.Where(p => p.Price <= filter.MaxPrice.Value);

            query = filter.SortBy switch
            {
                "popularity" => query.OrderByDescending(p => p.SalesCount),
                "priceAsc" => query.OrderBy(p => p.Price),
                "priceDesc" => query.OrderByDescending(p => p.Price),
                "newest" => query.OrderByDescending(p => p.CreatedAt),
                _ => query.OrderBy(p => p.Name) // default fallback
            };

            return await query.ToListAsync();
        }



        public async Task<IEnumerable<StoreProduct>> GetTrendingProductsAsync()
        {
            return await _context.StoreProducts
                .Include(p => p.Category)
                .Where(p => p.IsTrending && p.IsActive)
                .OrderByDescending(p => p.CreatedAt)
                .ToListAsync();
        }

        public async Task<IEnumerable<StoreProduct>> SearchProductsAsync(string searchTerm)
        {

            return await _context.StoreProducts
                .Include(p => p.Category)
                .Where(p =>
                    p.IsActive &&
                    (p.Name.Contains(searchTerm) ||
                     (p.Description != null && p.Description.Contains(searchTerm))))
                .ToListAsync();
        }

        public async Task<StoreProduct> CreateProductAsync(StoreProduct product)
        {
            _context.StoreProducts.Add(product);
            await _context.SaveChangesAsync();
            _logger.LogInformation("Product created with ID {ProductId}.", product.Id);
            return product;
        }

        public async Task<StoreProduct?> UpdateProductAsync(int id, StoreProduct updatedProduct)
        {

            var existing = await _context.StoreProducts.FindAsync(id);
            if (existing == null)
            {
                _logger.LogWarning("Product with ID {ProductId} not found for update.", id);
                return null;
            }

            _context.Entry(existing).CurrentValues.SetValues(updatedProduct);
            await _context.SaveChangesAsync();
            return existing;
        }

        public async Task<bool> DeleteProductAsync(int id)
        {
  
            var product = await _context.StoreProducts.FindAsync(id);
            if (product == null)
            {
                _logger.LogWarning("Product with ID {ProductId} not found for deletion.", id);
                return false;
            }

            _context.StoreProducts.Remove(product);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}

