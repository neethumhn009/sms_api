using Microsoft.AspNetCore.Mvc;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Services.Interfaces;
using SMSystem.Mappers;
using SMSystem.Entity.ModelDTO.categoryDTO;
using SMSystem.Entity.Models;
using SMSystem.Services.Mappers;


namespace SMSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class leavecategoryController:ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly leavecategoryInterface _leavecategoryInterface;
        public leavecategoryController(ApplicationDbContext context, leavecategoryInterface leavecategoryInterface)
        {
            _context = context;
            _leavecategoryInterface = leavecategoryInterface;

        }
        [HttpGet("get-all-leavecategory")]
        public async Task<IActionResult> GetCategory()
        {
            var cat = await _leavecategoryInterface.GetAllAsync();
            var catDTO = cat.Select(c => c.getcategory());

            return Ok(catDTO);
        }

        // GET: api/Classes/5
        [HttpGet("get-leavecategory-by-id/{id:int}")]
        public async Task<IActionResult> GetClass(int id)
        {
            
            var @cat = await _leavecategoryInterface.GetleavecategoryByIdAsync(id);
            if (@cat == null)
            {
                return NotFound(new { message = "No data found" });
            }
            var catDTO = @cat.getcategory();

            return Ok(catDTO);
        }

        // POST: api/Classes
        [HttpPost("create-leavecategory")]
        public async Task<IActionResult> CreateCategory([FromBody] CreatecategoryDTO catDto)
        {

            var catModel = catDto.createcategory();

            await _leavecategoryInterface.CreateleavecategoryAsync(catModel); // Passing the converted model into ClassRepository

            return Ok(catModel.getcategory()); //return the Created Object
        }
        // PUT: api/Classes/5
        [HttpPut("update-leavecategory/{id:int}")]
        public async Task<IActionResult> UpdateCategory(int id, CreatecategoryDTO @cat)
        {
            // for both update and create Using the same body format 
            var catModel = @cat.createcategory();
            var catg = await _leavecategoryInterface.UpdateleavecategoryAsync(id, catModel);
            if (cat == null) return NotFound(new { message = "No data found" });

            return Ok(catg.getcategory());

        }
        // DELETE: api/Classes/5
        [HttpDelete("delete-leavecategory/{id:int}")]
        public async Task<IActionResult> DeleteCategory(int id)
        {
            var cat = await _leavecategoryInterface.DeleteleavecategoryAsync(id);
            if (cat is null) return NotFound(new { message = "No data found" });
            return Ok(new { message = "LeaveCategory Deleted" });
        }


    }
}
