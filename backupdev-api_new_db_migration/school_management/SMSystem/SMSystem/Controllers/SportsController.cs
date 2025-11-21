using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SMSystem.Entity.ModelDTO.SkillDTO;
using SMSystem.Entity.ModelDTO.SportsDTO;
using SMSystem.Services.Interfaces;
using SMSystem.Services.Mappers;

namespace SMSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SportsController : ControllerBase
    {
        private readonly ISports _sportsInterface;
        public SportsController(ISports sportsInterface)
        {
            _sportsInterface = sportsInterface;
        }

        [HttpGet("get-all-sports/{schoolId:int}")]
        public async Task<IActionResult> GetAllSports([FromRoute] int schoolId)
        {
            var sports = await _sportsInterface.GetAllSportsAsync(schoolId);
            var sportsModel = sports.Select(s => s.ToGetSportsDTO());
            return Ok(sportsModel);
        }

        [HttpGet("get-sports-by-id/{sportsId:int}")]
        public async Task<IActionResult> GetSkillById([FromRoute] int sportsId)
        {
            var sports = await _sportsInterface.GetSportByIdAsync(sportsId);
            if (sports is null) return NotFound(new { message = "No data found" });

            return Ok(sports.ToGetSportsDTO());

        }

        [HttpPost("create-sports")]
        public async Task<IActionResult> CreateSkill([FromBody] CreateSportsDTO sportsDto)
        {
            var sportsModel = sportsDto.ToCreateSportsDTO();
            var result = await _sportsInterface.CreateSportAsync(sportsModel);
            if (result == null) return BadRequest(new { message = "school data is not correct" });
            return Ok(sportsModel.ToGetSportsDTO());
        }
        [HttpPut("update-sport/{sportsId:int}")]
        public async Task<IActionResult> UpdateSport([FromRoute] int sportsId, [FromBody] CreateSportsDTO sportDto)
        {
            var sportModel = sportDto.ToCreateSportsDTO();
            var sport = await _sportsInterface.UpdateSportAsync(sportsId, sportModel);

            if (sport is null) return NotFound(new { message = "No data found" });
            return Ok(sport.ToGetSportsDTO());
        }

        [HttpDelete("delete-sports/{sportsId:int}")]
        public async Task<IActionResult> DeleteSports([FromRoute] int sportsId)
        {
            var sport = await _sportsInterface.DeleteSportAsync(sportsId);
            if (sport is null) return NotFound(new { message = "No data found" });
            return Ok(new { message = "Data deleted" });
        }
    }
}
