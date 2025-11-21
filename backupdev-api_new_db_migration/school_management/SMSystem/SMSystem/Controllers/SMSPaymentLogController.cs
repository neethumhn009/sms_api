using Microsoft.AspNetCore.Mvc;
using SMSystem.Entity.ModelDTO.SMSPaymentLogDTO;
using SMSystem.Services.Interfaces;
using SMSystem.Services.Mappers;

namespace SMSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SMSPaymentLogController : ControllerBase
    {
        private readonly ISMSPaymentLogRepository _repository;
        private readonly ILogger<SMSPaymentLogController> _logger;

        public SMSPaymentLogController(
            ISMSPaymentLogRepository repository,
            ILogger<SMSPaymentLogController> logger)
        {
            _repository = repository;
            _logger = logger;
        }

        /// <summary>
        /// Create a new SMS Payment Log and send confirmation email to school
        /// </summary>
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Create([FromBody] CreateSMSPaymentLogDTO dto)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var entity = dto.ToEntity();
                var result = await _repository.CreateAsync(entity);

                _logger.LogInformation(
                    "SMS Payment Log created successfully. ID: {Id}, School: {SchoolId}, Amount: {Amount}, SMS Quantity: {SMSQuantity}. Email notification sent to school.",
                    result.Id,
                    result.SchoolId,
                    result.Amount,
                    result.SMSQuantity);

                return CreatedAtAction(
                    nameof(GetById),
                    new { id = result.Id },
                    new
                    {
                        data = result.ToDTO(),
                        message = $"Payment confirmed successfully. {result.SMSQuantity} SMS credits will reflect soon. Email notification sent to school."
                    });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating SMS payment log");
                return StatusCode(500, new { message = "An error occurred while creating the payment log" });
            }
        }

        /// <summary>
        /// Get SMS Payment Log by ID
        /// </summary>
        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                if (id <= 0)
                    return BadRequest(new { message = "Invalid ID" });

                var entity = await _repository.GetByIdAsync(id);
                if (entity == null)
                    return NotFound(new { message = $"SMS Payment Log with ID {id} not found" });

                return Ok(entity.ToDTO());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving SMS payment log with ID {Id}", id);
                return StatusCode(500, new { message = "An error occurred while retrieving the payment log" });
            }
        }

        /// <summary>
        /// Get all SMS Payment Logs with optional filtering
        /// </summary>
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAll([FromQuery] SMSPaymentLogFilterDTO filter)
        {
            try
            {
                var entities = await _repository.GetAllAsync(filter);
                var dtos = entities.Select(e => e.ToDTO());
                return Ok(dtos);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving SMS payment logs");
                return StatusCode(500, new { message = "An error occurred while retrieving payment logs" });
            }
        }

        /// <summary>
        /// Get SMS Payment Logs by School ID
        /// </summary>
        [HttpGet("school/{schoolId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GetBySchoolId(int schoolId)
        {
            try
            {
                if (schoolId <= 0)
                    return BadRequest(new { message = "Invalid School ID" });

                var entities = await _repository.GetBySchoolIdAsync(schoolId);
                var dtos = entities.Select(e => e.ToDTO());
                return Ok(dtos);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving SMS payment logs for school {SchoolId}", schoolId);
                return StatusCode(500, new { message = "An error occurred while retrieving payment logs" });
            }
        }

        /// <summary>
        /// Get SMS Payment Logs by Academic Year ID
        /// </summary>
        [HttpGet("academic-year/{academicYearId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GetByAcademicYearId(int academicYearId)
        {
            try
            {
                if (academicYearId <= 0)
                    return BadRequest(new { message = "Invalid Academic Year ID" });

                var entities = await _repository.GetByAcademicYearIdAsync(academicYearId);
                var dtos = entities.Select(e => e.ToDTO());
                return Ok(dtos);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving SMS payment logs for academic year {AcademicYearId}", academicYearId);
                return StatusCode(500, new { message = "An error occurred while retrieving payment logs" });
            }
        }

        /// <summary>
        /// Get total payment amount and SMS quantity by School
        /// </summary>
        [HttpGet("totals/school/{schoolId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GetTotals(int schoolId, [FromQuery] int? academicYearId = null)
        {
            try
            {
                if (schoolId <= 0)
                    return BadRequest(new { message = "Invalid School ID" });

                var totalAmount = await _repository.GetTotalAmountBySchoolAsync(schoolId, academicYearId);
                var totalSMSQuantity = await _repository.GetTotalSMSQuantityBySchoolAsync(schoolId, academicYearId);
                
                return Ok(new 
                { 
                    schoolId, 
                    academicYearId, 
                    totalAmount,
                    totalSMSQuantity
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error calculating totals for school {SchoolId}", schoolId);
                return StatusCode(500, new { message = "An error occurred while calculating totals" });
            }
        }

        /// <summary>
        /// Update an existing SMS Payment Log
        /// </summary>
        [HttpPut("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateSMSPaymentLogDTO dto)
        {
            try
            {
                if (id <= 0)
                    return BadRequest(new { message = "Invalid ID" });

                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var existingEntity = await _repository.GetByIdAsync(id);
                if (existingEntity == null)
                    return NotFound(new { message = $"SMS Payment Log with ID {id} not found" });

                dto.UpdateEntity(existingEntity);
                var result = await _repository.UpdateAsync(id, existingEntity);

                if (!result)
                    return StatusCode(500, new { message = "Failed to update payment log" });

                var updatedEntity = await _repository.GetByIdAsync(id);
                return Ok(updatedEntity?.ToDTO());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating SMS payment log with ID {Id}", id);
                return StatusCode(500, new { message = "An error occurred while updating the payment log" });
            }
        }

        /// <summary>
        /// Delete an SMS Payment Log
        /// </summary>
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                if (id <= 0)
                    return BadRequest(new { message = "Invalid ID" });

                var result = await _repository.DeleteAsync(id);
                if (!result)
                    return NotFound(new { message = $"SMS Payment Log with ID {id} not found" });

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting SMS payment log with ID {Id}", id);
                return StatusCode(500, new { message = "An error occurred while deleting the payment log" });
            }
        }
    }
}