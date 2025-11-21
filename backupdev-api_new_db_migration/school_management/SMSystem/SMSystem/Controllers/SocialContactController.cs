using Microsoft.AspNetCore.Mvc;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.ModelDTO.SocialContactDTO;
using SMSystem.Services.Interfaces;
using SMSystem.Services.Mappers;

namespace SMSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SocialContactController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly SocialContactInterface _SocialContactInterface;
        public SocialContactController(ApplicationDbContext context, SocialContactInterface SocialContactInterface)
        {
            _context = context;
            _SocialContactInterface = SocialContactInterface;

        }

        // GET: api/SocialContactes
        [HttpGet("get-all-SocialContact/{schoolId:int}")]
        public async Task<IActionResult> GetSocialContactes([FromRoute] int schoolId)
        {
            var SocialContactes = await _SocialContactInterface.GetAllAsync(schoolId);
            var SocialContactDTO = SocialContactes.Select(c => c.ToGetSocialContactDTO());

            return Ok(SocialContactDTO);
        }

        [HttpGet("get-all-SocialContact/{studentId:int}/{schoolId:int}")]
        public async Task<IActionResult> GetSocialContactesByStudent([FromRoute] int studentId, int schoolId)
        {
            var SocialContactes = await _SocialContactInterface.GetByStudentid(studentId,schoolId);
            var SocialContactDTO = SocialContactes.Select(c => c.ToGetSocialContactDTO());

            return Ok(SocialContactDTO);
        }

        // GET: api/SocialContactes/5
        [HttpGet("get-SocialContact-by-id/{id:int}")]
        public async Task<IActionResult> GetSocialContact(int id)
        {

            var @SocialContact = await _SocialContactInterface.GetSocialContactByIdAsync(id);
            if (@SocialContact == null)
            {
                return NotFound(new { message = "No data found" });
            }
            var SocialContactDTO = @SocialContact.ToGetSocialContactDTO();

            return Ok(SocialContactDTO);
        }

        // POST: api/SocialContactes
        [HttpPost("create-SocialContact")]
        public async Task<IActionResult> CreateSocialContact([FromBody] CreateSocialContactDTO SocialContactDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                // Check if the student exists and if IsBusFacilityEnabled is true
                var student = await _context.Students.FindAsync(SocialContactDto.StudentId);
                if (student == null)
                {
                    return NotFound(new { message = "Student not found." });
                }

                //if (!student.IsBusFacilityEnabled)
                //{
                //    return BadRequest(new { message = "Bus facility is not enabled for this student." });
                //}

                // Convert the DTO to the model
                var SocialContactModel = SocialContactDto.ToCreateSocialContactDTO();

                // Create the SocialContact record
                await _SocialContactInterface.CreateSocialContactAsync(SocialContactModel);

                return Ok(SocialContactModel.ToGetSocialContactDTO());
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

        // PUT: api/SocialContactes/5
        [HttpPut("update-SocialContact/{id:int}")]
        public async Task<IActionResult> UpdateSocialContact(int id, CreateSocialContactDTO @SocialContact)
        {
            try
            { // for both update and create Using the same body format 
                var clsModel = @SocialContact.ToCreateSocialContactDTO();
                var clas = await _SocialContactInterface.UpdateSocialContactAsync(id, clsModel);
                if (clas == null) return NotFound(new { message = "No Data Found" });

                return Ok(clas.ToGetSocialContactDTO());
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }

        }
        // DELETE: api/SocialContactes/5
        [HttpDelete("delete-SocialContact/{id:int}")]
        public async Task<IActionResult> DeleteSocialContact(int id)
        {
            var cls = await _SocialContactInterface.DeleteSocialContactAsync(id);
            if (cls is null) return NotFound(new { message = "No Data Found" });
            return Ok(new { message = cls });
        }
    }
}
