using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using SMSystem.Entity.Common;
using SMSystem.Entity.ModelDTO.AttendanceDTO;
using SMSystem.Entity.ModelDTO.StudentAttendanceDTO;
using SMSystem.Services.Interfaces;

namespace SMSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StudentAttendanceController : ControllerBase
    {
        private readonly IStudentAttendanceRepository _studentAttendanceRepository;

        public StudentAttendanceController(IStudentAttendanceRepository studentAttendanceRepository)
        {
            _studentAttendanceRepository = studentAttendanceRepository;
        }

        /// <summary>
        /// Retrieves all student attendance records for a specific class, division and date
        /// </summary>
        /// <param name="schoolId">The school identifier</param>
        /// <param name="query">Query parameters containing ClassId, DivisionId, and Date</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <response code="200">Returns the list of student attendance records</response>
        /// <response code="400">Invalid request parameters</response>
        /// <response code="404">School not found</response>
        /// <response code="500">Internal server error</response>
        [HttpGet("get-all-attendance/{schoolId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetAllStudentAttendance(
            int schoolId,
            [FromQuery] StudentAttendanceQuery query,
            CancellationToken cancellationToken)
        {
            var result = await _studentAttendanceRepository.GetAllStudentAttendanceAsync(schoolId, query, cancellationToken);
            if (!result.Success)
            {
                return StatusCode(int.Parse(result.StatusCode ?? "500"), result);
            }

            return Ok(result);
        }

        [HttpGet("get-monthly-attendance/{schoolId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetAllStudentMonthlyAttendance(
            int schoolId,
            [FromQuery] StudentAttendanceQuery query,
            CancellationToken cancellationToken)
        {
            var result = await _studentAttendanceRepository.GetAllStudentMonthlyAttendanceAsync(schoolId, query, cancellationToken);
            if (!result.Success)
            {
                return StatusCode(int.Parse(result.StatusCode ?? "500"), result);
            }

            return Ok(result);
        }

        /// <summary>
        /// Retrieves a single student attendance record by ID
        /// </summary>
        /// <param name="attendanceId">The attendance record identifier</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <response code="200">Returns the attendance record</response>
        /// <response code="404">Attendance record not found</response>
        /// <response code="500">Internal server error</response>
        [HttpGet("get-attendance/{attendanceId:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetStudentAttendance(
            int attendanceId,
            CancellationToken cancellationToken)
        {
            var result = await _studentAttendanceRepository.GetSingleStudentAttendanceAsync(attendanceId, cancellationToken);
            if (!result.Success)
            {
                return StatusCode(int.Parse(result.StatusCode ?? "500"), result);
            }

            return Ok(result);
        }

        [HttpPost("getmonthlyattendance-for-students")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetStudentMonthlyAttendanceSummaryAsync(
            [FromBody] studentattendancemonthdto request,
            CancellationToken cancellationToken)
        {
            var result = await _studentAttendanceRepository.GetStudentMonthlyAttendanceSummaryAsync(request, cancellationToken);
            if (!result.Success)
            {
                return StatusCode(int.Parse(result.StatusCode ?? "500"), result);
            }

            return Ok(result);
        }

        /// <summary>
        /// Get Student Attendance Details between date range
        /// </summary>
        /// <param name="studentId"></param>
        /// <param name="schoolId"></param>
        /// <param name="academicyearId"></param>
        /// <param name="startDate"></param>
        /// <param name="endDate"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [HttpGet("get-attendance-by-date-range/{studentId}/{schoolId}/{academicyearId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetStudentAttendanceDetailsAsync(
            int studentId, int schoolId, int academicyearId,
            DateOnly startDate, DateOnly endDate,
            CancellationToken cancellationToken)
        {
            var result = await _studentAttendanceRepository.GetStudentAttendanceDetailsAsync(
                studentId, schoolId, academicyearId, startDate, endDate, cancellationToken);
            if (!result.Success)
            {
                return StatusCode(int.Parse(result.StatusCode ?? "500"), result);
            }

            return Ok(result);
        }

        /// <summary>
        /// Updates a single student attendance record
        /// </summary>
        /// <param name="schoolId">The school identifier</param>
        /// <param name="request">The attendance record to update</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <response code="200">Attendance record updated successfully</response>
        /// <response code="400">Invalid request data</response>
        /// <response code="404">School or attendance record not found</response>
        /// <response code="500">Internal server error</response>
        [HttpPost("update-student-attendance/{schoolId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> UpdateStudentAttendance(
            int schoolId,
            [FromBody] CreateStudentAttendanceRequest request,
            CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(new
                {
                    Success = false,
                    Message = "Invalid request data",
                    Errors = ModelState,
                    StatusCode = "400"
                });
            }

            var result = await _studentAttendanceRepository.EditStudentAttendanceAsync(schoolId, request, cancellationToken);
            if (!result.Success)
            {
                return StatusCode(int.Parse(result.StatusCode ?? "500"), result);
            }

            return Ok(result);
        }

        [HttpPost("bulk-insert/{schoolId}")]
        public async Task<IActionResult> BulkInsertStudentAttendance(
            [FromRoute] int schoolId,
            [FromBody] List<CreateStudentAttendanceRequest> requests,
            CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(new
                {
                    Success = false,
                    Message = "Invalid request data. Please check your input",
                    Errors = ModelState,
                    StatusCode = "400"
                });
            }

            var result = await _studentAttendanceRepository.BulkUpsertStudentAttendanceAsync(
                schoolId,
                requests,
                cancellationToken);

            if (!result.Success)
            {
                return StatusCode(int.Parse(result.StatusCode ?? "500"), result);
            }

            return result.StatusCode == "201"
                ? StatusCode(StatusCodes.Status201Created, result)
                : Ok(result);
        }
    }
}