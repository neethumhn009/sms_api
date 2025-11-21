using Microsoft.AspNetCore.Mvc;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.ModelDTO.ParentCommunicationDTO;
using SMSystem.Entity.Models;
using SMSystem.Services.Interfaces;
using SMSystem.Services.Mappers;
using SMSystem.Services.Service.FileServices;

namespace SMSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ParentCommunicationController : ControllerBase
    {
        private readonly ParentCommunicationInterface _ParentCommunicationInterface;
        public ParentCommunicationController(ApplicationDbContext context, ParentCommunicationInterface ParentCommunicationInterface)
        {

            _ParentCommunicationInterface = ParentCommunicationInterface;

        }

        // GET: api/ParentCommunications
        [HttpGet]
        public async Task<IActionResult> GetParentCommunications()
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var ParentCommunication = await _ParentCommunicationInterface.GetAllParentCommunicationAsync();

            var ParentCommunicationDto = ParentCommunication.Select(s => s.ToGetParentCommunication()).ToList();
            return Ok(ParentCommunicationDto);
        }


        [HttpGet("get-ParentCommunication/{ParentCommunicationId:int}")]
        public async Task<IActionResult> GetParentCommunications([FromRoute] int ParentCommunicationId)
        {

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var stud = await _ParentCommunicationInterface.GetParentCommunicationByIdAsync(ParentCommunicationId);
            if (stud == null)
            {
                return NotFound(new { message = "No data found" });
            }





            var ParentCommunicationDTO = stud.ToGetParentCommunication();

            return Ok(ParentCommunicationDTO);
        }


        //[HttpGet("get-ParentCommunicationsByteacher/{teacherId}")]
        //public async Task<IActionResult> GetParentCommunicationsbyclassteacher(string teacherId)
        //{
        //    if (!ModelState.IsValid)
        //    {
        //        return BadRequest(ModelState);
        //    }
        //    var ParentCommunication = await _ParentCommunicationInterface.GetParentCommunicationByTeacherIdAsync(teacherId);

        //    var ParentCommunicationDto = ParentCommunication.Select(s => s.ToGetParentCommunication()).ToList();
        //    return Ok(ParentCommunicationDto);
        //}
        [HttpPost("create-GetParentCommunication")]
        public async Task<IActionResult> CreateParentCommunication([FromBody] CreateParentCommunicationDTO ParentCommunicationDto)
        {
            // Convering the response data into DTO for overposting or restricting the data for client
            // return tuype of the ToCreateClassesDTO Mapper is Class(Model)
            var ParentCommunicationModel = ParentCommunicationDto.ToCreateParentCommunication();

            await _ParentCommunicationInterface.CreateParentCommunicationAsync(ParentCommunicationModel); // Passing the converted model into ClassRepository

            return Ok(ParentCommunicationModel.ToGetParentCommunication()); //return the Created Object
        }
        // PUT: api/Classes/5
        [HttpPut("update-GetParentCommunication/{id:int}")]
        public async Task<IActionResult> UpdateParentCommunication(int id, CreateParentCommunicationDTO @ParentCommunication)
        {
            // for both update and create Using the same body format
            var clsModel = @ParentCommunication.ToCreateParentCommunication();
            var clas = await _ParentCommunicationInterface.UpdateParentCommunicationAsync(id, clsModel);
            if (clas == null) return NotFound(new { message = "No data found" });

            return Ok(clas.ToGetParentCommunication());

        }

    }
}
