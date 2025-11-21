//using Microsoft.AspNetCore.Mvc;
//using SMSystem.Services.Interfaces;

//namespace SMSystem.Controllers.Mobile.Parent
//{
//    [Route("api/[controller]")]
//    [ApiController]
//    public class AttendanceMobileController : ControllerBase
//    {
//        private readonly AttendanceInterface _attendanceInterface;
//        public AttendanceMobileController(AttendanceInterface attendanceInterface)
//        {
//            _attendanceInterface = attendanceInterface;
//        }

//        [HttpGet("get-studenatttendances-weekly")]
//        public async Task<IActionResult> MGetStudentAttendanceByWeekly([FromQuery] int schoolId, [FromQuery] int studentId, [FromQuery] int academicyearId, [FromQuery] DateOnly startDate, [FromQuery] DateOnly endDate)
//        {
//            var result = await _attendanceInterface.MGetStudentAttendancesByWeeklyAsync(studentId, academicyearId, schoolId, startDate, endDate);
//            return Ok(new { attendanceDetails = result });
//        }

//        [HttpGet("get-studentattendances-monthly")]
//        public async Task<IActionResult> MGetStudentAttendanceByMontly([FromQuery] int schoolId, [FromQuery] int studentId, [FromQuery] int academicyearId, [FromQuery] string month, [FromQuery] string year)
//        {
//            var result = await _attendanceInterface.MGetStudentAttendancesByMonthlyAsync(studentId, academicyearId, schoolId, month, year);
//            return Ok(new {attendanceDetails = result});
//        }
//    }
//}
