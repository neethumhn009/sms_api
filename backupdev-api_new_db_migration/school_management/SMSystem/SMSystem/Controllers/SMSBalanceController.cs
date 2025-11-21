using Microsoft.AspNetCore.Mvc;
using SMSystem.Entity.ModelDTO.SMSBalanceDTO;
using SMSystem.Services.Interfaces;
using SMSystem.Services.Mappers;

namespace SMSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SMSBalanceController : ControllerBase
    {
        private readonly ISMSBalanceRepository _repository;
        private readonly ILogger<SMSBalanceController> _logger;

        public SMSBalanceController(
            ISMSBalanceRepository repository,
            ILogger<SMSBalanceController> logger)
        {
            _repository = repository;
            _logger = logger;
        }

        /// <summary>
        /// Debit SMS quantity (1 or more at a time)
        /// </summary>
        [HttpPost("debit")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> DebitSMS([FromBody] DebitSMSDTO dto)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var result = await _repository.DebitSMSAsync(dto);

                if (!result.Success)
                {
                    _logger.LogWarning(
                        "Failed to debit SMS. School: {SchoolId}, Quantity: {Quantity}, Reason: {Message}",
                        dto.SchoolId,
                        dto.Quantity,
                        result.Message);
                    
                    return BadRequest(result);
                }

                _logger.LogInformation(
                    "SMS debited successfully. School: {SchoolId}, Quantity: {Quantity}, Remaining: {Remaining}",
                    dto.SchoolId,
                    result.QuantityDebited,
                    result.RemainingBalance);

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error debiting SMS for school {SchoolId}", dto.SchoolId);
                return StatusCode(500, new { message = "An error occurred while debiting SMS" });
            }
        }

        /// <summary>
        /// Get SMS balance for a school
        /// </summary>
        [HttpGet("school/{schoolId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetBalance(int schoolId)
        {
            try
            {
                if (schoolId <= 0)
                    return BadRequest(new { message = "Invalid School ID" });

                var balance = await _repository.GetBalanceBySchoolIdAsync(schoolId);
                
                if (balance == null)
                    return NotFound(new { message = $"SMS balance not found for school {schoolId}" });

                return Ok(balance.ToDTO());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving SMS balance for school {SchoolId}", schoolId);
                return StatusCode(500, new { message = "An error occurred while retrieving SMS balance" });
            }
        }

        /// <summary>
        /// Get available SMS balance for a school
        /// </summary>
        [HttpGet("school/{schoolId}/available")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAvailableBalance(int schoolId)
        {
            try
            {
                if (schoolId <= 0)
                    return BadRequest(new { message = "Invalid School ID" });

                var availableBalance = await _repository.GetAvailableBalanceAsync(schoolId);
                
                return Ok(new 
                { 
                    schoolId, 
                    availableBalance 
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving available SMS balance for school {SchoolId}", schoolId);
                return StatusCode(500, new { message = "An error occurred while retrieving available balance" });
            }
        }

        /// <summary>
        /// Get SMS usage history for a school
        /// </summary>
        [HttpGet("school/{schoolId}/usage-history")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetUsageHistory(
            int schoolId,
            [FromQuery] DateTime? fromDate = null,
            [FromQuery] DateTime? toDate = null)
        {
            try
            {
                if (schoolId <= 0)
                    return BadRequest(new { message = "Invalid School ID" });

                var history = await _repository.GetUsageHistoryAsync(schoolId, fromDate, toDate);
                
                return Ok(history);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving SMS usage history for school {SchoolId}", schoolId);
                return StatusCode(500, new { message = "An error occurred while retrieving usage history" });
            }
        }
    }
}