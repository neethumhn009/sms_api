using Microsoft.AspNetCore.Mvc;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.ModelDTO.LiveClassDTO;
using SMSystem.Entity.ModelDTO;
using SMSystem.Entity.Models;
using SMSystem.Services.Interfaces;
using SMSystem.Services.Mappers;
using SMSystem.Services.Service.FileServices;

namespace SMSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LiveClassController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly LiveClassInterface _LiveClassInterface;
        public LiveClassController(ApplicationDbContext context, LiveClassInterface LiveClassInterface)
        {
            _context = context;
            _LiveClassInterface = LiveClassInterface;

        }

        // GET: api/teacher
        [HttpGet("get-all-LiveClass")]
        public async Task<IActionResult> GetLiveClass()
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var LiveClass = await _LiveClassInterface.GetAllAsync();
            var LiveClassDto = LiveClass.Select(s => s.ToGetLiveClass());
            return Ok(LiveClassDto);
        }

        // GET: api/teacher/5
        [HttpGet("get-LiveClass-by-id/{id:int}")]
        public async Task<IActionResult> GetLiveClass(int id)
        {
            /*
             * @ symbol before an identifier is used as an "identifier escape" to allow the use of keywords or other reserved identifiers as variable names, method names, etc.
             * This can be particularly useful when interacting with code or data that uses names that are otherwise reserved in C#
             */
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var txt = await _LiveClassInterface.GetLiveClassByIdAsync(id);

            if (txt == null)
            {
                return NotFound(new { message = "No data found" });
            }

            var LiveClassDTO = txt.ToGetLiveClass();
            return Ok(LiveClassDTO);
        }

        [HttpPost("create-LiveClass")]
        public async Task<IActionResult> CreateLiveClass([FromForm] CreateLiveClassDTO LiveClass)

        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            
            var convertedLiveClass = LiveClass.ToCreateLiveClass();
            var newLiveClass = await _LiveClassInterface.CreateLiveClassAsync(convertedLiveClass);


            if (newLiveClass is null) return NotFound(new { message = "Please check the fields are valid" });


            return Ok(newLiveClass.ToGetLiveClass());
        }
        [HttpPut("update-LiveClass/{Id:int}")]
        public async Task<IActionResult> UpdateLiveClass([FromRoute] int Id, [FromForm] CreateLiveClassDTO @LiveClassDto)
        {
            var LiveClassModel = @LiveClassDto.ToCreateLiveClass();
            var stu = await _LiveClassInterface.UpdateLiveClassAsync(Id, LiveClassModel);
            if (stu is null) return NotFound(new { message = "No data found" });
            return Ok(stu.ToGetLiveClass());
        }
        // DELETE: api/teacher/5
        [HttpDelete("delete-LiveClass/{id:int}")]
        public async Task<IActionResult> DeleteLiveClass(int id)
        {
            var cls = await _LiveClassInterface.DeleteLiveClassAsync(id);
            if (cls is null) return NotFound(new { message = "No Data Found" });
            return Ok(new { message = "teacher Deleted" });
        }
    }
}
