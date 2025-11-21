using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using SMSystem.Entity.ModelDTO.AttendanceDeviceDTO;
using SMSystem.Services.Interfaces;

namespace SMSystem.Controllers
{
    /// <summary>
    /// Controller for managing RFID attendance devices
    /// Provides endpoints for CRUD operations on attendance devices
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class AttendanceDeviceController : ControllerBase
    {
        #region Private Fields

        private readonly IRfidDeviceRepository _rfidDeviceRepository;
        private readonly ILogger<AttendanceDeviceController> _logger;

        #endregion

        #region Constructor

        /// <summary>
        /// Initializes a new instance of the AttendenceDeviceController
        /// </summary>
        /// <param name="rfidDeviceRepository">Repository for RFID device operations</param>
        /// <param name="logger">Logger for tracking controller operations</param>
        /// <exception cref="ArgumentNullException">Thrown when repository or logger is null</exception>
        public AttendanceDeviceController(
            IRfidDeviceRepository rfidDeviceRepository,
            ILogger<AttendanceDeviceController> logger)
        {
            _rfidDeviceRepository = rfidDeviceRepository ?? throw new ArgumentNullException(nameof(rfidDeviceRepository));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        #endregion

        #region Public Endpoints

        /// <summary>
        /// Creates a new RFID attendance device
        /// </summary>
        /// <param name="request">Device creation request containing device details</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>Created device details</returns>
        /// <response code="201">Device created successfully</response>
        /// <response code="400">Invalid request data</response>
        /// <response code="409">Device ID already exists</response>
        /// <response code="500">Internal server error</response>
        [HttpPost]
        [ProducesResponseType(typeof(AttendanceDeviceResponse), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> CreateDevice(
            [FromBody] AttendanceDeviceCreateRequest request,
            CancellationToken cancellationToken = default)
        {
            try
            {
                _logger.LogInformation("POST /api/AttendenceDevice - Creating new device with DeviceId: {DeviceId}",
                    request?.DeviceId);

                if (request == null)
                {
                    _logger.LogWarning("POST /api/AttendenceDevice - Request body is null");
                    return BadRequest(new
                    {
                        success = false,
                        message = "Request body cannot be null",
                        statusCode = "400"
                    });
                }

                var result = await _rfidDeviceRepository.AddRfidDevice(request, cancellationToken);

                if (!result.Success)
                {
                    _logger.LogWarning("POST /api/AttendenceDevice - Failed to create device: {Message}", result.Message);
                    return StatusCode(int.Parse(result.StatusCode ?? "400"), result);
                }

                _logger.LogInformation("POST /api/AttendenceDevice - Device created successfully with ID: {Id}",
                    result.Data?.Id);

                return StatusCode(StatusCodes.Status201Created, result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "POST /api/AttendenceDevice - Unexpected error occurred");
                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    success = false,
                    message = "An unexpected error occurred while creating the device",
                    statusCode = "500"
                });
            }
        }

        /// <summary>
        /// Retrieves all RFID attendance devices
        /// </summary>
        /// <returns>List of all active devices</returns>
        /// <response code="200">Devices retrieved successfully</response>
        /// <response code="500">Internal server error</response>
        [HttpGet("{schoolId:int}")]
        [ProducesResponseType(typeof(IEnumerable<AttendanceDeviceResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetAllDevices([FromRoute] int schoolId, CancellationToken cancellationToken)
        {
            try
            {
                _logger.LogInformation("GET /api/AttendenceDevice - Retrieving all devices");

                var result = await _rfidDeviceRepository.GetAllRfidDevices(schoolId, cancellationToken);

                if (!result.Success)
                {
                    _logger.LogWarning("GET /api/AttendenceDevice - Failed to retrieve devices: {Message}", result.Message);
                    return StatusCode(int.Parse(result.StatusCode ?? "500"), result);
                }

                _logger.LogInformation("GET /api/AttendenceDevice - Retrieved {Count} devices",
                    result.Data?.Count() ?? 0);

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "GET /api/AttendenceDevice - Unexpected error occurred");
                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    success = false,
                    message = "An unexpected error occurred while retrieving devices",
                    statusCode = "500"
                });
            }
        }

        /// <summary>
        /// Retrieves a specific RFID attendance device by ID
        /// </summary>
        /// <param name="id">The unique identifier of the device</param>
        /// <returns>Device details</returns>
        /// <response code="200">Device retrieved successfully</response>
        /// <response code="400">Invalid ID format</response>
        /// <response code="404">Device not found</response>
        /// <response code="500">Internal server error</response>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(AttendanceDeviceResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetDeviceById(Guid id)
        {
            try
            {
                _logger.LogInformation("GET /api/AttendenceDevice/{Id} - Retrieving device", id);

                var result = await _rfidDeviceRepository.GetRfidDeviceById(id);

                if (!result.Success)
                {
                    _logger.LogWarning("GET /api/AttendenceDevice/{Id} - Failed: {Message}", id, result.Message);
                    return StatusCode(int.Parse(result.StatusCode ?? "404"), result);
                }

                _logger.LogInformation("GET /api/AttendenceDevice/{Id} - Device retrieved successfully", id);

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "GET /api/AttendenceDevice/{Id} - Unexpected error occurred", id);
                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    success = false,
                    message = "An unexpected error occurred while retrieving the device",
                    statusCode = "500"
                });
            }
        }

        /// <summary>
        /// Updates an existing RFID attendance device
        /// </summary>
        /// <param name="request">Device update request containing updated details</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>Updated device details</returns>
        /// <response code="200">Device updated successfully</response>
        /// <response code="400">Invalid request data</response>
        /// <response code="404">Device not found</response>
        /// <response code="409">Device ID conflict or concurrency issue</response>
        /// <response code="500">Internal server error</response>
        [HttpPut]
        [ProducesResponseType(typeof(AttendanceDeviceResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> UpdateDevice(
            [FromBody] AttendanceDeviceUpdateRequest request,
            CancellationToken cancellationToken = default)
        {
            try
            {
                _logger.LogInformation("PUT /api/AttendenceDevice - Updating device with ID: {Id}", request?.Id);

                if (request == null)
                {
                    _logger.LogWarning("PUT /api/AttendenceDevice - Request body is null");
                    return BadRequest(new
                    {
                        success = false,
                        message = "Request body cannot be null",
                        statusCode = "400"
                    });
                }

                var result = await _rfidDeviceRepository.UpdateRfidDevice(request, cancellationToken);

                if (!result.Success)
                {
                    _logger.LogWarning("PUT /api/AttendenceDevice - Failed to update device {Id}: {Message}",
                        request.Id, result.Message);
                    return StatusCode(int.Parse(result.StatusCode ?? "400"), result);
                }

                _logger.LogInformation("PUT /api/AttendenceDevice - Device {Id} updated successfully", request.Id);

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "PUT /api/AttendenceDevice - Unexpected error occurred");
                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    success = false,
                    message = "An unexpected error occurred while updating the device",
                    statusCode = "500"
                });
            }
        }

        /// <summary>
        /// Updates the status of an RFID attendance device (activate/deactivate)
        /// </summary>
        /// <param name="request">Status update request containing device ID and new status</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>Updated device details</returns>
        /// <response code="200">Device status updated successfully</response>
        /// <response code="400">Invalid request data</response>
        /// <response code="404">Device not found</response>
        /// <response code="500">Internal server error</response>
        [HttpPut("status")]
        [ProducesResponseType(typeof(AttendanceDeviceResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> UpdateDeviceStatus(
            [FromBody] AttendanceDeviceStatusRequest request,
            CancellationToken cancellationToken = default)
        {
            try
            {
                _logger.LogInformation("PATCH /api/AttendenceDevice/status - Updating device {Id} status to {Status}",
                    request?.Id, request?.Status);

                if (request == null)
                {
                    _logger.LogWarning("PATCH /api/AttendenceDevice/status - Request body is null");
                    return BadRequest(new
                    {
                        success = false,
                        message = "Request body cannot be null",
                        statusCode = "400"
                    });
                }

                var result = await _rfidDeviceRepository.UpdateRfidDeviceStatus(request, cancellationToken);

                if (!result.Success)
                {
                    _logger.LogWarning("PATCH /api/AttendenceDevice/status - Failed to update status for device {Id}: {Message}",
                        request.Id, result.Message);
                    return StatusCode(int.Parse(result.StatusCode ?? "400"), result);
                }

                _logger.LogInformation("PATCH /api/AttendenceDevice/status - Device {Id} status updated successfully",
                    request.Id);

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "PATCH /api/AttendenceDevice/status - Unexpected error occurred");
                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    success = false,
                    message = "An unexpected error occurred while updating the device status",
                    statusCode = "500"
                });
            }
        }

        #endregion
    }
}