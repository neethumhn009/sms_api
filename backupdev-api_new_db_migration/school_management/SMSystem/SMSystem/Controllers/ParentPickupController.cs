using Microsoft.AspNetCore.Mvc;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.ModelDTO.ParentPickupDTO;
using SMSystem.Services.Interfaces;
using SMSystem.Services.Mappers;

namespace SMSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ParentPickupController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly ParentPickupInterface _ParentPickupInterface;
        public ParentPickupController(ApplicationDbContext context, ParentPickupInterface ParentPickupInterface)
        {
            _context = context;
            _ParentPickupInterface = ParentPickupInterface;

        }

        // GET: api/teacher
        [HttpGet("get-all-ParentPickup")]
        public async Task<IActionResult> GetParentPickup()
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var ParentPickup = await _ParentPickupInterface.GetParentPickupAsync();
            var ParentPickupDto = ParentPickup.Select(s => s.ToGetParentPickupDTO());
            return Ok(ParentPickupDto);
        }

        // GET: api/teacher/5
        [HttpGet("get-ParentPickup-by-id/{id:int}")]
        public async Task<IActionResult> GetParentPickup(int id)
        {

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var txt = await _ParentPickupInterface.GetParentPickupByIdAsync(id);

            if (txt == null)
            {
                return NotFound(new { message = "No data found" });
            }

            var ParentPickupDTO = txt.ToGetParentPickupDTO();
            return Ok(ParentPickupDTO);
        }

        [HttpPost("create-ParentPickup")]
        public async Task<IActionResult> CreateParentPickup([FromForm] CreateParentPickup ParentPickup)

        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var convertedParentPickup = ParentPickup.ToCreateParentPickupDTO();
            var newParentPickup = await _ParentPickupInterface.CreateParentPickupAsync(convertedParentPickup);


            if (newParentPickup is null) return NotFound(new { message = "Please check the fields are valid" });


            return Ok(newParentPickup.ToGetParentPickupDTO());
        }
        [HttpPut("update-ParentPickup/{Id:int}")]
        public async Task<IActionResult> UpdateParentPickup([FromRoute] int Id, [FromForm] CreateParentPickup @ParentPickupDto)
        {
            var ParentPickupModel = @ParentPickupDto.ToCreateParentPickupDTO();
            var stu = await _ParentPickupInterface.UpdateParentPickupAsync(Id, ParentPickupModel);
            if (stu is null) return NotFound(new { message = "No data found" });
            return Ok(stu.ToGetParentPickupDTO());
        }

        [HttpDelete("delete-ParentPickup/{id:int}")]
        public async Task<IActionResult> DeleteParentPickup(int id)
        {
            var cls = await _ParentPickupInterface.DeleteParentPickupAsync(id);
            if (cls is null) return NotFound(new { message = "No Data Found" });
            return Ok(new { message = "teacher Deleted" });
        }

    }
}
