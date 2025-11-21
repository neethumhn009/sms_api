using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SMSystem.Entity.ModelDTO.FeeAdjustmentDTO;
using SMSystem.Services.Interfaces;

namespace SMSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FeeAdjustmentController : ControllerBase
    {
        private readonly IFeeAdjustment _feeAdjustmentService;

        public FeeAdjustmentController(IFeeAdjustment feeAdjustmentService)
        {
            _feeAdjustmentService = feeAdjustmentService;
        }


        [HttpPost("create-feeadjustment")]
        public async Task<IActionResult> CreateFeeAdjustment([FromBody] CreateFeeAdjustmentDto feeAdjustment)
        {
            try
            {

                var result = await _feeAdjustmentService.CreateFeeAdjustmentAsync(feeAdjustment);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("get-feeadjustments/{schoolId:int}")]
        public async Task<IActionResult> GetFeeAdjustments([FromRoute] int schoolId)
        {
            try
            {

                var result = await _feeAdjustmentService.GetFeeAdjustmentsAsync(schoolId);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("get-feeadjustment-details/{feeAdjustmentId:int}")]
        public async Task<IActionResult> GetFeeAdjustmentDetails([FromRoute] int feeAdjustmentId)
        {
            try
            {

                var result = await _feeAdjustmentService.GetFeeAdjustmentDetailsAsync(feeAdjustmentId);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
        [HttpPut("update-feeadjustment/{feeAdjustmentId:int}")]
        public async Task<IActionResult> CreateFeeAdjustment([FromRoute] int feeAdjustmentId, [FromBody] UpdateFeeAdjustmentDto feeAdjustment)
        {
            try
            {

                var result = await _feeAdjustmentService.UpdateFeeAdjustmentAsync(feeAdjustmentId, feeAdjustment);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
        [HttpDelete("delete-feeadjustment/{feeAdjustmentId:int}")]
        public async Task<IActionResult> DeleteFeeAdjustment([FromRoute] int feeAdjustmentId)
        {
            try
            {

                var result = await _feeAdjustmentService.DeleteFeeAdjustmentDetailsAsync(feeAdjustmentId);
                return Ok(new { message = result });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}
