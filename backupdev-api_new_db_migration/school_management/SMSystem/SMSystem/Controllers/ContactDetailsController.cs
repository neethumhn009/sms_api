
using Microsoft.AspNetCore.Mvc;
using SMSystem.Entity.ModelDTO.StudentDTO;
using SMSystem.Services.Interfaces;
using SMSystem.Services.Mappers;

namespace SMSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ContactDetailsController : ControllerBase
    {
        private readonly StudentInterface _studentInterface;
        public ContactDetailsController(StudentInterface studentInterface)
        {
            _studentInterface = studentInterface;
        }
        [HttpPut("add-contact-details/{StudentId:int}")]
        public async Task<IActionResult> AddContactDeatils([FromRoute] int StudentId, [FromBody] CreateConteactDetailsDTO student)
        {
            var contactModel = student.ToCreateContactDetails();
            var stu = await _studentInterface.AddContactDetailsAsync(StudentId, contactModel);
            if (stu is null) return NotFound(new { message = "No data found" });

            return Ok(stu.ToGetStudent());
        }

    }

}
