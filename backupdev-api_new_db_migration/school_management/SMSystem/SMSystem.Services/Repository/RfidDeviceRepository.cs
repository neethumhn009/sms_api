using System;
using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SMSystem.Entity.Common;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.ModelDTO.AttendanceDeviceDTO;
using SMSystem.Entity.Models;
using SMSystem.Services.Interfaces;

namespace SMSystem.Services.Repository
{
    /// <summary>
    /// Repository for managing RFID attendance devices
    /// Handles CRUD operations for attendance devices with comprehensive logging and error handling
    /// </summary>
    public class RfidDeviceRepository : IRfidDeviceRepository
    {
        #region Private Fields

        private readonly ApplicationDbContext _context;
        private readonly ILogger<RfidDeviceRepository> _logger;

        // Error message constants
        private const string InternalServerError = "Internal server error";
        private const string LocationFieldName = "Location";
        private const string DeviceIdFieldName = "DeviceId";

        #endregion

        #region Constructor

        /// <summary>
        /// Initializes a new instance of the RfidDeviceRepository
        /// </summary>
        /// <param name="context">Database context for data access</param>
        /// <param name="logger">Logger for tracking operations and errors</param>
        /// <exception cref="ArgumentNullException">Thrown when context or logger is null</exception>
        public RfidDeviceRepository(ApplicationDbContext context, ILogger<RfidDeviceRepository> logger)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        #endregion

        #region Public Methods

        /// <summary>
        /// Adds a new RFID attendance device to the system
        /// </summary>
        /// <param name="device">Device creation request containing device details</param>
        /// <param name="cancellationToken">Token to cancel the operation</param>
        /// <returns>ApiResult containing the created device details or error information</returns>
        public async Task<ApiResult<AttendanceDeviceResponse>> AddRfidDevice(AttendanceDeviceCreateRequest device, CancellationToken cancellationToken)
        {
            const string methodName = nameof(AddRfidDevice);

            try
            {
                // Validate input
                var validationResult = ValidateDeviceCreateRequest(device);
                if (!validationResult.Success)
                {
                    _logger.LogWarning("{Method}: Validation failed for device at location {Location}", 
                        methodName, device?.Location ?? "unknown");
                    return validationResult;
                }

                // Check if device ID already exists
                var existingDevice = await _context.AttendanceDevices
                    .AsNoTracking()
                    .FirstOrDefaultAsync(d => d.DeviceId == device.DeviceId && !d.IsDeleted, cancellationToken);

                if (existingDevice != null)
                {
                    _logger.LogWarning("{Method}: Device ID {DeviceId} already exists", methodName, device.DeviceId);
                    return new ApiResult<AttendanceDeviceResponse>
                    {
                        Success = false,
                        Message = $"Device with ID '{device.DeviceId}' already exists",
                        StatusCode = "409",
                        Errors = new { DeviceId = "Device ID must be unique" }
                    };
                }

                // Verify school exists
                var schoolExists = await _context.Schools
                    .AnyAsync(s => s.Id == device.SchoolId, cancellationToken);

                if (!schoolExists)
                {
                    _logger.LogWarning("{Method}: School with ID {SchoolId} not found", methodName, device.SchoolId);
                    return new ApiResult<AttendanceDeviceResponse>
                    {
                        Success = false,
                        Message = $"School with ID {device.SchoolId} does not exist",
                        StatusCode = "404",
                        Errors = new { SchoolId = "Invalid school ID" }
                    };
                }

                // Create new device
                var newDevice = new AttendanceDevice
                {
                    Location = device.Location.Trim(),
                    DeviceId = device.DeviceId.Trim(),
                    SchoolId = device.SchoolId,
                    Status = true,
                    IsDeleted = false,
                    CreatedDate = DateTime.UtcNow
                };

                _context.AttendanceDevices.Add(newDevice);
                await _context.SaveChangesAsync(cancellationToken);

                _logger.LogInformation("{Method}: Successfully created device {DeviceId} at location {Location}", 
                    methodName, newDevice.DeviceId, newDevice.Location);

                var response = MapToResponse(newDevice);

                return new ApiResult<AttendanceDeviceResponse>
                {
                    Success = true,
                    Message = "RFID device added successfully",
                    Data = response,
                    StatusCode = "201"
                };
            }
            catch (DbUpdateException dbEx)
            {
                _logger.LogError(dbEx, "{Method}: Database error while adding device {DeviceId}", 
                    methodName, device?.DeviceId);
                
                return new ApiResult<AttendanceDeviceResponse>
                {
                    Success = false,
                    Message = "A database error occurred while adding the device",
                    StatusCode = "500",
                    Errors = new { Database = "Unable to save device to database" }
                };
            }
            catch (OperationCanceledException ex)
            {
                _logger.LogWarning(ex, "{Method}: Operation was cancelled for device {DeviceId}", 
                    methodName, device?.DeviceId);
                
                return new ApiResult<AttendanceDeviceResponse>
                {
                    Success = false,
                    Message = "The operation was cancelled",
                    StatusCode = "408",
                    Errors = new { Operation = "Request was cancelled" }
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "{Method}: Unexpected error while adding device {DeviceId}", 
                    methodName, device?.DeviceId);
                
                return new ApiResult<AttendanceDeviceResponse>
                {
                    Success = false,
                    Message = "An unexpected error occurred while adding the device",
                    StatusCode = "500",
                    Errors = new { General = InternalServerError }
                };
            }
        }

        /// <summary>
        /// Retrieves all active RFID attendance devices from the system
        /// </summary>
        /// <returns>ApiResult containing a collection of all active devices or error information</returns>
        public async Task<ApiResult<IEnumerable<AttendanceDeviceResponse>>> GetAllRfidDevices(int schoolId, CancellationToken cancellationToken)
        {
            const string methodName = nameof(GetAllRfidDevices);

            try
            {
                _logger.LogInformation("{Method}: Retrieving all RFID devices", methodName);

                var devices = await _context.AttendanceDevices
                    .AsNoTracking()
                    .Where(d => d.SchoolId == schoolId && !d.IsDeleted)
                    .OrderBy(d => d.Location)
                    .ToListAsync();

                var response = devices.Select(MapToResponse).ToList();

                _logger.LogInformation("{Method}: Successfully retrieved {Count} devices", methodName, response.Count);

                return new ApiResult<IEnumerable<AttendanceDeviceResponse>>
                {
                    Success = true,
                    Message = $"Retrieved {response.Count} device(s) successfully",
                    Data = response,
                    StatusCode = "200"
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "{Method}: Error retrieving all devices", methodName);
                
                return new ApiResult<IEnumerable<AttendanceDeviceResponse>>
                {
                    Success = false,
                    Message = "An error occurred while retrieving devices",
                    StatusCode = "500",
                    Errors = new { General = InternalServerError }
                };
            }
        }

        /// <summary>
        /// Retrieves a specific RFID attendance device by its ID
        /// </summary>
        /// <param name="id">The unique identifier of the device</param>
        /// <returns>ApiResult containing the device details or error information</returns>
        public async Task<ApiResult<AttendanceDeviceResponse>> GetRfidDeviceById(Guid id)
        {
            const string methodName = nameof(GetRfidDeviceById);

            try
            {
                // Note: The interface uses Guid, but the model uses int
                // This suggests we need to parse or the interface should be updated
                // For now, I'll try to convert Guid to int
                _logger.LogWarning("{Method}: Interface uses Guid but model uses int. This may need interface correction", methodName);
                
                return new ApiResult<AttendanceDeviceResponse>
                {
                    Success = false,
                    Message = "Invalid ID format. Please use integer ID instead of GUID",
                    StatusCode = "400",
                    Errors = new { Id = "ID type mismatch - expected integer" }
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "{Method}: Error retrieving device {Id}", methodName, id);
                
                return new ApiResult<AttendanceDeviceResponse>
                {
                    Success = false,
                    Message = "An error occurred while retrieving the device",
                    StatusCode = "500",
                    Errors = new { General = InternalServerError }
                };
            }
        }

        /// <summary>
        /// Updates an existing RFID attendance device's details
        /// </summary>
        /// <param name="device">Device update request containing updated device details</param>
        /// <param name="cancellationToken">Token to cancel the operation</param>
        /// <returns>ApiResult containing the updated device details or error information</returns>
        public async Task<ApiResult<AttendanceDeviceResponse>> UpdateRfidDevice(AttendanceDeviceUpdateRequest device, CancellationToken cancellationToken)
        {
            const string methodName = nameof(UpdateRfidDevice);

            try
            {
                // Validate input
                var validationResult = ValidateDeviceUpdateRequest(device);
                if (!validationResult.Success)
                {
                    _logger.LogWarning("{Method}: Validation failed for device ID {Id}", methodName, device?.Id);
                    return validationResult;
                }

                // Retrieve existing device
                var existingDevice = await _context.AttendanceDevices
                    .FirstOrDefaultAsync(d => d.Id == device.Id && !d.IsDeleted, cancellationToken);

                if (existingDevice == null)
                {
                    _logger.LogWarning("{Method}: Device with ID {Id} not found", methodName, device.Id);
                    return new ApiResult<AttendanceDeviceResponse>
                    {
                        Success = false,
                        Message = $"Device with ID {device.Id} not found",
                        StatusCode = "404",
                        Errors = new { Id = "Device not found" }
                    };
                }

                // Check if new device ID conflicts with another device
                if (existingDevice.DeviceId != device.DeviceId)
                {
                    var conflictingDevice = await _context.AttendanceDevices
                        .AsNoTracking()
                        .FirstOrDefaultAsync(d => d.DeviceId == device.DeviceId && d.Id != device.Id && !d.IsDeleted, cancellationToken);

                    if (conflictingDevice != null)
                    {
                        _logger.LogWarning("{Method}: Device ID {DeviceId} already exists for another device", 
                            methodName, device.DeviceId);
                        return new ApiResult<AttendanceDeviceResponse>
                        {
                            Success = false,
                            Message = $"Device ID '{device.DeviceId}' is already in use",
                            StatusCode = "409",
                            Errors = new { DeviceId = "Device ID must be unique" }
                        };
                    }
                }

                // Update device properties
                existingDevice.Location = device.Location.Trim();
                existingDevice.DeviceId = device.DeviceId.Trim();
                existingDevice.LastModifiedDate = DateTime.UtcNow;

                await _context.SaveChangesAsync(cancellationToken);

                _logger.LogInformation("{Method}: Successfully updated device ID {Id}", methodName, device.Id);

                var response = MapToResponse(existingDevice);

                return new ApiResult<AttendanceDeviceResponse>
                {
                    Success = true,
                    Message = "Device updated successfully",
                    Data = response,
                    StatusCode = "200"
                };
            }
            catch (DbUpdateConcurrencyException dbEx)
            {
                _logger.LogError(dbEx, "{Method}: Concurrency error while updating device {Id}", 
                    methodName, device?.Id);
                
                return new ApiResult<AttendanceDeviceResponse>
                {
                    Success = false,
                    Message = "The device was modified by another user. Please refresh and try again",
                    StatusCode = "409",
                    Errors = new { Concurrency = "Device was modified by another user" }
                };
            }
            catch (DbUpdateException dbEx)
            {
                _logger.LogError(dbEx, "{Method}: Database error while updating device {Id}", 
                    methodName, device?.Id);
                
                return new ApiResult<AttendanceDeviceResponse>
                {
                    Success = false,
                    Message = "A database error occurred while updating the device",
                    StatusCode = "500",
                    Errors = new { Database = "Unable to update device in database" }
                };
            }
            catch (OperationCanceledException ex)
            {
                _logger.LogWarning(ex, "{Method}: Operation was cancelled for device {Id}", 
                    methodName, device?.Id);
                
                return new ApiResult<AttendanceDeviceResponse>
                {
                    Success = false,
                    Message = "The operation was cancelled",
                    StatusCode = "408",
                    Errors = new { Operation = "Request was cancelled" }
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "{Method}: Unexpected error while updating device {Id}", 
                    methodName, device?.Id);
                
                return new ApiResult<AttendanceDeviceResponse>
                {
                    Success = false,
                    Message = "An unexpected error occurred while updating the device",
                    StatusCode = "500",
                    Errors = new { General = InternalServerError }
                };
            }
        }

        /// <summary>
        /// Updates the status (active/inactive) of an RFID attendance device
        /// </summary>
        /// <param name="device">Device status request containing device ID and new status</param>
        /// <param name="cancellationToken">Token to cancel the operation</param>
        /// <returns>ApiResult containing the updated device details or error information</returns>
        public async Task<ApiResult<AttendanceDeviceResponse>> UpdateRfidDeviceStatus(AttendanceDeviceStatusRequest device, CancellationToken cancellationToken)
        {
            const string methodName = nameof(UpdateRfidDeviceStatus);

            try
            {
                // Validate input
                if (device == null)
                {
                    _logger.LogWarning("{Method}: Request is null", methodName);
                    return new ApiResult<AttendanceDeviceResponse>
                    {
                        Success = false,
                        Message = "Request cannot be null",
                        StatusCode = "400",
                        Errors = new { Request = "Request is required" }
                    };
                }

                if (device.Id <= 0)
                {
                    _logger.LogWarning("{Method}: Invalid device ID {Id}", methodName, device.Id);
                    return new ApiResult<AttendanceDeviceResponse>
                    {
                        Success = false,
                        Message = "Invalid device ID",
                        StatusCode = "400",
                        Errors = new { Id = "Device ID must be a positive integer" }
                    };
                }

                // Retrieve existing device
                var existingDevice = await _context.AttendanceDevices
                    .FirstOrDefaultAsync(d => d.Id == device.Id && !d.IsDeleted, cancellationToken);

                if (existingDevice == null)
                {
                    _logger.LogWarning("{Method}: Device with ID {Id} not found", methodName, device.Id);
                    return new ApiResult<AttendanceDeviceResponse>
                    {
                        Success = false,
                        Message = $"Device with ID {device.Id} not found",
                        StatusCode = "404",
                        Errors = new { Id = "Device not found" }
                    };
                }

                // Update status
                var oldStatus = existingDevice.Status;
                existingDevice.Status = device.Status;
                existingDevice.LastModifiedDate = DateTime.UtcNow;

                await _context.SaveChangesAsync(cancellationToken);

                _logger.LogInformation("{Method}: Successfully updated device {Id} status from {OldStatus} to {NewStatus}", 
                    methodName, device.Id, oldStatus, device.Status);

                var response = MapToResponse(existingDevice);

                return new ApiResult<AttendanceDeviceResponse>
                {
                    Success = true,
                    Message = $"Device status updated to {(device.Status ? "active" : "inactive")} successfully",
                    Data = response,
                    StatusCode = "200"
                };
            }
            catch (DbUpdateException dbEx)
            {
                _logger.LogError(dbEx, "{Method}: Database error while updating device status for ID {Id}", 
                    methodName, device?.Id);
                
                return new ApiResult<AttendanceDeviceResponse>
                {
                    Success = false,
                    Message = "A database error occurred while updating the device status",
                    StatusCode = "500",
                    Errors = new { Database = "Unable to update device status in database" }
                };
            }
            catch (OperationCanceledException ex)
            {
                _logger.LogWarning(ex, "{Method}: Operation was cancelled for device {Id}", 
                    methodName, device?.Id);
                
                return new ApiResult<AttendanceDeviceResponse>
                {
                    Success = false,
                    Message = "The operation was cancelled",
                    StatusCode = "408",
                    Errors = new { Operation = "Request was cancelled" }
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "{Method}: Unexpected error while updating device status for ID {Id}", 
                    methodName, device?.Id);
                
                return new ApiResult<AttendanceDeviceResponse>
                {
                    Success = false,
                    Message = "An unexpected error occurred while updating the device status",
                    StatusCode = "500",
                    Errors = new { General = InternalServerError }
                };
            }
        }

        #endregion

        #region Private Helper Methods

        /// <summary>
        /// Validates the device creation request
        /// </summary>
        /// <param name="device">Device creation request to validate</param>
        /// <returns>ApiResult indicating validation success or failure with error details</returns>
        private static ApiResult<AttendanceDeviceResponse> ValidateDeviceCreateRequest(AttendanceDeviceCreateRequest device)
        {
            if (device == null)
            {
                return new ApiResult<AttendanceDeviceResponse>
                {
                    Success = false,
                    Message = "Request cannot be null",
                    StatusCode = "400",
                    Errors = new { Request = "Request is required" }
                };
            }

            var errors = new List<ValidationResult>();
            var context = new ValidationContext(device);

            if (!Validator.TryValidateObject(device, context, errors, true))
            {
                var validationErrors = errors.GroupBy(e => e.MemberNames.FirstOrDefault() ?? "General")
                    .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).ToArray());

                return new ApiResult<AttendanceDeviceResponse>
                {
                    Success = false,
                    Message = "Validation failed",
                    StatusCode = "400",
                    Errors = validationErrors
                };
            }

            var businessErrors = new Dictionary<string, string>();

            if (string.IsNullOrWhiteSpace(device.Location))
            {
                businessErrors.Add(LocationFieldName, "Location is required");
            }
            else if (device.Location.Length > 200)
            {
                businessErrors.Add(LocationFieldName, "Location cannot exceed 200 characters");
            }

            if (string.IsNullOrWhiteSpace(device.DeviceId))
            {
                businessErrors.Add(DeviceIdFieldName, "Device ID is required");
            }
            else if (device.DeviceId.Length > 100)
            {
                businessErrors.Add(DeviceIdFieldName, "Device ID cannot exceed 100 characters");
            }

            if (device.SchoolId <= 0)
            {
                businessErrors.Add("SchoolId", "School ID must be a positive integer");
            }

            if (businessErrors.Any())
            {
                return new ApiResult<AttendanceDeviceResponse>
                {
                    Success = false,
                    Message = "Business rule validation failed",
                    StatusCode = "400",
                    Errors = businessErrors
                };
            }

            return new ApiResult<AttendanceDeviceResponse> { Success = true };
        }

        /// <summary>
        /// Validates the device update request
        /// </summary>
        /// <param name="device">Device update request to validate</param>
        /// <returns>ApiResult indicating validation success or failure with error details</returns>
        private static ApiResult<AttendanceDeviceResponse> ValidateDeviceUpdateRequest(AttendanceDeviceUpdateRequest device)
        {
            if (device == null)
            {
                return new ApiResult<AttendanceDeviceResponse>
                {
                    Success = false,
                    Message = "Request cannot be null",
                    StatusCode = "400",
                    Errors = new { Request = "Request is required" }
                };
            }

            var errors = new List<ValidationResult>();
            var context = new ValidationContext(device);

            if (!Validator.TryValidateObject(device, context, errors, true))
            {
                var validationErrors = errors.GroupBy(e => e.MemberNames.FirstOrDefault() ?? "General")
                    .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).ToArray());

                return new ApiResult<AttendanceDeviceResponse>
                {
                    Success = false,
                    Message = "Validation failed",
                    StatusCode = "400",
                    Errors = validationErrors
                };
            }

            var businessErrors = new Dictionary<string, string>();

            if (device.Id <= 0)
            {
                businessErrors.Add("Id", "Device ID must be a positive integer");
            }

            if (string.IsNullOrWhiteSpace(device.Location))
            {
                businessErrors.Add(LocationFieldName, "Location is required");
            }
            else if (device.Location.Length > 200)
            {
                businessErrors.Add(LocationFieldName, "Location cannot exceed 200 characters");
            }

            if (string.IsNullOrWhiteSpace(device.DeviceId))
            {
                businessErrors.Add(DeviceIdFieldName, "Device ID is required");
            }
            else if (device.DeviceId.Length > 100)
            {
                businessErrors.Add(DeviceIdFieldName, "Device ID cannot exceed 100 characters");
            }

            if (businessErrors.Any())
            {
                return new ApiResult<AttendanceDeviceResponse>
                {
                    Success = false,
                    Message = "Business rule validation failed",
                    StatusCode = "400",
                    Errors = businessErrors
                };
            }

            return new ApiResult<AttendanceDeviceResponse> { Success = true };
        }

        /// <summary>
        /// Maps an AttendanceDevice entity to an AttendanceDeviceResponse DTO
        /// </summary>
        /// <param name="device">The device entity to map</param>
        /// <returns>AttendanceDeviceResponse DTO</returns>
        private static AttendanceDeviceResponse MapToResponse(AttendanceDevice device)
        {
            return new AttendanceDeviceResponse
            {
                Id = device.Id,
                Location = device.Location,
                DeviceId = device.DeviceId,
                Status = device.Status,
                SchoolId = device.SchoolId
            };
        }

        #endregion
    }
}