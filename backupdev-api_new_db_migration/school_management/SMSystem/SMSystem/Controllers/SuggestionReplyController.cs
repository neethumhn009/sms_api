using Microsoft.AspNetCore.Mvc;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.ModelDTO.SuggestionReplyDTO;
using SMSystem.Services.Interfaces;
using SMSystem.Services.Mappers;

namespace SMSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SuggestionReplyController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly SuggestionReplyInterface _SuggestionReplyInterface;
        private readonly ParentSuggestionInterface _ParentSuggestionInterface;

        public SuggestionReplyController(ApplicationDbContext context, SuggestionReplyInterface SuggestionReplyInterface, ParentSuggestionInterface ParentSuggestionInterface)
        {
            _context = context;
            _SuggestionReplyInterface = SuggestionReplyInterface;
            _ParentSuggestionInterface = ParentSuggestionInterface;



        }

        // GET: api/SuggestionReplys
        [HttpGet("get-all-suggestionreply")]
        public async Task<IActionResult> GetSuggestionReplys()
        {
            var SuggestionReply = await _SuggestionReplyInterface.GetAllAsync();
            var SuggestionReplyDTO = SuggestionReply.Select(c => c.ToGetSuggestionReplyDTO());

            return Ok(SuggestionReplyDTO);
        }


        // GET: api/SuggestionReplys/5
        [HttpGet("get-suggestionreply-by-id/{id:int}")]
        public async Task<IActionResult> GetSuggestionReply(int id)
        {
            
            var @SuggestionReply = await _SuggestionReplyInterface.GetSuggestionReplyByIdAsync(id);
            if (@SuggestionReply == null)
            {
                return NotFound(new { message = "No data found" });
            }
            var SuggestionReplyDTO = @SuggestionReply.ToGetSuggestionReplyDTO();

            return Ok(SuggestionReplyDTO);
        }

        // POST: api/Classes
        [HttpPost("create-suggestionreply")]
        public async Task<IActionResult> CreateSuggestionReply([FromBody] CreateSuggestionReplyDTO SuggestionReplyDto)
        {
            // Convering the response data into DTO for overposting or restricting the data for client
            // return tuype of the ToCreateClassesDTO Mapper is Class(Model)
            var SuggestionReplyModel = SuggestionReplyDto.ToCreateSuggestionReplyDTO();

            await _SuggestionReplyInterface.CreateSuggestionReplyAsync(SuggestionReplyModel); // Passing the converted model into ClassRepository

            return Ok(SuggestionReplyModel.ToGetSuggestionReplyDTO()); //return the Created Object
        }
        // PUT: api/Classes/5
        [HttpPut("update-suggestionreply/{id:int}")]
        public async Task<IActionResult> UpdateSuggestionReply(int id, CreateSuggestionReplyDTO @SuggestionReply)
        {
            // for both update and create Using the same body format 
            var clsModel = @SuggestionReply.ToCreateSuggestionReplyDTO();
            var clas = await _SuggestionReplyInterface.UpdateSuggestionReplyAsync(id, clsModel);
            if (clas == null) return NotFound(new { message = "No data found" });

            return Ok(clas.ToGetSuggestionReplyDTO());

        }
        // DELETE: api/Classes/5
        [HttpDelete("delete-suggestionreply/{id:int}")]
        public async Task<IActionResult> DeleteSuggestionReply(int id)
        {
            var cls = await _SuggestionReplyInterface.DeleteSuggestionReplyAsync(id);
            if (cls is null) return NotFound(new { message = "No data found" });
            return Ok(new { message = "Data deleted" });
        }
        
    }
}
