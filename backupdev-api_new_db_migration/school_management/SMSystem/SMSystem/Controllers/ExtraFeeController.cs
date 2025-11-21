using Microsoft.AspNetCore.Mvc;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.ModelDTO.ExtraFeeDTO;
using SMSystem.Services.Interfaces;
using SMSystem.Services.Mappers;

namespace SMSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ExtraFeeController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly ExtraFeeInterface _ExtraFeeInterface;
        public ExtraFeeController(ApplicationDbContext context, ExtraFeeInterface ExtraFeeInterface)
        {
            _context = context;
            _ExtraFeeInterface = ExtraFeeInterface;

        }

        // GET: api/ExtraFeees
        [HttpGet("get-all-ExtraFee/{FeeTypeId:int}")]
        public async Task<IActionResult> GetExtraFeees([FromRoute] int FeeTypeId)
        {
            var ExtraFeees = await _ExtraFeeInterface.GetAllAsync(FeeTypeId);
            var ExtraFeeDTO = ExtraFeees.Select(c => c.ToGetExtraFeeDTO());

            return Ok(ExtraFeeDTO);
        }

        // GET: api/ExtraFeees/5
        [HttpGet("get-ExtraFee-by-id/{id:int}")]
        public async Task<IActionResult> GetExtraFee(int id)
        {

            var @ExtraFee = await _ExtraFeeInterface.GetExtraFeeByIdAsync(id);
            if (@ExtraFee == null)
            {
                return NotFound(new { message = "No data found" });
            }
            var ExtraFeeDTO = @ExtraFee.ToGetExtraFeeDTO();

            return Ok(ExtraFeeDTO);
        }

        // POST: api/ExtraFeees
        [HttpPost("create-ExtraFee")]
        public async Task<IActionResult> CreateExtraFee([FromBody] CreateExtraFeeDTO ExtraFeeDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {

                // Convert the DTO to the model
                var ExtraFeeModel = ExtraFeeDto.ToCreateExtraFeeDTO();

                // Create the ExtraFee record
                await _ExtraFeeInterface.CreateExtraFeeAsync(ExtraFeeModel);

                return Ok(ExtraFeeModel.ToGetExtraFeeDTO());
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

        // PUT: api/ExtraFeees/5
        [HttpPut("update-ExtraFee/{id:int}")]
        public async Task<IActionResult> UpdateExtraFee(int id, CreateExtraFeeDTO @ExtraFee)
        {
            try
            { // for both update and create Using the same body format 
                var clsModel = @ExtraFee.ToCreateExtraFeeDTO();
                var clas = await _ExtraFeeInterface.UpdateExtraFeeAsync(id, clsModel);
                if (clas == null) return NotFound(new { message = "No Data Found" });

                return Ok(clas.ToGetExtraFeeDTO());
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }

        }
        // DELETE: api/ExtraFeees/5
        [HttpDelete("delete-ExtraFee/{id:int}")]
        public async Task<IActionResult> DeleteExtraFee(int id)
        {
            var cls = await _ExtraFeeInterface.DeleteExtraFeeAsync(id);
            if (cls is null) return NotFound(new { message = "No Data Found" });
            return Ok(new { message = cls });
        }
    }
}
