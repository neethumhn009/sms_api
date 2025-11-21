using Microsoft.AspNetCore.Mvc;
using SMSystem.Services.Interfaces;

namespace SMSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AdminTransportationViewController : ControllerBase
    {

        private readonly IAdminTransportationView _adminTransportationView;
        public AdminTransportationViewController(IAdminTransportationView adminTransportationView)
        {
            _adminTransportationView = adminTransportationView;
        }

        [HttpGet("get-all-transports/{schoolId:int}")]
        public async Task<IActionResult> GetVehiclesAsync(int schoolId)
        {
            var vehicles = await _adminTransportationView.GetVehiclesAsync(schoolId);
            return Ok(vehicles);

        }
        [HttpGet("get-current-vehicle-details/{schoolId:int}/{vehicleId:int}")]
        public async Task<IActionResult> GetVehicleDetailsAsync([FromRoute] int schoolId, [FromRoute] int vehicleId)
        {
            var vehicles = await _adminTransportationView.GetVehiclesDetailsAsync(schoolId, vehicleId);
            return Ok(vehicles);
        }

        [HttpGet("get-admintransportview-counts/{schoolId:int}")]
        public async Task<IActionResult> GetVehicleCountAsync(int schoolId)
        {
            var count = await _adminTransportationView.GetAdminTransportViewCountAsync(schoolId);
            return Ok(count);
        }
    }
}
