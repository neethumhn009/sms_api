//using Microsoft.AspNetCore.Mvc;
//using SMSystem.Entity.DatabaseContext;
//using SMSystem.Entity.ModelDTO.ClassDTO;
//using SMSystem.Entity.ModelDTO.examcategory;
//using SMSystem.Mappers;
//using SMSystem.Services.Interfaces;
//using SMSystem.Services.Mappers;

//namespace SMSystem.Controllers
//{
//    [Route("api/[controller]")]
//    [ApiController]
//    public class examcategoryController:ControllerBase
//    {
//        private readonly ApplicationDbContext _context;
//        private readonly ExamcategoryInterface _categoryInterface;
//        public examcategoryController(ApplicationDbContext context, ExamcategoryInterface categoryInterface)
//        {
//            _context = context;
//            _categoryInterface = categoryInterface;

//        }
//        [HttpPost("create-examcategory")]
//        public async Task<IActionResult> CreateCategory([FromBody] examcategoryDTO categoryDto)
//        {
//            // Convering the response data into DTO for overposting or restricting the data for client
//            // return type of the ToCreateClassesDTO Mapper is Class(Model)
//            if (!ModelState.IsValid) return BadRequest(ModelState);
//            try
//            {

//                var category = categoryDto.Tocreatecategory();

//                await _categoryInterface.CreateCategoryAsync(category); // Passing the converted model into ClassRepository

//                return Ok(category.ToGetcategory()); //return the Created Object
//            }
//            catch (KeyNotFoundException ex)
//            {
//                return NotFound(new { message = ex.Message });
//            }
//        }
//        [HttpGet("get-examcategory-by-id/{id:int}")]
//        public async Task<IActionResult> GetClass(int id)
//        {
//            /*
//             * @ symbol before an identifier is used as an "identifier escape" to allow the use of keywords or other reserved identifiers as variable names, method names, etc.
//             * This can be particularly useful when interacting with code or data that uses names that are otherwise reserved in C#
//             */
//            var @class = await _categoryInterface.GetCategoryByIdAsync(id);
//            if (@class == null)
//            {
//                return NotFound(new { message = "No data found" });
//            }
//            var classDTO = @class.ToGetcategory();

//            return Ok(classDTO);
//        }
//        [HttpGet("get-all-examcategory/{schoolId:int}")]
//        public async Task<IActionResult> GetClasses([FromRoute] int schoolId)
//        {
//            // Retrieve the list of exam categories based on the schoolId and academicyearId
//            var categories = await _categoryInterface.GetAllAsync(schoolId);

//            if (!categories.Any())
//            {
//                return NotFound(new { Message = "No exam categories found for the specified school and academic year." });
//            }

//            // Group the categories by schoolId and academicyearId
//            var groupedCategoryDTO = categories.ToGetGroupedCategory(schoolId);

//            // Return the grouped DTO
//            return Ok(groupedCategoryDTO);
//        }
//        // PUT: api/Classes/5
//        [HttpPut("update-ExamCategory/{id:int}")]
//        public async Task<IActionResult> UpdateClass(int id, examcategoryDTO @category)
//        {
//            try
//            { // for both update and create Using the same body format 
//                var categoryModel = @category.Tocreatecategory();
//                var cat = await _categoryInterface.UpdateexamcategoryAsync(id, categoryModel);
//                if (cat == null) return NotFound(new { message = "No Data Found" });

//                return Ok(cat.ToGetcategory());
//            }
//            catch (KeyNotFoundException ex)
//            {
//                return NotFound(new { message = ex.Message });
//            }

//        }
//        // DELETE: api/Classes/5
//        [HttpDelete("delete-examcategory/{id:int}")]
//        public async Task<IActionResult> DeleteClass(int id)
//        {
//            var cat = await _categoryInterface.DeleteCategoryAsync(id);
//            if (cat is null) return NotFound(new { message = "No Data Found" });
//            return Ok(new { message = "ExamCategory Deleted" });
//        }



//    }
//}
