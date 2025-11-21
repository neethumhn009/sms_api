using Microsoft.AspNetCore.Mvc;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.ModelDTO.TeacherCommunicationDTO;
using SMSystem.Services.Interfaces;
using SMSystem.Services.Mappers;

namespace SMSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TeacherCommunicationController : ControllerBase
    {
        private readonly TeacherCommunicationInterface _TeacherCommunicationInterface;
        public TeacherCommunicationController(ApplicationDbContext context, TeacherCommunicationInterface TeacherCommunicationInterface)
        {

            _TeacherCommunicationInterface = TeacherCommunicationInterface;

        }

        // GET: api/TeacherCommunications
        [HttpGet]
        public async Task<IActionResult> GetTeacherCommunications()
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var TeacherCommunication = await _TeacherCommunicationInterface.GetAllTeacherCommunicationAsync();

            var TeacherCommunicationDto = TeacherCommunication.Select(s => s.ToGetTeacherCommunication()).ToList();
            return Ok(TeacherCommunicationDto);
        }


        [HttpGet("get-TeacherCommunication/{TeacherCommunicationId:int}")]
        public async Task<IActionResult> GetTeacherCommunications([FromRoute] int TeacherCommunicationId)
        {

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var stud = await _TeacherCommunicationInterface.GetTeacherCommunicationByIdAsync(TeacherCommunicationId);
            if (stud == null)
            {
                return NotFound(new { message = "No data found" });
            }

            var TeacherCommunicationDTO = stud.ToGetTeacherCommunication();

            return Ok(TeacherCommunicationDTO);
        }


        //[HttpGet("get-TeacherCommunicationsByteacher/{teacherId}")]
        //public async Task<IActionResult> GetTeacherCommunicationsbyclassteacher(string parentId)
        //{
        //    if (!ModelState.IsValid)
        //    {
        //        return BadRequest(ModelState);
        //    }
        //    var TeacherCommunication = await _TeacherCommunicationInterface.GetTeacherCommunicationByParentIdAsync(parentId);

        //    var TeacherCommunicationDto = TeacherCommunication.Select(s => s.ToGetTeacherCommunication()).ToList();
        //    return Ok(TeacherCommunicationDto);
        //}
        [HttpPost("create-GetTeacherCommunication")]
        public async Task<IActionResult> CreateTeacherCommunication([FromBody] CreateTeacherCommunicationDTO TeacherCommunicationDto)
        {
            // Convering the response data into DTO for overposting or restricting the data for client
            // return tuype of the ToCreateClassesDTO Mapper is Class(Model)
            var TeacherCommunicationModel = TeacherCommunicationDto.ToCreateTeacherCommunication();

            await _TeacherCommunicationInterface.CreateTeacherCommunicationAsync(TeacherCommunicationModel); // Passing the converted model into ClassRepository

            return Ok(TeacherCommunicationModel.ToGetTeacherCommunication()); //return the Created Object
        }
        // PUT: api/Classes/5
        [HttpPut("update-GetTeacherCommunication/{id:int}")]
        public async Task<IActionResult> UpdateTeacherCommunication(int id, CreateTeacherCommunicationDTO @TeacherCommunication)
        {
            // for both update and create Using the same body format 
            var clsModel = @TeacherCommunication.ToCreateTeacherCommunication();
            var clas = await _TeacherCommunicationInterface.UpdateTeacherCommunicationAsync(id, clsModel);
            if (clas == null) return NotFound(new { message = "No data found" });

            return Ok(clas.ToGetTeacherCommunication());

        }
    }
}
