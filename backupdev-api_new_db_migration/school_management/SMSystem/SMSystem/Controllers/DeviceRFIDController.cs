using Humanizer;
using Microsoft.AspNetCore.Mvc;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.ModelDTO.DeviceRFIDDTO;
using SMSystem.Entity.Models.Shared;
using SMSystem.Services.Interfaces;
using SMSystem.Services.Mappers;
using SMSystem.Services.Service.FileServices;


namespace SMSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DeviceRFIDController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly DeviceRFIDInterface _DeviceRFIDInterface;
        private readonly IFileService _fileService;
        private readonly ILogger<DeviceRFIDController> _logger;
        private readonly IDeviceAuthorizationRepository _deviceAuthorizationRepository;

        public DeviceRFIDController(ApplicationDbContext context,
            DeviceRFIDInterface DeviceRFIDInterface,
            IFileService fileService,
            ILogger<DeviceRFIDController> logger, IDeviceAuthorizationRepository deviceAuthorizationRepository)
        {
            _context = context;
            _DeviceRFIDInterface = DeviceRFIDInterface;
            _fileService = fileService;
            _logger = logger;
            _deviceAuthorizationRepository = deviceAuthorizationRepository;
        }

        [HttpGet("get-all")]
        public async Task<IActionResult> GetAllDeviceRFIDs()
        {
            var deviceRFIDs = await _DeviceRFIDInterface.GetAllAsync();
            var dto = deviceRFIDs.Select(r => r.ToGetDeviceRFIDDTO());
            return Ok(dto);
        }

        [HttpGet("get-by-id/{id:int}")]
        public async Task<IActionResult> GetDeviceRFIDById(int id)
        {
            var deviceRFID = await _DeviceRFIDInterface.GetDeviceRFIDByIdAsync(id);
            if (deviceRFID == null)
                return NotFound(new { message = "No data found" });

            var dto = deviceRFID.ToGetDeviceRFIDDTO();
            return Ok(dto);
        }

        [HttpPost("create")]
        public async Task<IActionResult> CreateDeviceRFID([FromForm] AuthorizeRFIDRequestDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var device = await _context.DeviceManagement.FindAsync(dto.DeviceId);
                if (device == null)
                    return NotFound(new { message = "Device not found." });

                var vehicle = await _context.vehicles.FindAsync(dto.VehicleId);
                if (vehicle == null)
                    return NotFound(new { message = "Vehicle not found." });
                var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".pdf" };
                string folder = $"device-rfid-uploads/device-{dto.DeviceId}-{DateTime.UtcNow:yyyyMMddHHmmss}";

                string? filePath = null;
                if (dto.FileUpload != null)
                {
                    var saved = await _fileService.SaveFileAsync(dto.FileUpload, allowedExtensions, folder);
                    if (saved == null)
                    {
                        _logger.LogWarning("Invalid file format: {FileName}", dto.FileUpload.FileName);
                        return BadRequest(new { message = "Invalid file format." });
                    }

                    filePath = $"/Uploads/{folder}/{saved}";
                }

                var model = dto.ToCreateDeviceRFIDDTO();
                model.FileUpload = filePath;
                var created = await _DeviceRFIDInterface.CreateDeviceRFIDAsync(model);

                return Ok(created.ToGetDeviceRFIDDTO());
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }

        [HttpPut("update/{id:int}")]
        public async Task<IActionResult> UpdateDeviceRFID(int id, [FromForm] AuthorizeRFIDRequestDto dto)
        {
            try
            {
                var model = dto.ToCreateDeviceRFIDDTO();
                var updated = await _DeviceRFIDInterface.UpdateDeviceRFIDAsync(id, model);

                if (updated == null)
                    return NotFound(new { message = "No data found for update." });

                return Ok(updated.ToGetDeviceRFIDDTO());
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }

        [HttpDelete("delete/{id:int}")]
        public async Task<IActionResult> DeleteDeviceRFID(int id)
        {
            var deletedMessage = await _DeviceRFIDInterface.DeleteDeviceRFIDAsync(id);
            if (deletedMessage == null)
                return NotFound(new { message = "No data found to delete." });

            return Ok(new { message = deletedMessage });
        }



        [HttpPost("authorize-rfids")]
        public async Task<IActionResult> AuthorizeRFIDs([FromBody] DeviceAuthorizatioRequest request, CancellationToken cancellationToken)
        {
            var response = await _deviceAuthorizationRepository.DeviceAuthorizationAsync(request, cancellationToken);

            return Ok(response);
        }

        [HttpPost("deauthorize-rfids")]
        public async Task<IActionResult> DeAuthorizeRFIDs([FromForm] DeAuthorizeRFIDRequestDto request)
        {
            try
            {
                var allowedExtensions = new[] { ".csv" };
                string folder = $"device-rfid-uploads/device-{request.DeviceId}-{DateTime.UtcNow:yyyyMMddHHmmss}";

                if (request.FileUpload != null)
                {
                    var saved = await _fileService.SaveFileAsync(request.FileUpload, allowedExtensions, folder);
                    if (saved == null)
                        return BadRequest(new { message = "Invalid file format." });
                }

                var rfidList = await ParseRFIDsAsync(request.FileUpload, request.CommaSeparatedRFIDs);
                var result = await _DeviceRFIDInterface.DeAuthorizeRFIDsAsync(request, rfidList);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deauthorizing RFIDs");
                return StatusCode(500, "Internal Server Error");
            }
        }

        [HttpPost("check-rfid-status")]
        public async Task<IActionResult> CheckRFIDStatus([FromForm] CheckRFIDStatusRequestDto request)
        {
            try
            {
                var allowedExtensions = new[] { ".csv" };
                string folder = $"device-rfid-uploads/device-{request.DeviceId}-{DateTime.UtcNow:yyyyMMddHHmmss}";

                if (request.FileUpload != null)
                {
                    var saved = await _fileService.SaveFileAsync(request.FileUpload, allowedExtensions, folder);
                    if (saved == null)
                        return BadRequest(new { message = "Invalid file format." });
                }

                var rfidList = await ParseRFIDsAsync(request.FileUpload, request.CommaSeparatedRFIDs);
                var result = await _DeviceRFIDInterface.CheckRFIDStatusAsync(request, rfidList);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error checking RFID status");
                return StatusCode(500, "Internal Server Error");
            }
        }



        [HttpGet("rfids")]
        public async Task<IActionResult> GetAllRFIDs()
        {
            try
            {
                var result = await _DeviceRFIDInterface.GetAllRfidAsync();
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting RFID list");
                return StatusCode(500, "Internal Server Error");
            }
        }

        private async Task<List<string>> ParseRFIDsAsync(IFormFile? fileUpload, string? commaSeparated)
        {
            string rawContent = string.Empty;

            if (fileUpload != null)
            {
                using var reader = new StreamReader(fileUpload.OpenReadStream());
                rawContent = await reader.ReadToEndAsync();
            }
            else if (!string.IsNullOrWhiteSpace(commaSeparated))
            {
                rawContent = commaSeparated;
            }

            var rfidList = rawContent
                .Split(new[] { ',', '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(r => r.Trim())
                .Where(r => !string.IsNullOrWhiteSpace(r))
                .Distinct()
                .ToList();

            return rfidList;
        }


    }
}
