using DocumentFormat.OpenXml.Office2010.Excel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.ModelDTO.TransportAttendanceDTO;
using SMSystem.Entity.Models;
using SMSystem.Services.Interfaces;
using SMSystem.Services.Mappers;
using SMSystem.Services.Repository;

namespace SMSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TransportAttendanceController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly TransportAttendanceInterface _TransportAttendanceInterface;
        public TransportAttendanceController(ApplicationDbContext context, TransportAttendanceInterface TransportAttendanceInterface)
        {
            _context = context;
            _TransportAttendanceInterface = TransportAttendanceInterface;

        }

        [HttpGet("get-all-TransportAttendance")]
        public async Task<IActionResult> GetTransportAttendance()
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var TransportAttendance = await _TransportAttendanceInterface.GetTransportAttendanceAsync();
            var TransportAttendanceDto = TransportAttendance.Select(s => s.ToGetattendanceDTO());
            return Ok(TransportAttendanceDto);
        }

        [HttpGet("get-TransportAttendance-by-id/{id:int}")]
        public async Task<IActionResult> GetTransportAttendance(int id)
        {
            
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var txt = await _TransportAttendanceInterface.GetTransportAttendanceByIdAsync(id);

            if (txt == null)
            {
                return NotFound(new { message = "No data found" });
            }

            var TransportAttendanceDTO = txt.ToGetattendanceDTO();
            return Ok(TransportAttendanceDTO);
        }

        [HttpPost("create-TransportAttendance")]
        public async Task<IActionResult> CreateTransportAttendance([FromBody] CreateTransportAttendanceDTO TransportAttendanceDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // Check if the student exists
            var studentExists = await _context.Students
                                               .AnyAsync(s => s.StudentId == TransportAttendanceDto.studentid);
            if (!studentExists)
            {
                return NotFound(new { message = $"Student with ID {TransportAttendanceDto.studentid} does not exist." });
            }

            // Check for duplicate records with the same data
            bool isDuplicate = await _TransportAttendanceInterface
                .IsDuplicateAttendanceAsync(
                    TransportAttendanceDto.Attendancedate,
                    TransportAttendanceDto.studentid,
                    TransportAttendanceDto.classid,
                    TransportAttendanceDto.divisionid,
                    TransportAttendanceDto.BusId,
                    TransportAttendanceDto.RouteId,
                    TransportAttendanceDto.PickupId,
                    0);  // Pass 0 for currentId as it's a new record

            if (isDuplicate)
            {
                return Conflict(new { message = "Duplicate attendance record exists for the provided data." });
            }

            // Proceed with the creation after validation
            var convertedTransportAttendance = TransportAttendanceDto.ToCreateattendanceDTO();
            var newTransportAttendance = await _TransportAttendanceInterface.CreateTransportAttendanceAsync(convertedTransportAttendance);

            if (newTransportAttendance is null)
            {
                return NotFound(new { message = "Please check the fields and try again." });
            }

            return Ok(newTransportAttendance.ToGetattendanceDTO());
        }




        [HttpPut("update-TransportAttendance/{Id:int}")]
        public async Task<IActionResult> UpdateTransportAttendance([FromRoute] int Id, [FromBody] CreateTransportAttendanceDTO TransportAttendanceDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // Check for duplicate records with the same data before updating
            bool isDuplicate = await _TransportAttendanceInterface
                .IsDuplicateAttendanceAsync(
                    TransportAttendanceDto.Attendancedate,
                    TransportAttendanceDto.studentid,
                    TransportAttendanceDto.classid,
                    TransportAttendanceDto.divisionid,
                    TransportAttendanceDto.BusId,
                    TransportAttendanceDto.RouteId,
                    TransportAttendanceDto.PickupId,
                    Id);  // Pass the Id to ensure we're not checking for the same record we are updating

            if (isDuplicate)
            {
                return Conflict(new { message = "Duplicate attendance record exists for the provided data." });
            }

            // Proceed with the update after validation
            var TransportAttendanceModel = TransportAttendanceDto.ToCreateattendanceDTO();
            var updatedTransportAttendance = await _TransportAttendanceInterface.UpdateTransportAttendanceAsync(Id, TransportAttendanceModel);

            if (updatedTransportAttendance is null)
            {
                return NotFound(new { message = "No data found for the provided ID" });
            }

            return Ok(updatedTransportAttendance.ToGetattendanceDTO());
        }



        [HttpDelete("delete-TransportAttendance/{id:int}")]
        public async Task<IActionResult> DeleteTransportAttendance(int id)
        {
            var cls = await _TransportAttendanceInterface.DeleteTransportAttendanceAsync(id);
            if (cls is null) return NotFound(new { message = "No Data Found" });
            return Ok(new { message = "teacher Deleted" });
        }

        [HttpGet("get-transport-attendance")]
        public async Task<IActionResult> GetTransportAttendance(
    [FromQuery] int? classId,
    [FromQuery] int? divisionId,
    [FromQuery] DateTime? date,
    [FromQuery] string? vehicleNumber)
        {
            if (divisionId.HasValue && !classId.HasValue)
            {
                return BadRequest("Division ID cannot be provided without a Class ID.");
            }

            var attendanceRecords = await _TransportAttendanceInterface.GetFilteredAttendanceAsync(classId, divisionId, date, vehicleNumber);

            return Ok(attendanceRecords);
        }




    }
}
