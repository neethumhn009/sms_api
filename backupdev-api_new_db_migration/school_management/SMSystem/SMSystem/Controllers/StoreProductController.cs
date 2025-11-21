using Humanizer;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Razorpay.Api;
using SMSystem.Entity.ModelDTO.StoreProductDTO;
using SMSystem.Entity.Models;
using SMSystem.Entity.Models.Shared;
using SMSystem.Services.Interfaces;
using SMSystem.Services.Mappers;
using SMSystem.Services.Service.FileServices;

namespace SMSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StoreProductController : ControllerBase
    {
        private readonly IStoreProductInterface _productService;
        private readonly IFileService _fileService;
        private readonly IStoreCategoryInterface _categoryService;
        private readonly ILogger<StoreProductController> _logger;

        public StoreProductController(IStoreProductInterface productService,
            IFileService fileService,
            IStoreCategoryInterface categoryService,
            ILogger<StoreProductController> logger)
        {
            _productService = productService;
            _logger = logger;
            _fileService = fileService;
            _categoryService = categoryService;
        }

        [HttpGet("get-all-products")]
        public async Task<IActionResult> GetAllProducts()
        {
            var products = await _productService.GetAllProductsAsync();
            var result = products.Select(p => p.ToGetStoreProductDto());
            return Ok(result);
        }

        [HttpGet("get-product-by-id/{productId:int}")]
        public async Task<IActionResult> GetProductById(int productId)
        {
            var product = await _productService.GetProductByIdAsync(productId);
            if (product == null)
            {
                _logger.LogWarning("Product with ID {ProductId} not found", productId);
                return NotFound(new { message = "No product found" });
            }

            return Ok(product.ToGetStoreProductDto());
        }

        [HttpGet("get-products-by-category/{categoryId:int}")]
        public async Task<IActionResult> GetProductsByCategory(int categoryId, [FromQuery] ProductFilterDto filter)
        {
            var categoryExists = await _categoryService.CategoryExistsAsync(categoryId);
            if (!categoryExists)
            {
                _logger.LogWarning("Category with ID {CategoryId} does not exist", categoryId);
                return NotFound($"Category with ID {categoryId} does not exist.");
            }

            var products = await _productService.GetProductsByCategoryAsync(categoryId, filter);

            var result = products.Select(p => p.ToGetStoreProductDto());
            return Ok(result);
        }



        [HttpGet("get-trending-products")]
        public async Task<IActionResult> GetTrendingProducts()
        {
            var products = await _productService.GetTrendingProductsAsync();
            var result = products.Select(p => p.ToGetStoreProductDto());
            return Ok(result);
        }

        [HttpGet("search")]
        public async Task<IActionResult> SearchProducts([FromQuery] string searchTerm)
        {
            var products = await _productService.SearchProductsAsync(searchTerm);
            var result = products.Select(p => p.ToGetStoreProductDto());
            return Ok(result);
        }

        [HttpPost("create-product")]
        public async Task<IActionResult> CreateProduct([FromForm] StoreProductCreateDto productDto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var model = productDto.ToCreateStoreProduct();
            if (productDto.ImageUrl != null)
            {
                string[] allowed = [".jpg", ".jpeg", ".png"];
                string folder = $"product-images/{productDto.Name}";
                string saved = await _fileService.SaveFileAsync(productDto.ImageUrl, allowed, folder);

                if (saved == null)
                    return BadRequest(new { message = "Only JPG, JPEG, PNG formats are allowed." });

                model.ImageUrl = $"/Uploads/{folder}/{saved}";
            }
            var createdProduct = await _productService.CreateProductAsync(model);

            return Ok(createdProduct.ToGetStoreProductDto());
        }

        [HttpPut("update-product/{productId:int}")]
        public async Task<IActionResult> UpdateProduct(int productId, [FromBody] StoreProductUpdateDto productDto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var existing = await _productService.GetProductByIdAsync(productId);
            if (existing == null)
            {
                _logger.LogWarning("Product with ID {ProductId} not found for update", productId);
                return NotFound(new { message = "No product found" });
            }

            productDto.UpdateEntity(existing);
            var updated = await _productService.UpdateProductAsync(productId, existing);

            return Ok(updated!.ToGetStoreProductDto());
        }

        [HttpDelete("delete-product/{productId:int}")]
        public async Task<IActionResult> DeleteProduct(int productId)
        {
            var deleted = await _productService.DeleteProductAsync(productId);
            if (!deleted) return NotFound(new { message = "No product found" });

            return Ok(new { message = "Product deleted successfully" });
        }
    }
}
