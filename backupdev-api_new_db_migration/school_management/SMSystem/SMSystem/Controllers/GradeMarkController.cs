using Microsoft.AspNetCore.Mvc;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.ModelDTO.GradeMarkDTO;
using SMSystem.Services.Interfaces;
using SMSystem.Services.Mappers;
using SMSystem.Services.Service.FileServices;

namespace SMSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GradeMarkController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly GradeMarkInterface _GradeMarkInterface;
        private readonly IFileService _fileService;
        public GradeMarkController(ApplicationDbContext context, GradeMarkInterface GradeMarkInterface, IFileService fileInterface)
        {
            _context = context;
            _GradeMarkInterface = GradeMarkInterface;
            _fileService = fileInterface;

        }

        // GET: api/teacher
        [HttpGet("gerAll-grademark")]
        public async Task<IActionResult> GetGradeMarks(int schoolId)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var grademark = await _GradeMarkInterface.GetAllAsync(schoolId);
            var grademarkDto = grademark.Select(s => s.ToGetGradeMark());
            return Ok(grademarkDto);
        }

        // GET: api/teacher/5
        [HttpGet("get-grademark-by-id/{id:int}")]
        public async Task<IActionResult> GetGradeMark(int id)
        {
            /*
             * @ symbol before an identifier is used as an "identifier escape" to allow the use of keywords or other reserved identifiers as variable names, method names, etc.
             * This can be particularly useful when interacting with code or data that uses names that are otherwise reserved in C#
             */
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var txt = await _GradeMarkInterface.GetGradeMarkByIdAsync(id);

            if (txt == null)
            {
                return NotFound(new { message = "No data found" });
            }

            var grademarkDTO = txt.ToGetGradeMark();
            return Ok(grademarkDTO);
        }

        [HttpPost("create-grademark")]
        public async Task<IActionResult> CreateGradeMark([FromBody] CreateGradeMarkDTO grademark)

        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var convertedgrademark = grademark.ToCreateGradeMark();
            var newgrademark = await _GradeMarkInterface.CreateGradeMarkAsync(convertedgrademark);


            if (newgrademark is null) return NotFound(new { message = "Please check the fields are valid" });



            return Ok(newgrademark.ToGetGradeMark());
        }
        [HttpPut("update-grademark/{Id:int}")]
        public async Task<IActionResult> UpdateGradeMark([FromRoute] int Id, [FromBody] CreateGradeMarkDTO @grademarkDto)
        {
            var grademarkModel = @grademarkDto.ToCreateGradeMark();
            var stu = await _GradeMarkInterface.UpdateGradeMarkAsync(Id, grademarkModel);
            if (stu is null) return NotFound(new { message = "No data found" });
            return Ok(stu.ToGetGradeMark());
        }
        // DELETE: api/teacher/5
        [HttpDelete("delete-grademark/{id:int}")]
        public async Task<IActionResult> DeleteGradeMark(int id)
        {
            var cls = await _GradeMarkInterface.DeleteGradeMarkAsync(id);
            if (cls is null) return NotFound(new { message = "No data found" });
            return Ok(new { message = "Grade Deleted" });
        }
    }
}
