using Microsoft.AspNetCore.Mvc;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.ModelDTO.DeviceManagementDTO;
using SMSystem.Services.Interfaces;
using SMSystem.Services.Mappers;

namespace SMSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DeviceManagementController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly DeviceManagementInterface _DeviceManagementInterface;
        public DeviceManagementController(ApplicationDbContext context, DeviceManagementInterface DeviceManagementInterface)
        {
            _context = context;
            _DeviceManagementInterface = DeviceManagementInterface;

        }

        // GET: api/DeviceManagementes
        [HttpGet("get-all-DeviceManagement/{schoolId:int}")]
        public async Task<IActionResult> GetDeviceManagementes([FromRoute] int schoolId)
        {
            var DeviceManagementes = await _DeviceManagementInterface.GetAllAsync(schoolId);
            var DeviceManagementDTO = DeviceManagementes.Select(c => c.ToGetDeviceManagementDTO());

            return Ok(DeviceManagementDTO);
        }

        // GET: api/DeviceManagementes/5
        [HttpGet("get-DeviceManagement-by-id/{id:int}")]
        public async Task<IActionResult> GetDeviceManagement(int id)
        {

            var @DeviceManagement = await _DeviceManagementInterface.GetDeviceManagementByIdAsync(id);
            if (@DeviceManagement == null)
            {
                return NotFound(new { message = "No data found" });
            }
            var DeviceManagementDTO = @DeviceManagement.ToGetDeviceManagementDTO();

            return Ok(DeviceManagementDTO);
        }

        // POST: api/DeviceManagementes
        [HttpPost("create-DeviceManagement")]
        public async Task<IActionResult> CreateDeviceManagement([FromBody] CreateDeviceManagementDTO DeviceManagementDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var student = await _context.vehicles.FindAsync(DeviceManagementDto.VehicleId);
                if (student == null)
                {
                    return NotFound(new { message = "Vechicle not found." });
                }


                // Convert the DTO to the model
                var DeviceManagementModel = DeviceManagementDto.ToCreateDeviceManagementDTO();

                // Create the DeviceManagement record
                await _DeviceManagementInterface.CreateDeviceManagementAsync(DeviceManagementModel);

                return Ok(DeviceManagementModel.ToGetDeviceManagementDTO());
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { message = ex.Message });
            }
        }

        // PUT: api/DeviceManagementes/5
        [HttpPut("update-DeviceManagement/{id:int}")]
        public async Task<IActionResult> UpdateDeviceManagement(int id, CreateDeviceManagementDTO @DeviceManagement)
        {
            try
            {
                var clsModel = @DeviceManagement.ToCreateDeviceManagementDTO();
                var clas = await _DeviceManagementInterface.UpdateDeviceManagementAsync(id, clsModel);
                if (clas == null) return NotFound(new { message = "No Data Found" });

                return Ok(clas.ToGetDeviceManagementDTO());
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (ArgumentException ex)  // Catch IMEI validation errors
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception)
            {
                return StatusCode(500, new { message = "An unexpected error occurred." });
            }
        }
        // DELETE: api/DeviceManagementes/5
        [HttpDelete("delete-DeviceManagement/{id:int}")]
        public async Task<IActionResult> DeleteDeviceManagement(int id)
        {
            var cls = await _DeviceManagementInterface.DeleteDeviceManagementAsync(id);
            if (cls is null) return NotFound(new { message = "No Data Found" });
            return Ok(new { message = cls });
        }
    }
}
