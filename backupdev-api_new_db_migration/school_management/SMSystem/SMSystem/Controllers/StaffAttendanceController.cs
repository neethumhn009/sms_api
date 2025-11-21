using Microsoft.AspNetCore.Mvc;
using SMSystem.Entity.ModelDTO.StaffAttendanceDTO;
using SMSystem.Services.Interfaces;

namespace SMSystem.Controllers
{
    /// <summary>
    /// Staff Attendance Controller - Manages staff attendance operations
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class StaffAttendanceController : ControllerBase
    {
        private readonly IStaffAttendanceRepository _staffAttendanceRepository;

        public StaffAttendanceController(IStaffAttendanceRepository staffAttendanceRepository)
        {
            _staffAttendanceRepository = staffAttendanceRepository;
        }

        /// <summary>
        /// Retrieves all staff attendance records for a school on a specific date
        /// </summary>
        /// <param name="schoolId">The ID of the school</param>
        /// <param name="query">Query parameters containing date and optional department/designation filters</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>Returns list of staff attendance records with their status (Present/Absent)</returns>
        /// <remarks>
        /// Sample request:
        /// 
        ///     GET /api/StaffAttendance/get-all-attendance/1?date=2025-01-15&amp;departmentId=5&amp;designationId=3
        ///     
        /// Optional filters:
        /// - departmentId: Filter by specific department
        /// - designationId: Filter by specific designation
        /// 
        /// Note: Excludes users with "Parent" role from the results
        /// </remarks>
        /// <response code="200">Successfully retrieved staff attendance records</response>
        /// <response code="400">Invalid request parameters</response>
        /// <response code="404">School not found</response>
        /// <response code="500">Internal server error</response>
        [HttpGet("get-all-attendance/{schoolId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetAllStaffAttendance(
            int schoolId,
            [FromQuery] StaffAttendanceQuery query,
            CancellationToken cancellationToken)
        {
            var result = await _staffAttendanceRepository.GetAllStaffAttendanceAsync(schoolId, query, cancellationToken);
            if (!result.Success)
            {
                return StatusCode(int.Parse(result.StatusCode ?? "500"), result);
            }

            return Ok(result);
        }

        /// <summary>
        /// Retrieves attendance record for a specific staff member on a specific date
        /// </summary>
        /// <param name="schoolId">The ID of the school</param>
        /// <param name="userId">The user ID of the staff member</param>
        /// <param name="date">The date to check attendance (format: yyyy-MM-dd)</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>Returns staff attendance record with status and swipe details if present</returns>
        /// <response code="200">Successfully retrieved staff attendance record</response>
        /// <response code="400">Invalid user ID or date</response>
        /// <response code="404">Staff member not found</response>
        /// <response code="500">Internal server error</response>
        [HttpGet("get-attendance/{schoolId}/{userId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetStaffAttendanceById(
            int schoolId,
            string userId,
            [FromQuery] DateTime date,
            CancellationToken cancellationToken)
        {
            var result = await _staffAttendanceRepository.GetStaffAttendanceByIdAsync(schoolId, userId, date, cancellationToken);
            if (!result.Success)
            {
                return StatusCode(int.Parse(result.StatusCode ?? "500"), result);
            }

            return Ok(result);
        }

        /// <summary>
        /// Bulk marks attendance for multiple staff members
        /// </summary>
        /// <param name="schoolId">The ID of the school</param>
        /// <param name="requests">List of staff attendance records to insert</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>Returns success response with count of inserted records or error response</returns>
        /// <remarks>
        /// Sample request:
        /// 
        ///     POST /api/StaffAttendance/bulk-mark-attendance/1
        ///     [
        ///         {
        ///             "userId": "user-guid-1",
        ///             "date": "2025-01-15",
        ///             "status": "Present"
        ///         },
        ///         {
        ///             "userId": "user-guid-2",
        ///             "date": "2025-01-15",
        ///             "status": "Absent"
        ///         }
        ///     ]
        ///     
        /// Valid status values: Present, Absent, Late, Half Day, etc.
        /// </remarks>
        /// <response code="201">Successfully inserted attendance records</response>
        /// <response code="400">Invalid request or validation failed</response>
        /// <response code="404">School or staff members not found</response>
        /// <response code="409">Duplicate attendance records or conflicts detected</response>
        /// <response code="500">Internal server error</response>
        [HttpPost("bulk-mark-attendance/{schoolId}")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> BulkMarkStaffAttendance(
            int schoolId,
            [FromBody] List<CreateStaffAttendanceRequest> requests,
            CancellationToken cancellationToken)
        {
            var result = await _staffAttendanceRepository.BulkMarkStaffAttendanceAsync(schoolId, requests, cancellationToken);
            if (!result.Success)
            {
                return StatusCode(int.Parse(result.StatusCode ?? "500"), result);
            }

            return Ok(result);
        }

        /// <summary>
        /// Edit attendance for staff members
        /// </summary>
        /// <param name="schoolId">The ID of the school</param>
        /// <param name="requests">staff attendance records to insert</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>Returns success response with count of inserted records or error response</returns>
        /// <remarks>
        /// Sample request:
        /// 
        ///     POST /api/StaffAttendance/update-attendance/1
        ///      {
        ///             "userId": "user-guid-1",
        ///             "date": "2025-01-15",
        ///             "status": "0" // present/absent
        ///         }
        ///     ]
        ///     
        /// Valid status values: Present, Absent, Late, Half Day, etc.
        /// </remarks>
        /// <response code="201">Successfully inserted attendance records</response>
        /// <response code="400">Invalid request or validation failed</response>
        /// <response code="404">School or staff members not found</response>
        /// <response code="409">Duplicate attendance records or conflicts detected</response>
        /// <response code="500">Internal server error</response>
        [HttpPost("update-attendance/{schoolId}")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> UpdateStaffAttendanceAsync(
            int schoolId,
            [FromBody] CreateStaffAttendanceRequest requests,
            CancellationToken cancellationToken)
        {
            var result = await _staffAttendanceRepository.EditStaffAttendanceAsync(schoolId, requests, cancellationToken);
            if (!result.Success)
            {
                return StatusCode(int.Parse(result.StatusCode ?? "500"), result);
            }

            return Ok(result);
        }
    }
}