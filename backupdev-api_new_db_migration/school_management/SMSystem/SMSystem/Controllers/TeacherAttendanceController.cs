//using Microsoft.AspNetCore.Mvc;
//using SMSystem.Entity.ModelDTO.TeacherAttendanceDTO;
//using SMSystem.Entity.Models;
//using SMSystem.Services.Interfaces;
//using SMSystem.Services.Repository;

//namespace SMSystem.Controllers
//{
//    [Route("api/teacher-attendance")]
//    [ApiController]
//    public class TeacherAttendanceController : ControllerBase
//    {
//        private readonly ITeacherAttendanceInterface _attendanceRepository;

//        public TeacherAttendanceController(ITeacherAttendanceInterface attendanceRepository)
//        {
//            _attendanceRepository = attendanceRepository;
//        }
//        [HttpPost("mark")]
//        public async Task<IActionResult> MarkAttendance([FromBody] MarkAttendanceDTO attendanceDto)
//        {
//            // Convert DTO to Model
//            var attendance = new TeacherAttendance
//            {
//                TeacherId = attendanceDto.TeacherId,
//                StudentId = attendanceDto.StudentId,
//                Date = attendanceDto.Date,
//                Status = attendanceDto.Status
//            };

//            var result = await _attendanceRepository.MarkAttendance(attendance);
//            if (!result)
//                return Forbid("You are not assigned to this subject.");

//            return Ok(new { message = "Attendance marked successfully." });
//        }


//        [HttpGet("by-class-division-date")]
//        public async Task<IActionResult> GetAttendanceByClassDivisionAndDate([FromQuery] int classId, [FromQuery] int divisionId, [FromQuery] DateTime date)
//        {
//            var attendanceRecords = await _attendanceRepository.GetAttendanceByClassDivisionAndDate(classId, divisionId, date);

//            if (attendanceRecords == null || !attendanceRecords.Any())
//                return NotFound(new { message = "No attendance records found for the specified class, division, and date." });

//            return Ok(attendanceRecords);
//        }

//        [HttpGet("by-class-division")]
//        public async Task<IActionResult> GetAttendanceByClassDivision([FromQuery] int classId, [FromQuery] int divisionId)
//        {
//            var attendanceRecords = await _attendanceRepository.GetAttendanceByClassDivision(classId, divisionId);

//            if (attendanceRecords == null || !attendanceRecords.Any())
//                return NotFound(new { message = "No attendance records found for this class and division." });

//            return Ok(attendanceRecords);
//        }

//    }
//}
