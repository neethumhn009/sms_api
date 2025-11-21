using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SMSystem.Entity.ModelDTO.StudentTransportFeeDTO;
using SMSystem.Services.Interfaces;

namespace SMSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentTransportFeeController : ControllerBase
    {
        private readonly IStudentTransportFee _studentTransportFee;
        public StudentTransportFeeController(IStudentTransportFee studentTransportFee)
        {
            _studentTransportFee = studentTransportFee;
        }

        [HttpGet("get-student-transport-fee/{schoolId:int}/{academicYearId:int}")]
        public async Task<IActionResult> GetStudentTransportFee([FromRoute] int schoolId, [FromRoute] int academicYearId)
        {

            try
            {
                var result = await _studentTransportFee.GetStudentTransportFeeAsync(schoolId, academicYearId);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status400BadRequest, new { message = ex.Message });
            }
        }

        [HttpPut("update-travel-distance/{studentId:int}/{allocationId:int}")]
        public async Task<IActionResult> UpdateTravelDistance([FromRoute] int studentId, [FromRoute] int allocationId, [FromBody] TravelDistanceUpdateDto request)
        {
            try
            {
                var result = await _studentTransportFee.UpdateTravelDistanceAsync(studentId, allocationId, request.TravelDistance);

                return Ok(new { message = result });
            }
            catch (Exception ex)
            {
                return Ok(new { message = ex.Message });
            }
        }
    }
}
