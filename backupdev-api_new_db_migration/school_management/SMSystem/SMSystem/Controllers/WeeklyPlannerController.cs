using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SMSystem.Entity.ModelDTO.WeeklyPlannerDTO;
using SMSystem.Services.Interfaces;

namespace SMSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class WeeklyPlannerController : ControllerBase
    {
        private readonly IWeeklyPlanner _planner;
        public WeeklyPlannerController(IWeeklyPlanner planner)
        {
            _planner = planner;
        }


        [HttpPost("add-weeklyplan/{teacherId}/{schoolId:int}")]
        public async Task<IActionResult> CreateWeeklyPlan([FromRoute] string teacherId, [FromRoute] int schoolId, [FromBody] CreateWeeklyPlanDto request)
        {
            try
            {
                var result = await _planner.CreateWeeklyPlanAsync(schoolId, teacherId, request);

                // Mapping the result to a structured response
                var response = new
                {
                    result.Id,
                    result.Date,
                    result.StartTime,
                    result.EndTime,
                    result.Topic,
                    result.SubjectId,
                    result.ClassId,
                    result.DivisionId,
                    result.TeacherId
                };

                return Ok(response);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("get-teacher-weeklyplans/{teacherId}")]
        public async Task<IActionResult> GetTeacherWeeklyPlans([FromRoute] string teacherId)
        {

            try
            {
                var result = await _planner.GetWeeklyPlanAsync(teacherId);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("get-teacher-weeklyplans-details/{teacherId}/{weeklyplanerId:int}")]
        public async Task<IActionResult> GetTeacherWeeklyPlansDetail([FromRoute] string teacherId, [FromRoute] int weeklyplanerId)
        {

            try
            {
                var result = await _planner.GetWeeklyPlanDetailAsync(teacherId, weeklyplanerId);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPut("update-weeklyplan/{teacherId}/{weeklyplanerId:int}")]
        public async Task<IActionResult> UpdateWeeklyPlan([FromRoute] string teacherId, [FromRoute] int weeklyplanerId, [FromBody] UpdateWeeklyPlanDto request)
        {
            try
            {
                var result = await _planner.UpdateWeeklyPlanAsync(teacherId, weeklyplanerId, request);

                // Mapping the result to a structured response
                var response = new
                {
                    result.Id,
                    result.Date,
                    result.StartTime,
                    result.EndTime,
                    result.Topic,
                    result.SubjectId,
                    result.ClassId,
                    result.DivisionId,
                    result.TeacherId
                };

                return Ok(response);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpDelete("delete-weeklyplan/{teacherId}/{weeklyplanerId:int}")]
        public async Task<IActionResult> DeleteTeacherWeeklyPlan([FromRoute] string teacherId, [FromRoute] int weeklyplanerId)
        {

            try
            {
                var result = await _planner.DeleteWeeklyPlanAsync(teacherId, weeklyplanerId);
                return Ok(new { message = result });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}
