using Microsoft.AspNetCore.Mvc;
using SMSystem.Entity.ModelDTO.HolidayDTO;
using SMSystem.Entity.Models;
using SMSystem.Services.Interfaces;

namespace SMSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class HolidaysController : ControllerBase
    {
        private readonly IHolidayRepository _holidayRepository;
        private readonly ILogger<HolidaysController> _logger;

        private const string GenericErrorMessage = "An error occurred while processing your request";

        public HolidaysController(IHolidayRepository holidayRepository, ILogger<HolidaysController> logger)
        {
            _holidayRepository = holidayRepository;
            _logger = logger;
        }

        /// <summary>
        /// Get all holidays
        /// </summary>
        [HttpGet("get-all/{schoolId:int}")]
        public async Task<ActionResult<IEnumerable<GetHolidayResponseDto>>> GetHolidays([FromRoute] int schoolId, CancellationToken cancellationToken)
        {
            try
            {
                var holidays = await _holidayRepository.GetAllAsync(schoolId, cancellationToken);
                var holidayDtos = holidays.Select(MapToDto);
                return Ok(holidayDtos);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while fetching holidays");
                return StatusCode(500, GenericErrorMessage);
            }
        }

        /// <summary>
        /// Get holiday by ID
        /// </summary>
        [HttpGet("{id}")]
        public async Task<ActionResult<GetHolidayResponseDto>> GetHoliday(int id, CancellationToken cancellationToken)
        {
            try
            {
                var holiday = await _holidayRepository.GetByIdAsync(id, cancellationToken);
                if (holiday == null)
                {
                    return NotFound(new { message = "Holiday with ID {id} not found" });
                }

                return Ok(MapToDto(holiday));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while fetching holiday with ID {Id}", id);
                return StatusCode(500, GenericErrorMessage);
            }
        }

        /// <summary>
        /// Get holiday by Holiday ID
        /// </summary>
        [HttpGet("by-holiday-id/{holidayId}")]
        public async Task<ActionResult<GetHolidayResponseDto>> GetHolidayByHolidayId(string holidayId, CancellationToken cancellationToken)
        {
            try
            {
                var holiday = await _holidayRepository.GetByHolidayIdAsync(holidayId, cancellationToken);
                if (holiday == null)
                {
                    return NotFound(new { message = $"Holiday with Holiday ID {holidayId} not found" });
                }

                return Ok(MapToDto(holiday));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while fetching holiday with Holiday ID {HolidayId}", holidayId);
                return StatusCode(500, GenericErrorMessage);
            }
        }

        /// <summary>
        /// Get holidays by type
        /// </summary>
        [HttpGet("by-type/{type}")]
        public async Task<ActionResult<IEnumerable<GetHolidayResponseDto>>> GetHolidaysByType(string type, CancellationToken cancellationToken)
        {
            try
            {
                var holidays = await _holidayRepository.GetByTypeAsync(type, cancellationToken);
                var holidayDtos = holidays.Select(MapToDto);
                return Ok(holidayDtos);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while fetching holidays by type {Type}", type);
                return StatusCode(500, GenericErrorMessage);
            }
        }

        /// <summary>
        /// Get holidays by date range
        /// </summary>
        [HttpGet("by-date-range/{schoolId:int}")]
        public async Task<ActionResult<IEnumerable<GetHolidayResponseDto>>> GetHolidaysByDateRange(
            [FromRoute] int schoolId, [FromQuery] DateTime startDate,
            [FromQuery] DateTime endDate, CancellationToken cancellationToken)
        {
            try
            {
                if (startDate > endDate)
                {
                    return BadRequest("Start date cannot be greater than end date");
                }

                var holidays = await _holidayRepository.GetByDateRangeAsync(schoolId, startDate, endDate, cancellationToken);
                var holidayDtos = holidays.Select(MapToDto);
                return Ok(holidayDtos);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while fetching holidays by date range");
                return StatusCode(500, GenericErrorMessage);
            }
        }

        /// <summary>
        /// Create a new holiday
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<GetHolidayResponseDto>> CreateHoliday(CreateHolidayRequest createHolidayDto, CancellationToken cancellationToken)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                if (createHolidayDto.StartDate > createHolidayDto.EndDate)
                {
                    return BadRequest("Start date cannot be greater than end date");
                }

                // Enhanced duplicate validation
                var duplicateValidationResult = await ValidateHolidayDuplicates(
                    createHolidayDto.SchoolId,
                    createHolidayDto.HolidayId,
                    createHolidayDto.HolidayName,
                    createHolidayDto.StartDate,
                    createHolidayDto.EndDate,
                    null, // No ID for new records
                    cancellationToken);

                if (!duplicateValidationResult.IsValid)
                {
                    return Conflict(new
                    {
                        message = duplicateValidationResult.ErrorMessage,
                        duplicateType = duplicateValidationResult.DuplicateType,
                        suggestions = duplicateValidationResult.Suggestions
                    });
                }

                var holiday = new Holiday
                {
                    HolidayName = createHolidayDto.HolidayName,
                    Type = createHolidayDto.Type,
                    StartDate = createHolidayDto.StartDate,
                    EndDate = createHolidayDto.EndDate,
                    Remarks = createHolidayDto.Remarks,
                    SchoolId = createHolidayDto.SchoolId,
                    HolidayId = createHolidayDto.HolidayId
                };

                var createdHoliday = await _holidayRepository.CreateAsync(holiday, cancellationToken);
                var holidayDto = MapToDto(createdHoliday);

                return CreatedAtAction(nameof(GetHoliday), new { id = createdHoliday.Id }, holidayDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while creating holiday");
                return StatusCode(500, GenericErrorMessage);
            }
        }

        /// <summary>
        /// Update an existing holiday
        /// </summary>
        [HttpPut("{id}")]
        public async Task<ActionResult<GetHolidayResponseDto>> UpdateHoliday(int id, UpdateHolidayRequest updateHolidayDto, CancellationToken cancellationToken)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                // Check if the holiday exists
                var existingHoliday = await _holidayRepository.GetByIdAsync(id, cancellationToken);
                if (existingHoliday == null)
                {
                    return NotFound(new { message = $"Holiday with ID {id} not found" });
                }

                if (updateHolidayDto.StartDate > updateHolidayDto.EndDate)
                {
                    return BadRequest(new { message = "Start date cannot be greater than end date" });
                }

                // Enhanced duplicate validation for updates
                var duplicateValidationResult = await ValidateHolidayDuplicatesForUpdate(
                    id,
                    updateHolidayDto.SchoolId,
                    updateHolidayDto.HolidayId,
                    updateHolidayDto.HolidayName,
                    updateHolidayDto.StartDate,
                    updateHolidayDto.EndDate,
                    cancellationToken);

                if (!duplicateValidationResult.IsValid)
                {
                    return Conflict(new
                    {
                        success = false,
                        message = duplicateValidationResult.ErrorMessage,
                        duplicateType = duplicateValidationResult.DuplicateType,
                        suggestions = duplicateValidationResult.Suggestions,
                        conflictingHoliday = duplicateValidationResult.ConflictingHoliday
                    });
                }

                var holiday = new Holiday
                {
                    HolidayName = updateHolidayDto.HolidayName,
                    Type = updateHolidayDto.Type,
                    StartDate = updateHolidayDto.StartDate,
                    EndDate = updateHolidayDto.EndDate,
                    Remarks = updateHolidayDto.Remarks,
                    HolidayId = updateHolidayDto.HolidayId
                };

                var updatedHoliday = await _holidayRepository.UpdateAsync(id, holiday, cancellationToken);
                if (updatedHoliday == null)
                {
                    return NotFound(new { message = $"Failed to update holiday with ID {id}" });
                }

                _logger.LogInformation("Holiday with ID {Id} updated successfully", id);
                return Ok(new
                {
                    success = true,
                    message = "Holiday updated successfully",
                    data = MapToDto(updatedHoliday)
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while updating holiday with ID {Id}", id);
                return StatusCode(500, new { message = GenericErrorMessage });
            }
        }

        /// <summary>
        /// Delete a holiday
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteHoliday(int id, CancellationToken cancellationToken)
        {
            try
            {
                var deleted = await _holidayRepository.DeleteAsync(id, cancellationToken);
                if (!deleted)
                {
                    return NotFound(new { message = $"Holiday with ID {id} not found" });
                }

                return Ok(new
                {
                    success = true,
                    message = "Holiday deleted successfully",
                    data = new { Id = id }
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while deleting holiday with ID {Id}", id);
                return StatusCode(500, GenericErrorMessage);
            }
        }

        [HttpGet("by-studentid/{studentId:int}")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(GetHolidayResponseDto))]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<IEnumerable<GetHolidayResponseDto>>> GetHolidaysByStudentId(
            [FromRoute] int studentId, CancellationToken cancellationToken)
        {

            var holidays = await _holidayRepository.GetByStudentIdAsync(studentId, cancellationToken);
            var holidayDtos = holidays.Select(MapToDto);
            return Ok(holidayDtos);

        }

        [HttpGet("export-holiday-excel/{schoolId}")]
        public async Task<IActionResult> ExportholidayExcel(int schoolId)
        {
            var excelBytes = await _holidayRepository.GenerateholidayExcelAsync(schoolId);
            return File(excelBytes,
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                $"HolidayDetails_{schoolId}.xlsx");
        }

        /// <summary>
        /// Enhanced validation method specifically for holiday updates
        /// </summary>
        private async Task<HolidayValidationResult> ValidateHolidayDuplicatesForUpdate(
            int holidayId,
            int schoolId,
            string newHolidayId,
            string newHolidayName,
            DateTime newStartDate,
            DateTime newEndDate,
            CancellationToken cancellationToken)
        {
            // Get all holidays for the school except the current one being updated
            var schoolHolidays = await _holidayRepository.GetAllAsync(schoolId, cancellationToken);
            var otherHolidays = schoolHolidays.Where(h => h.Id != holidayId).ToList();

            // 1. Check for duplicate HolidayId within the same school
            var duplicateHolidayId = otherHolidays.FirstOrDefault(h =>
                h.HolidayId.Equals(newHolidayId, StringComparison.OrdinalIgnoreCase));

            if (duplicateHolidayId != null)
            {
                return new HolidayValidationResult
                {
                    IsValid = false,
                    ErrorMessage = $"Holiday ID '{newHolidayId}' is already used by another holiday in this school.",
                    DuplicateType = "HolidayId",
                    Suggestions = new List<string> {
                        "Please use a different Holiday ID.",
                        $"The conflicting holiday is: '{duplicateHolidayId.HolidayName}'"
                    },
                    ConflictingHoliday = new
                    {
                        Id = duplicateHolidayId.Id,
                        Name = duplicateHolidayId.HolidayName,
                        HolidayId = duplicateHolidayId.HolidayId,
                        StartDate = duplicateHolidayId.StartDate,
                        EndDate = duplicateHolidayId.EndDate
                    }
                };
            }

            // 2. Check for holidays with same name within the school
            var duplicateHolidayName = otherHolidays.FirstOrDefault(h =>
                h.HolidayName.Equals(newHolidayName, StringComparison.OrdinalIgnoreCase));

            if (duplicateHolidayName != null)
            {
                return new HolidayValidationResult
                {
                    IsValid = false,
                    ErrorMessage = $"A holiday with the name '{newHolidayName}' already exists in this school.",
                    DuplicateType = "HolidayName",
                    Suggestions = new List<string> {
                        "Consider using a different holiday name.",
                        "You could add a year suffix (e.g., 'Christmas 2024').",
                        $"Existing holiday: {duplicateHolidayName.StartDate:yyyy-MM-dd} to {duplicateHolidayName.EndDate:yyyy-MM-dd}"
                    },
                    ConflictingHoliday = new
                    {
                        Id = duplicateHolidayName.Id,
                        Name = duplicateHolidayName.HolidayName,
                        HolidayId = duplicateHolidayName.HolidayId,
                        StartDate = duplicateHolidayName.StartDate,
                        EndDate = duplicateHolidayName.EndDate
                    }
                };
            }

            // 3. Check for overlapping date ranges
            var overlappingHoliday = otherHolidays.FirstOrDefault(h =>
                (newStartDate >= h.StartDate && newStartDate <= h.EndDate) ||
                (newEndDate >= h.StartDate && newEndDate <= h.EndDate) ||
                (newStartDate <= h.StartDate && newEndDate >= h.EndDate));

            if (overlappingHoliday != null)
            {
                return new HolidayValidationResult
                {
                    IsValid = false,
                    ErrorMessage = $"The holiday dates overlap with '{overlappingHoliday.HolidayName}' ({overlappingHoliday.StartDate:yyyy-MM-dd} to {overlappingHoliday.EndDate:yyyy-MM-dd}).",
                    DuplicateType = "DateOverlap",
                    Suggestions = new List<string> {
                        "Please choose different dates that don't overlap with existing holidays.",
                        $"Conflicting holiday: '{overlappingHoliday.HolidayName}'",
                        "Consider adjusting the start or end date."
                    },
                    ConflictingHoliday = new
                    {
                        Id = overlappingHoliday.Id,
                        Name = overlappingHoliday.HolidayName,
                        HolidayId = overlappingHoliday.HolidayId,
                        StartDate = overlappingHoliday.StartDate,
                        EndDate = overlappingHoliday.EndDate
                    }
                };
            }

            // 4. Check for exact same date range (even with different names)
            var exactDateMatch = otherHolidays.FirstOrDefault(h =>
                h.StartDate.Date == newStartDate.Date &&
                h.EndDate.Date == newEndDate.Date);

            if (exactDateMatch != null)
            {
                return new HolidayValidationResult
                {
                    IsValid = false,
                    ErrorMessage = $"Another holiday '{exactDateMatch.HolidayName}' already exists for the exact same date range ({newStartDate:yyyy-MM-dd} to {newEndDate:yyyy-MM-dd}).",
                    DuplicateType = "ExactDateMatch",
                    Suggestions = new List<string> {
                        "Consider combining these holidays or adjusting the dates.",
                        $"Existing holiday: '{exactDateMatch.HolidayName}'",
                        "You could merge this with the existing holiday or choose different dates."
                    },
                    ConflictingHoliday = new
                    {
                        Id = exactDateMatch.Id,
                        Name = exactDateMatch.HolidayName,
                        HolidayId = exactDateMatch.HolidayId,
                        StartDate = exactDateMatch.StartDate,
                        EndDate = exactDateMatch.EndDate
                    }
                };
            }

            return new HolidayValidationResult { IsValid = true };
        }

        private async Task<HolidayValidationResult> ValidateHolidayDuplicates(
            int schoolId,
            string holidayId,
            string holidayName,
            DateTime startDate,
            DateTime endDate,
            int? excludeId,
            CancellationToken cancellationToken)
        {
            var holidayIdResult = await CheckDuplicateHolidayId(schoolId, holidayId, excludeId, cancellationToken);
            if (!holidayIdResult.IsValid)
                return holidayIdResult;

            var schoolHolidays = await _holidayRepository.GetAllAsync(schoolId, cancellationToken);

            var nameResult = CheckDuplicateHolidayName(schoolHolidays, holidayName, excludeId);
            if (!nameResult.IsValid)
                return nameResult;

            var overlapResult = CheckDateOverlap(schoolHolidays, startDate, endDate, excludeId);
            if (!overlapResult.IsValid)
                return overlapResult;

            var exactDateResult = CheckExactDateMatch(schoolHolidays, startDate, endDate, excludeId);
            if (!exactDateResult.IsValid)
                return exactDateResult;

            return new HolidayValidationResult { IsValid = true };
        }

        private async Task<HolidayValidationResult> CheckDuplicateHolidayId(
            int schoolId,
            string holidayId,
            int? excludeId,
            CancellationToken cancellationToken)
        {
            var existingHolidayWithSameId = await _holidayRepository.GetByHolidayIdAsync(holidayId, cancellationToken);
            if (existingHolidayWithSameId != null &&
                existingHolidayWithSameId.SchoolId == schoolId &&
                (excludeId == null || existingHolidayWithSameId.Id != excludeId))
            {
                return new HolidayValidationResult
                {
                    IsValid = false,
                    ErrorMessage = $"A holiday with Holiday ID '{holidayId}' already exists in this school.",
                    DuplicateType = "HolidayId",
                    Suggestions = new List<string> { "Please use a different Holiday ID." }
                };
            }
            return new HolidayValidationResult { IsValid = true };
        }

        private HolidayValidationResult CheckDuplicateHolidayName(
            IEnumerable<Holiday> schoolHolidays,
            string holidayName,
            int? excludeId)
        {
            var suggestions = new List<string>();
            var existingHolidaysWithSameName = schoolHolidays.Where(h =>
                h.HolidayName.Equals(holidayName, StringComparison.OrdinalIgnoreCase) &&
                (excludeId == null || h.Id != excludeId)).ToList();

            if (existingHolidaysWithSameName.Any())
            {
                suggestions.Add("Consider using a different holiday name or adding a year/type suffix.");
                return new HolidayValidationResult
                {
                    IsValid = false,
                    ErrorMessage = $"A holiday with the name '{holidayName}' already exists in this school.",
                    DuplicateType = "HolidayName",
                    Suggestions = suggestions
                };
            }
            return new HolidayValidationResult { IsValid = true };
        }

        private HolidayValidationResult CheckDateOverlap(
            IEnumerable<Holiday> schoolHolidays,
            DateTime startDate,
            DateTime endDate,
            int? excludeId)
        {
            var suggestions = new List<string>();
            var overlappingHolidays = schoolHolidays.Where(h =>
                (excludeId == null || h.Id != excludeId) &&
                ((startDate >= h.StartDate && startDate <= h.EndDate) ||
                 (endDate >= h.StartDate && endDate <= h.EndDate) ||
                 (startDate <= h.StartDate && endDate >= h.EndDate))).ToList();

            if (overlappingHolidays.Any())
            {
                var conflictingHoliday = overlappingHolidays[0];
                suggestions.Add($"The dates conflict with '{conflictingHoliday.HolidayName}' ({conflictingHoliday.StartDate:yyyy-MM-dd} to {conflictingHoliday.EndDate:yyyy-MM-dd}).");
                suggestions.Add("Please choose different dates that don't overlap with existing holidays.");

                return new HolidayValidationResult
                {
                    IsValid = false,
                    ErrorMessage = $"The holiday dates overlap with an existing holiday: '{conflictingHoliday.HolidayName}'.",
                    DuplicateType = "DateOverlap",
                    Suggestions = suggestions
                };
            }
            return new HolidayValidationResult { IsValid = true };
        }

        private HolidayValidationResult CheckExactDateMatch(
            IEnumerable<Holiday> schoolHolidays,
            DateTime startDate,
            DateTime endDate,
            int? excludeId)
        {
            var suggestions = new List<string>();
            var exactDateMatches = schoolHolidays.Where(h =>
                (excludeId == null || h.Id != excludeId) &&
                h.StartDate.Date == startDate.Date &&
                h.EndDate.Date == endDate.Date).ToList();

            if (exactDateMatches.Any())
            {
                var existingHoliday = exactDateMatches[0];
                suggestions.Add($"A holiday '{existingHoliday.HolidayName}' already exists for the exact same dates.");
                suggestions.Add("Consider combining holidays or adjusting the dates.");

                return new HolidayValidationResult
                {
                    IsValid = false,
                    ErrorMessage = $"A holiday already exists for the exact same date range ({startDate:yyyy-MM-dd} to {endDate:yyyy-MM-dd}).",
                    DuplicateType = "ExactDateMatch",
                    Suggestions = suggestions
                };
            }
            return new HolidayValidationResult { IsValid = true };
        }

        private static GetHolidayResponseDto MapToDto(Holiday holiday)
        {
            return new GetHolidayResponseDto
            {
                Id = holiday.Id,
                HolidayId = holiday.HolidayId,
                HolidayName = holiday.HolidayName,
                Type = holiday.Type,
                StartDate = holiday.StartDate,
                EndDate = holiday.EndDate,
                Remarks = holiday.Remarks,
            };
        }
    }

    // Helper class for validation results
    public class HolidayValidationResult
    {
        public bool IsValid { get; set; }
        public string ErrorMessage { get; set; } = string.Empty;
        public string DuplicateType { get; set; } = string.Empty;
        public List<string> Suggestions { get; set; } = new List<string>();
        public object? ConflictingHoliday { get; set; } // Additional field for conflicting holiday details
    }
}