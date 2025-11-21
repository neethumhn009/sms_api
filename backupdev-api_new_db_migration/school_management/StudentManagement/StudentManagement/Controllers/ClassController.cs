using Microsoft.AspNetCore.Mvc;
using StudentManagement.DBContext;
using StudentManagement.IRepository;
using StudentManagement.Mappers;
using StudentManagement.ModelsDTO.Class;

namespace StudentManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClassController : ControllerBase
    {
        private readonly ApplicationDBContext _context;
        private readonly IClassRepositroy _classRepo;
        public ClassController(ApplicationDBContext context, IClassRepositroy classRepo)
        {
            _context = context;
            _classRepo = classRepo;
        }


        [HttpGet("get-all-class")]
        public async Task<IActionResult> GetAllCalss() {

            var classes = await _classRepo.GetAllClassAync();

            return Ok(classes);
        }

        [HttpGet("get-class-details/{id}")]
        public async Task<IActionResult> GetClassById (int id)
        {

            var _class = await _classRepo.GetClassById(id);
            if (_class is null) return NotFound("No Data Found");
            
            return Ok(_class);
        }
        [HttpPost("add-class")]
        public async Task<IActionResult> CreateNewClass([FromBody] CreateClassDTO classDto)
        {   
            var classModel = classDto.ToCreateClassDTO();

            await _classRepo.CreateClassAsync(classModel);
            return Ok(classModel);
        }

        [HttpPut("update-class/{id}")]
        public async Task<IActionResult> UpdateClass(int id, [FromBody] CreateClassDTO classDto) {

            var _class = await _classRepo.UpdateClassAsync(id, classDto.ToCreateClassDTO());

            if (_class is null) return NotFound("No Data Found");
            return Ok(_class);

        }
        [HttpDelete("delete-class/{id}")]
        public async Task<IActionResult> DeleteClass(int id)
        {
            var _class  = await _classRepo.DeleteClassAsync(id);
            Console.WriteLine(_class);
            if (_class is null) return NotFound("No Data Found");
            return Ok("Class Deleted!");

        }
    }
}
