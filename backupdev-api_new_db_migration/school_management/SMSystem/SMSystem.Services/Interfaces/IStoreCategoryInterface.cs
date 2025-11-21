using SMSystem.Entity.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Interfaces
{
    public interface IStoreCategoryInterface
    {
        Task<IEnumerable<StoreCategory>> GetAllCategoriesAsync();
        Task<StoreCategory?> GetCategoryByIdAsync(int id);
        Task<StoreCategory> CreateCategoryAsync(StoreCategory category);
        Task<StoreCategory?> UpdateCategoryAsync(int id, StoreCategory category);
        Task<bool> DeleteCategoryAsync(int id);
        Task<bool> CategoryExistsAsync(int id);
        Task<int> GetProductCountByCategoryAsync(int categoryId);
        Task<IEnumerable<StoreCategory>> GetCategoriesWithProductsAsync();
        Task<StoreCategory?> GetCategoryByNameAsync(string name);
    }
}
