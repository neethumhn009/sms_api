using SMSystem.Entity.ModelDTO.StoreProductDTO;
using SMSystem.Entity.Models;
using SMSystem.Entity.Models.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Interfaces
{
    public interface IStoreProductInterface
    {
        Task<IEnumerable<StoreProduct>> GetAllProductsAsync();
        Task<IEnumerable<StoreProduct>> GetTrendingProductsAsync();
        Task<IEnumerable<StoreProduct>> GetProductsByCategoryAsync(int categoryId, ProductFilterDto filter);
        Task<StoreProduct?> GetProductByIdAsync(int id);
        Task<IEnumerable<StoreProduct>> SearchProductsAsync(string searchTerm);
        Task<StoreProduct> CreateProductAsync(StoreProduct product);
        Task<StoreProduct?> UpdateProductAsync(int id, StoreProduct updatedProduct);
        Task<bool> DeleteProductAsync(int id);
    }
}
