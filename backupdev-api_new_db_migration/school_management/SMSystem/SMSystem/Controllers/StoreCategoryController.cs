using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SMSystem.Entity.ModelDTO.StoreCategoryDTO;
using SMSystem.Services.Interfaces;
using SMSystem.Services.Mappers;
using SMSystem.Services.Service.FileServices;

namespace SMSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StoreCategoryController : ControllerBase
    {
        private readonly IStoreCategoryInterface _categoryService;
        private readonly IFileService _fileService;
        private readonly ILogger<StoreCategoryController> _logger;

        public StoreCategoryController(IStoreCategoryInterface categoryService,
            IFileService fileService,
            ILogger<StoreCategoryController> logger)
        {
            _categoryService = categoryService;
            _fileService = fileService;
            _logger = logger;
        }


        [HttpGet("get-all-categories")]
        public async Task<IActionResult> GetActive()
        {
            var categories = await _categoryService.GetAllCategoriesAsync();
            _logger.LogInformation("{Count}  categories retrieved", categories.Count());
            return Ok(categories.Select(c => c.ToGetCategoryDto()));
        }

        [HttpGet("get-categories-with-products")]
        public async Task<IActionResult> GetCategoriesWithProducts()
        {
            var categories = await _categoryService.GetCategoriesWithProductsAsync();
            _logger.LogInformation("{Count} categories with products retrieved", categories.Count());
            return Ok(categories.Select(c => c.ToGetCategoryDto()));
        }

        [HttpGet("get-category-by-id/{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var category = await _categoryService.GetCategoryByIdAsync(id);
            if (category == null)
            {
                _logger.LogWarning("Category with ID {CategoryId} not found", id);
                return NotFound(new { message = "No category found" });
            }

            return Ok(category.ToGetCategoryDto());
        }

        [HttpGet("get-category-by-name/{name}")]
        public async Task<IActionResult> GetByName(string name)
        {
            var category = await _categoryService.GetCategoryByNameAsync(name);
            if (category == null)
            {
                _logger.LogWarning("Category with name {CategoryName} not found", name);
                return NotFound(new { message = "No category found" });
            }

            return Ok(category.ToGetCategoryDto());
        }

        [HttpGet("get-product-count/{categoryId:int}")]
        public async Task<IActionResult> GetProductCount(int categoryId)
        {
            var count = await _categoryService.GetProductCountByCategoryAsync(categoryId);
            return Ok(new { categoryId = categoryId, productCount = count });
        }

        [HttpPost("create-category")]
        public async Task<IActionResult> Create([FromForm] StoreCategoryCreateDto dto)
        {
            if (!ModelState.IsValid)
            {
                _logger.LogWarning("Create category failed due to invalid model state");
                return BadRequest(ModelState);
            }

            var entity = dto.ToCreateCategory();

            if (dto.ImageUrl != null)
            {
                string[] allowed = [".jpg", ".jpeg", ".png"];
                string folder = $"category-images/{dto.Name}";
                string saved = await _fileService.SaveFileAsync(dto.ImageUrl, allowed, folder);

                if (saved == null) return BadRequest(new { message = "Invalid image format." });

                entity.ImageUrl = $"/Uploads/{folder}/{saved}";
            }

         
            var created = await _categoryService.CreateCategoryAsync(entity);
            return Ok(created.ToGetCategoryDto());
        }

        [HttpPut("update-category/{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] StoreCategoryUpdateDto dto)
        {
            if (!ModelState.IsValid)
            {
                _logger.LogWarning("Update category failed due to invalid model state");
                return BadRequest(ModelState);
            }

            var existing = await _categoryService.GetCategoryByIdAsync(id);
            if (existing == null)
            {
                _logger.LogWarning("Category with ID {CategoryId} not found for update", id);
                return NotFound(new { message = "No category found" });
            }

            dto.UpdateEntity(existing);
            var updated = await _categoryService.UpdateCategoryAsync(id, existing);
            _logger.LogInformation("Category with ID {CategoryId} updated successfully", id);
            return Ok(updated.ToGetCategoryDto());
        }

        [HttpDelete("delete-category/{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _categoryService.DeleteCategoryAsync(id);
            if (!deleted)
            {
                _logger.LogWarning("Category with ID {CategoryId} not found for deletion", id);
                return NotFound(new { message = "No category found" });
            }

            return Ok(new { message = "Category deleted successfully" });
        }

 /*       [HttpGet("category-exists/{id:int}")]
        public async Task<IActionResult> CategoryExists(int id)
        {
            var exists = await _categoryService.CategoryExistsAsync(id);
            return Ok(new { categoryId = id, exists = exists });
        }*/
    }
}

