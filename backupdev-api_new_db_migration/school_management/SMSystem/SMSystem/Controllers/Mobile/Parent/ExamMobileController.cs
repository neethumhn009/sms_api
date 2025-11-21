//using Microsoft.AspNetCore.Http;
//using Microsoft.AspNetCore.Mvc;
//using SMSystem.Services.Interfaces;

//namespace SMSystem.Controllers.Mobile.Parent
//{
//    [Route("api/exammobile")]
//    [ApiController]
//    public class ExamMobileController : ControllerBase
//    {
//        private readonly ExamTimeTableInterface _examTimeTableInterface;
//        public ExamMobileController(ExamTimeTableInterface examTimeTableInterface)
//        {
//            _examTimeTableInterface = examTimeTableInterface;
//        }

//        [HttpGet("get-student-exams/{schoolId:int}/{studentId:int}")]
//        public async Task<IActionResult> GetStudentExams([FromRoute] int schoolId, [FromRoute] int studentId)
//        {
//            try
//            {
//                var result = await _examTimeTableInterface.MGetStudentExamAsync(studentId, schoolId);
//                if (!result.Any())
//                {
//                    return NotFound(new { message = "No data found" });
//                }
//                var response = result.Select(e => new
//                {
//                    Subjects = e.examsubjects.Select(s => new 
//                    { 
//                        s.subjects.Name, 
//                        s.ExamDate, 
//                        s.ExamStartTime 
//                    })
//                });
//                return Ok(response);
//            }
//            catch (Exception ex)
//            {
//                return StatusCode(StatusCodes.Status400BadRequest, new { message = ex.Message });
//            }
//        }
//    }
//}
