using Microsoft.AspNetCore.Mvc;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.ModelDTO.TimeSlotDTO;
using SMSystem.Services.Interfaces;
using SMSystem.Services.Mappers;

namespace SMSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TimeSlotController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly TimeSlotInterface _TimeSlotInterface;
        public TimeSlotController(ApplicationDbContext context, TimeSlotInterface TimeSlotInterface)
        {
            _context = context;
            _TimeSlotInterface = TimeSlotInterface;

        }

        // GET: api/TimeSlotes
        [HttpGet("get-all-TimeSlot/{schoolId:int}")]
        public async Task<IActionResult> GetTimeSlotes([FromRoute] int schoolId)
        {
            var TimeSlotes = await _TimeSlotInterface.GetAllAsync(schoolId);
            var TimeSlotDTO = TimeSlotes.Select(c => c.ToGetTimeSlotDTO());

            return Ok(TimeSlotDTO);
        }

        // GET: api/TimeSlotes/5
        [HttpGet("get-TimeSlot-by-id/{id:int}")]
        public async Task<IActionResult> GetTimeSlot(int id)
        {

            var @TimeSlot = await _TimeSlotInterface.GetTimeSlotByIdAsync(id);
            if (@TimeSlot == null)
            {
                return NotFound(new { message = "No data found" });
            }
            var TimeSlotDTO = @TimeSlot.ToGetTimeSlotDTO();

            return Ok(TimeSlotDTO);
        }

        // POST: api/TimeSlotes
        [HttpPost("create-TimeSlot")]
        public async Task<IActionResult> CreateTimeSlot([FromBody] CreateTimeSlotDTO TimeSlotDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var timeSlotModel = TimeSlotDto.ToCreateTimeSlotDTO();
                await _TimeSlotInterface.CreateTimeSlotAsync(timeSlotModel);

                return Ok(timeSlotModel.ToGetTimeSlotDTO());
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { message = ex.Message });
            }
        }


        // PUT: api/TimeSlotes/5
        [HttpPut("update-TimeSlot/{id:int}")]
        public async Task<IActionResult> UpdateTimeSlot(int id, CreateTimeSlotDTO @TimeSlot)
        {
            try
            { // for both update and create Using the same body format 
                var clsModel = @TimeSlot.ToCreateTimeSlotDTO();
                var clas = await _TimeSlotInterface.UpdateTimeSlotAsync(id, clsModel);
                if (clas == null) return NotFound(new { message = "No Data Found" });

                return Ok(clas.ToGetTimeSlotDTO());
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }

        }
        // DELETE: api/TimeSlotes/5
        [HttpDelete("delete-TimeSlot/{id:int}")]
        public async Task<IActionResult> DeleteTimeSlot(int id)
        {
            var cls = await _TimeSlotInterface.DeleteTimeSlotAsync(id);
            if (cls is null) return NotFound(new { message = "No Data Found" });
            return Ok(new { message = cls });
        }
    }
}
