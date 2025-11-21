using Microsoft.AspNetCore.Mvc;
using SMSystem.Entity.ModelDTO.AcademicBacgroundDTO;
using SMSystem.Services.Interfaces;
using SMSystem.Services.Mappers;

namespace SMSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AcademicBackgroundController : ControllerBase
    {
        private readonly IAcademicBackground _academicBackgroundInterface;

        public AcademicBackgroundController(IAcademicBackground academicBackground)
        {
            _academicBackgroundInterface = academicBackground;

        }

        [HttpGet("get-academicbackground-by-student/{StudentId:int}")]
        public async Task<IActionResult> GetAcademicBackgroundByStudent([FromRoute] int StudentId)
        {
            var academicBackgraound = await _academicBackgroundInterface.GetAcademicBackgroundByStudent(StudentId);
            if (academicBackgraound is null) return NotFound(new { message = "No data found" });
            return Ok(academicBackgraound.ToGetAcademicBackgroundDTO());
        }

        [HttpGet("get-academicbackground-by-id/{academicbackgroundId:int}")]
        public async Task<IActionResult> GetAcademicBackGroundById([FromRoute] int academicbackgroundId)
        {
            var academicBaskground = await _academicBackgroundInterface.GetAcademicBackgroundByIdAsync(academicbackgroundId);
            if (academicBaskground is null) return NotFound(new { message = "No data found" });
            return Ok(academicBaskground.ToGetAcademicBackgroundDTO());
        }

        [HttpPost("add-academicbackground/{StudentId:int}")]
        public async Task<IActionResult> CreateAcademicBackground([FromRoute] int StudentId, [FromBody] CreateABDTO ABDto)
        {

            var ABModel = ABDto.ToCreateAcademicBackground();
            ABModel.StudentId = StudentId;
            var abData = await _academicBackgroundInterface.CreateAcademicBackgroundAsync(ABModel);

            if (abData is null) return BadRequest(new { message = "Invalid data provided" });
            return Ok(abData.ToGetAcademicBackgroundDTO());
        }

        [HttpPut("update-academicbackground/{StudentId:int}/{academicbackgroundId:int}")]
        public async Task<IActionResult> UpdateAcademicBackground([FromRoute] int academicbackgroundId, [FromRoute] int StudentId, [FromBody] CreateABDTO ABDto)
        {
            var academicBackground = await _academicBackgroundInterface.GetAcademicBackgroundByIdAsync(academicbackgroundId);
            if (academicBackground is null) return NotFound(new { message = "No data found" });
            var ABModel = ABDto.ToCreateAcademicBackground();
            var dbAcademicBackground = await _academicBackgroundInterface.UpdateAcademicBackgroundAsync(academicbackgroundId, StudentId, ABModel);

            if (dbAcademicBackground is null) return BadRequest(new { message = "Invalid data provided" });
            return Ok(dbAcademicBackground.ToGetAcademicBackgroundDTO());
        }

        [HttpDelete("delete-academicbackground/{StudentId:int}/{academicbackgroundId:int}")]
        public async Task<IActionResult> DeleteAcademicBackground([FromRoute] int academicbackgroundId, [FromRoute] int StudentId)
        {
            var academicBackground = await _academicBackgroundInterface.DeleteAcademicBackgroundAsync(academicbackgroundId, StudentId);
            if (academicBackground is null) return NotFound(new { message = "No data found" });
            return Ok(new { message = "AcademicBackground Deleted!" });
        }
    }
}
