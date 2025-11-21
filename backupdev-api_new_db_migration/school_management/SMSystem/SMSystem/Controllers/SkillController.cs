using Microsoft.AspNetCore.Mvc;
using SMSystem.Entity.ModelDTO.SkillDTO;
using SMSystem.Entity.Models;
using SMSystem.Services.Interfaces;
using SMSystem.Services.Mappers;


namespace SMSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SkillController : ControllerBase
    {
        private readonly ISkill _skillInterface;
        public SkillController(ISkill skillInterface)
        {
            _skillInterface = skillInterface;
        }

        [HttpGet("get-all-skills/{schoolId:int}")]
        public async Task<IActionResult> GetAllSkills([FromRoute] int schoolId)
        {
            var skills = await _skillInterface.GetAllAsync(schoolId);

            var skillsDTO = skills.Select(s => s.ToGetSkillDTO());

            return Ok(skillsDTO);
        }


        [HttpGet("get-skill-by-id/{skillId:int}")]
        public async Task<IActionResult> GetSkillById([FromRoute] int skillId)
        {

            var skill = await _skillInterface.GetSkillByIdAsync(skillId);
            if (skill is null) return NotFound(new { message = "No data found" });
            var skillsDTO = skill.ToGetSkillDTO();

            return Ok(skillsDTO);
        }
        [HttpPost("create-skill")]
        public async Task<IActionResult> CreateSkill([FromBody] CreateSkillDTO skillDto)
        {
            var skillModel = skillDto.ToCreateSkillDTO();

            var result = await _skillInterface.CreateSkillAsync(skillModel);
            if (result == null) return BadRequest(new { message = "school data is not correct" });
            return Ok(skillModel.ToGetSkillDTO());
        }

        [HttpPut("update-skill/{skillId:int}")]
        public async Task<IActionResult> UpdateSkill([FromRoute] int skillId, [FromBody] CreateSkillDTO skill)
        {
            var skillModel = skill.ToCreateSkillDTO();
            var skillData = await _skillInterface.UpdateSkillAsync(skillId, skillModel);

            if (skillData is null) return NotFound(new { message = "No data found" });

            return Ok(skillData.ToGetSkillDTO());
        }

        [HttpDelete("delete-skill/{skillId:int}")]
        public async Task<IActionResult> DeleteSkill([FromRoute] int skillId)
        {
            var skillData = await _skillInterface.DeleteSkillAsync(skillId);
            if (skillData is null) return NotFound(new { message = "No data found" });

            return Ok(new { message = "Data deleted" });
        }
    }
}
