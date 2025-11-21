using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using SMSystem.Entity.ModelDTO.PaymentHistoryDTO;
using SMSystem.Services.Interfaces;
using SMSystem.Services.Mappers;

namespace SMSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FeeManagementController : ControllerBase
    {
        private readonly IFeeManagement _feeManagement;
        public FeeManagementController(IFeeManagement feeManagement)
        {
            _feeManagement = feeManagement;
        }

        [HttpGet("get-student-fees/{schoolId:int}/{studentId:int}")]
        public async Task<IActionResult> GetStudentFee([FromRoute] int schoolId, [FromRoute] int studentId)
        {
            var fees = await _feeManagement.GetStudentFeesAsync(schoolId, studentId);
            if (fees.IsNullOrEmpty()) return NotFound(new { message = "No data found" });

            return Ok(fees.Select(f => f.ToGetStudentFee()));
        }

        [HttpGet("get-studentfee-details/{studentId:int}/{studentFeeId:int}")]
        public async Task<IActionResult> GetStudentFeeDetails([FromRoute] int studentId, [FromRoute] int studentFeeId)
        {
            var fees = await _feeManagement.GetStudentFeeDetailsAsync(studentFeeId, studentId);

            if (fees == null) return NotFound(new { message = "No data found" });

            return Ok(fees.ToGetStudentFeeDetails());
        }


        [HttpPost("add-payment-history/{studentId:int}/{studentFeeId:int}")]
        public async Task<IActionResult> AddPaymentHistory([FromRoute] int studentId, [FromRoute] int studentFeeId, [FromBody] CreatePaymentHistoryDto paymentHistoryDto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var convertedPaymentHistory = paymentHistoryDto.ToCreatePaymentHistory();

            var PaymentHistory = await _feeManagement.AddPaymentHistoryAsync(studentId, studentFeeId, convertedPaymentHistory);
            if (PaymentHistory == null) return BadRequest(new { message = "something went wrong!" });

            return Ok(PaymentHistory.ToGetPayementHistory());
        }
    }
}
