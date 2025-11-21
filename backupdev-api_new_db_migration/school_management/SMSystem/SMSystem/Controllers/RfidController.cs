using Microsoft.AspNetCore.Mvc;
using SMSystem.Entity.ModelDTO.RfidDTO;
using SMSystem.Services.Interfaces;

namespace SMSystem.Controllers
{
    /// <summary>
    /// RFID Management Controller - Handles RFID assignment and retrieval operations for students and staff
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class RfidController : ControllerBase
    {
        private readonly IRfidRepository _rfidRepository;

        public RfidController(IRfidRepository rfidRepository)
        {
            _rfidRepository = rfidRepository;
        }

        /// <summary>
        /// Assigns an RFID to a person (student or staff member)
        /// </summary>
        /// <param name="schoolId">The ID of the school</param>
        /// <param name="request">The RFID assignment request containing RFID number, person ID, and person type</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>Returns success response with assignment details or error response</returns>
        /// <response code="200">RFID successfully assigned</response>
        /// <response code="400">Invalid request or validation failed</response>
        /// <response code="404">School not found</response>
        /// <response code="409">RFID already assigned or person already has an RFID</response>
        /// <response code="500">Internal server error</response>
        [HttpPost("assign/{schoolId:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> AssignRfidToPerson([FromRoute] int schoolId, [FromBody] RfidAssignmentRequest request, CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid) { 
                return BadRequest(ModelState);
            }
            var result = await _rfidRepository.AssignRfidToPerson(schoolId, request, cancellationToken);
            if (result.Success)
            {
                return Ok(result);
            }
            return BadRequest(result);
        }

        /// <summary>
        /// Bulk assigns multiple RFIDs to persons (students or staff members)
        /// </summary>
        /// <param name="schoolId">The ID of the school</param>
        /// <param name="requests">List of RFID assignment requests (maximum 1000 per request)</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>Returns success response with bulk assignment summary or error response</returns>
        /// <remarks>
        /// Sample request:
        /// 
        ///     POST /api/Rfid/bulk-assign/1
        ///     [
        ///         {
        ///             "rfidId": 12345,
        ///             "personId": "1" //studentId ,
        ///             "personType": 0
        ///         },
        ///         {
        ///             "rfidId": 12346,
        ///             "personId": "00000182-5c63-45b9-bea9-fc533fe42eac" //StaffId,
        ///             "personType": 1
        ///         }
        ///     ]
        ///     
        /// PersonType: 0 = Student, 1 = Staff
        /// </remarks>
        /// <response code="200">RFIDs successfully assigned in bulk</response>
        /// <response code="400">Invalid request, validation failed, or exceeds 1000 limit</response>
        /// <response code="404">School not found</response>
        /// <response code="409">Conflicts detected (duplicate RFIDs or persons already have RFIDs)</response>
        /// <response code="500">Internal server error</response>
        [HttpPost("bulk-assign/{schoolId:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> BulkAssignRfidToPersons([FromRoute] int schoolId, [FromBody] List<RfidAssignmentRequest> requests, CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var result = await _rfidRepository.BulkRfidAssignment(schoolId, requests, cancellationToken);
            if (result.Success)
            {
                return Ok(result);
            }
            return BadRequest(result);
        }

        /// <summary>
        /// Retrieves all RFID assignments for students in a school
        /// </summary>
        /// <param name="schoolId">The ID of the school</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>Returns list of student RFID assignments with student details, class, and division information</returns>
        /// <response code="200">Successfully retrieved student RFID assignments</response>
        /// <response code="400">Invalid request</response>
        /// <response code="500">Internal server error</response>
        [HttpGet("get-student-rfid-assignments/{schoolId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetStudentRfidAssignments(int schoolId,[FromQuery] StudentRfidQuery query, CancellationToken cancellationToken)
        {
            var result = await _rfidRepository.ListStudentRfidAssignmentsAsync(schoolId, query, cancellationToken);
            if (result.Success)
            {
                return Ok(result);
            }
            return BadRequest(result);
        }

        /// <summary>
        /// Retrieves all RFID assignments for staff members in a school
        /// </summary>
        /// <param name="schoolId">The ID of the school</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>Returns list of staff RFID assignments with staff details (excludes users with Parent role)</returns>
        /// <response code="200">Successfully retrieved staff RFID assignments</response>
        /// <response code="400">Invalid request</response>
        /// <response code="500">Internal server error</response>
        [HttpGet("get-staff-rfid-assignments/{schoolId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetStaffRfidAssignments(int schoolId, CancellationToken cancellationToken)
        {
            var result = await _rfidRepository.ListStaffRfidAssignmentsAsync(schoolId, cancellationToken);
            if (result.Success)
            {
                return Ok(result);
            }
            return BadRequest(result);
        }
    }
}