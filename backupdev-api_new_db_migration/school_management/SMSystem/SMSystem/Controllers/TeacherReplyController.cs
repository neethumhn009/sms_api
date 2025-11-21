using Microsoft.AspNetCore.Mvc;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.ModelDTO.TeacherReplyDTO;
using SMSystem.Services.Interfaces;
using SMSystem.Services.Mappers;

namespace SMSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TeacherReplyController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly TeacherReplyInterface _TeacherReplyInterface;
        private readonly ParentSuggestionInterface _ParentSuggestionInterface;

        public TeacherReplyController(ApplicationDbContext context, TeacherReplyInterface TeacherReplyInterface, ParentSuggestionInterface ParentSuggestionInterface)
        {
            _context = context;
            _TeacherReplyInterface = TeacherReplyInterface;
            _ParentSuggestionInterface = ParentSuggestionInterface;



        }

        // GET: api/TeacherReplys
        [HttpGet("get-all-TeacherReply")]
        public async Task<IActionResult> GetTeacherReplys()
        {
            var TeacherReply = await _TeacherReplyInterface.GetAllAsync();
            var TeacherReplyDTO = TeacherReply.Select(c => c.ToGetTeacherReplyDTO());

            return Ok(TeacherReplyDTO);
        }


        // GET: api/TeacherReplys/5
        [HttpGet("get-TeacherReply-by-id/{id:int}")]
        public async Task<IActionResult> GetTeacherReply(int id)
        {

            var @TeacherReply = await _TeacherReplyInterface.GetTeacherReplyByIdAsync(id);
            if (@TeacherReply == null)
            {
                return NotFound(new { message = "No data found" });
            }
            var TeacherReplyDTO = @TeacherReply.ToGetTeacherReplyDTO();

            return Ok(TeacherReplyDTO);
        }

        // POST: api/Classes
        [HttpPost("create-TeacherReply")]
        public async Task<IActionResult> CreateTeacherReply([FromBody] CreateTeacherReplyDTO TeacherReplyDto)
        {
            // Convering the response data into DTO for overposting or restricting the data for client
            // return tuype of the ToCreateClassesDTO Mapper is Class(Model)
            var TeacherReplyModel = TeacherReplyDto.ToCreateTeacherReplyDTO();

            await _TeacherReplyInterface.CreateTeacherReplyAsync(TeacherReplyModel); // Passing the converted model into ClassRepository

            return Ok(TeacherReplyModel.ToGetTeacherReplyDTO()); //return the Created Object
        }
        // PUT: api/Classes/5
        [HttpPut("update-TeacherReply/{id:int}")]
        public async Task<IActionResult> UpdateTeacherReply(int id, CreateTeacherReplyDTO @TeacherReply)
        {
            // for both update and create Using the same body format 
            var clsModel = @TeacherReply.ToCreateTeacherReplyDTO();
            var clas = await _TeacherReplyInterface.UpdateTeacherReplyAsync(id, clsModel);
            if (clas == null) return NotFound(new { message = "No data found" });

            return Ok(clas.ToGetTeacherReplyDTO());

        }
        // DELETE: api/Classes/5
        [HttpDelete("delete-TeacherReply/{id:int}")]
        public async Task<IActionResult> DeleteTeacherReply(int id)
        {
            var cls = await _TeacherReplyInterface.DeleteTeacherReplyAsync(id);
            if (cls is null) return NotFound(new { message = "No data found" });
            return Ok(new { message = "Data deleted" });
        }
    }
}
