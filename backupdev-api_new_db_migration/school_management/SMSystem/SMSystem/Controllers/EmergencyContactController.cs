using Microsoft.AspNetCore.Mvc;
using SMSystem.Entity.ModelDTO.EmergencyContactDTO;
using SMSystem.Services.Interfaces;
using SMSystem.Services.Mappers;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace SMSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmergencyContactController : ControllerBase
    {
        private readonly IEmergencyContact _repository;

        public EmergencyContactController(IEmergencyContact repository)
        {
            _repository = repository;
        }
        // GET: api/<EmergencyContactController>
        [HttpGet("get-all-emergencycontacts")]
        public async Task<IActionResult> GetAllEmergencyContacts()
        {
            //List<EmergencyContact> EContacts = new();
            //EContacts = await _repository.GetAllEmergencyContactAsync();
            //return Ok(EContacts);
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var student = await _repository.GetAllEmergencyContactAsync();

            if (student == null)
            {
                return NotFound(new { message = "No data found" });
            }
            var studentDto = student.Select(s => s.ToGetEmergencyContactDTO());
            return Ok(studentDto);
        }

        // GET api/<EmergencyContactController>/5
        [HttpGet("{StudentId:int}")]
        public async Task<IActionResult> GetEmergencyContactsById(int StudentId)
        {

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var stud = await _repository.GetEmergencyContactAsyncIdAsync(StudentId);

            if (stud == null)
            {
                return NotFound(new { message = "No data found" });
            }

            var EcontactDTO = stud.Select(s => s.ToGetEmergencyContactDTO());

            return Ok(EcontactDTO);
        }

        [HttpPost]
        public async Task<IActionResult> CreateStudent([FromBody] CreateEmergencyContactDTO student)

        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var convertedStudent = student.ToCreateEmergencyContactDTO();
            var newEmergencycontact = await _repository.CreateEmergencyContactAsync(convertedStudent);

            //if (newEmergencycontact is null) return NotFound(new { message = "Please check the fields are valid" });

            return Ok(newEmergencycontact.ToGetEmergencyContactDTO());
        }

        // PUT api/<EmergencyContactController>/5
        [HttpPut("update-EmergencyContact/{EmergencyContactId:int}")]
        public async Task<IActionResult> UpdateEmergencyContact([FromRoute] int EmergencyContactId, [FromBody] CreateEmergencyContactDTO EContact)
        {
            var Econtactmodel = EContact.ToCreateEmergencyContactDTO();
            var EcontactData = await _repository.UpdateEmergencyContactAsync(EmergencyContactId, Econtactmodel);

            if (EcontactData is null) return NotFound(new { message = "No data found" });

            return Ok(EcontactData.ToGetEmergencyContactDTO());
        }

        // DELETE api/<EmergencyContactController>/5
        [HttpDelete("delete-Contact/{StudentId:int}")]
        public async Task<IActionResult> DeleteEmergencyContact([FromRoute] int StudentId)
        {
            var EContactData = await _repository.DeleteEmergencyContactAsync(StudentId);
            if (EContactData is null) return NotFound(new { message = "No data found" });

            return Ok(new { message = "Emergency Contact deleted!" });

        }

        // DELETE api/<EmergencyContactController>/5
        [HttpDelete("delete-EmergencyContact/{EmergId:int}")]
        public async Task<IActionResult> DeleteEmergencyByIdContact([FromRoute] int EmergId)
        {
            var EContactData = await _repository.DeleteEmergencyContactByIdAsync(EmergId);
            if (EContactData is null) return NotFound(new { message = "No data found" });

            return Ok(new { message = "Emergency Contact deleted!" });

        }
    }
}
