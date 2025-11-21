using Microsoft.AspNetCore.Mvc;
using SMSystem.Entity.Models;
using SMSystem.Services.Interfaces;
using SMSystem.Services.Repository;

namespace SMSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TeacherMarkController : ControllerBase
    {
        private readonly TeacherMarkRepository _markRepository;
        public TeacherMarkController(TeacherMarkRepository markRepository)
        {
            _markRepository = markRepository;
        }
        [HttpGet("teacher/{teacherId}")]
        public async Task<IActionResult> GetMarksByTeacher(string teacherId)
        {
            var marks = await _markRepository.GetMarksByTeacherId(teacherId);
            return Ok(marks);
        }
        [HttpGet("search")]
        public async Task<IActionResult> GetMarksByFilters([FromQuery] int classId, [FromQuery] int divisionId, [FromQuery] int examId, [FromQuery] int subjectId)
        {
            var marks = await _markRepository.GetMarksByFilters(classId, divisionId, examId, subjectId);
            return Ok(marks);
        }
        [HttpPut("edit")]
        public async Task<IActionResult> UpdateMarks([FromBody] TeacherMarks studentMark)
        {
            var result = await _markRepository.UpdateMarks(studentMark);

            if (result == "Unauthorized")
            {
                return Forbid("You are not assigned to this subject.");
            }
            else if (result == "Invalid Marks")
            {
                return BadRequest(new { message = "Invalid marks entered. Please ensure marks do not exceed the maximum limit." });
            }

            return Ok(new { message = "Marks updated successfully" });
        }


    }
}
