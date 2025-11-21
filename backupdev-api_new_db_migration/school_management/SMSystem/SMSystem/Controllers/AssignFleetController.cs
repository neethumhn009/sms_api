using Microsoft.AspNetCore.Mvc;
using NuGet.Protocol.Core.Types;
using SMSystem.Entity.ModelDTO.vehicleDTO;
using SMSystem.Services.Repository;

namespace SMSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AssignFleetController:ControllerBase
    {
        private readonly AssignfleetRepository _busAssignFleetRepository;

        public AssignFleetController(AssignfleetRepository busAssignFleetRepository)
        {
            _busAssignFleetRepository = busAssignFleetRepository;
        }

        [HttpPost("assign")]
        public async Task<IActionResult> AssignDriverAndCaretaker([FromBody] AssignVehiclesDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var assignment = await _busAssignFleetRepository.AssignDriverAndCaretakerAsync(dto);
                return Ok(assignment);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("get-all")]
        public async Task<IActionResult> GetAllAssignments()
        {
            var assignments = await _busAssignFleetRepository.GetAllBusAssignmentsAsync();
            return Ok(assignments);
        }

        [HttpGet("get/{id}")]
        public async Task<IActionResult> GetAssignmentById(int id)
        {
            var assignment = await _busAssignFleetRepository.GetAssignmentByIdAsync(id);
            if (assignment == null)
                return NotFound(new { message = "Assignment not found." });

            return Ok(assignment);
        }

        [HttpDelete("remove/{id}")]
        public async Task<IActionResult> RemoveAssignment(int id)
        {
            var success = await _busAssignFleetRepository.RemoveAssignmentAsync(id);
            if (!success)
                return NotFound(new { message = "Assignment not found." });

            return Ok(new { message = "Assignment removed successfully." });
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateAssignment(int id, [FromBody] AssignVehiclesDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var updatedAssignment = await _busAssignFleetRepository.UpdateAssignmentAsync(id, dto);
                return Ok(new
                {
                    message = "Assignment updated successfully.",
                    data = updatedAssignment
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

    }
}
