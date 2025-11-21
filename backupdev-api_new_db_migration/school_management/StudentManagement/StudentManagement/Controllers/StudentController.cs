
using Microsoft.AspNetCore.Mvc;
using StudentManagement.DBContext;
using StudentManagement.IRepository;
using StudentManagement.Mappers;
using StudentManagement.ModelsDTO;

namespace StudentManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentController : ControllerBase
    {
        private readonly ApplicationDBContext _context;
        private readonly IStudentRepository _studentRepo;

        public StudentController(ApplicationDBContext context, IStudentRepository studentRepo)
        {
            _context = context;
            _studentRepo = studentRepo;
        }

        [HttpGet("get-all-student")]
        public async Task<IActionResult> GetAllStudents() { 
            var students = await _studentRepo.GetAllStudentAsync();
            var studentDto = students.Select(s => s.ToStudentDTO());
            return Ok(studentDto);
        }

        [HttpGet("get-student-details/{id}")]
        public async Task<IActionResult> GetStudentById([FromRoute] int id)
        {

            var student = await _studentRepo.GetStudentByIdAsync(id);

            if (student is null) return NotFound("no data found");

            return Ok(student.ToStudentDTO());

        }

        [HttpPost("add-student")]
        public async Task<IActionResult> CreateNewStudent([FromBody] CreateStudentDTO studentDto) {

            var studentModel = studentDto.ToCreateStudentDTO();

            await _studentRepo.CreateStudentAsync(studentModel);
            return CreatedAtAction(nameof(GetStudentById), new { id = studentModel.Id }, studentModel);


        }

        [HttpPut("update-student/{id}")]
        public async Task<IActionResult> UpdateStudent(int id, [FromBody] UpdateStudentDTO studentDto)
        {

            var studentModel = studentDto.ToUpdateStudentDTO();
            await _studentRepo.UpdateStudentAsync(id,studentDto);
            return Ok(studentModel);

        }

        [HttpDelete("delete-student/{id}")]

        public async Task<IActionResult> DeleteStudent(int id) {

            var student = await _studentRepo.DeleteStudentAsync(id);

            if (student is null) return NotFound("No Data Found");

            return Ok("Student Deleted!");
        }
    }
}
