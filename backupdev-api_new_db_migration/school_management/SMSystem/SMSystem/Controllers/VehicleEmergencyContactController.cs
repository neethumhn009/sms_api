using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SMSystem.Entity.ModelDTO.VehicleEmergencyContactDTO;
using SMSystem.Services.Interfaces;
using SMSystem.Services.Mappers;
using SMSystem.Services.Repository;

namespace SMSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VehicleEmergencyContactController : ControllerBase
    {
        private readonly IVehicleEmergencyContactInterface _contactInterface;

        public VehicleEmergencyContactController(IVehicleEmergencyContactInterface contactInterface)
        {
            _contactInterface = contactInterface;
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateVehicleEmergencyContactDto dto)
        {
            var exists = await _contactInterface.ExistsByNumberAsync(dto.Number, dto.SchoolId);
            if (exists)
            {
                return BadRequest(new
                {
                    statusCode = StatusCodes.Status400BadRequest,
                    message = $"A contact with number '{dto.Number}' already exists for this school."
                });
            }
            var entity = VehicleEmergencyContactMapper.ToCreateVehicleEmergencyContactDto(dto);
            var created = await _contactInterface.CreateAsync(entity);
            return Ok(VehicleEmergencyContactMapper.ToGetVehicleEmergencyContactDto(created));
        }

        [HttpGet("school/{schoolId}")]
        public async Task<IActionResult> GetAll([FromRoute] int schoolId)
        {
            var contacts = await _contactInterface.GetAllAsync(schoolId);
            var result = contacts.Select(VehicleEmergencyContactMapper.ToGetVehicleEmergencyContactDto);
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var contact = await _contactInterface.GetByIdAsync(id);
            if (contact == null) return NotFound();
            return Ok(VehicleEmergencyContactMapper.ToGetVehicleEmergencyContactDto(contact));
        }

        [HttpPut]
        public async Task<IActionResult> Update([FromBody] UpdateVehicleEmergencyContactDto dto)
        {
            var contact = await _contactInterface.GetByIdAsync(dto.Id);
            if (contact == null) return NotFound();
            // Check duplicate (excluding current contact)
            var exists = await _contactInterface.ExistsByNumberAsync(dto.Number, dto.SchoolId, dto.Id);
            if (exists)
            {
                return BadRequest(new
                {
                    statusCode = StatusCodes.Status400BadRequest,
                    message = $"A contact with number '{dto.Number}' already exists for this school."
                });
            }

            VehicleEmergencyContactMapper.ToUpdateVehicleEmergencyContactDto(contact, dto);
            var updated = await _contactInterface.UpdateAsync(contact);
            return Ok(VehicleEmergencyContactMapper.ToGetVehicleEmergencyContactDto(updated));
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> SoftDelete(int id)
        {
            var success = await _contactInterface.DeleteAsync(id);
            if (!success) return NotFound();
            return Ok(new { message = "Deleted successfully." });
        }
    }
}
