using Microsoft.AspNetCore.Mvc;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.ModelDTO.PaymentTypeDTO;
using SMSystem.Services.Interfaces;
using SMSystem.Services.Mappers;
using SMSystem.Services.Repository;

namespace SMSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PaymentTypeController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly PaymentTypeInterface _paymentTypeRepository;

        public PaymentTypeController(ApplicationDbContext context, PaymentTypeInterface paymentTypeRepository)
        {
            _context = context;
            _paymentTypeRepository = paymentTypeRepository;
        }

        // GET: api/PaymentType
        [HttpGet("get-all-PaymentType/{schoolId:int}")]
        public async Task<IActionResult> GetAllPaymentTypes([FromRoute] int schoolId)
        {
            var paymentTypes = await _paymentTypeRepository.GetAllAsync(schoolId);
            var paymentTypeDTO = paymentTypes.Select(c => c.ToGetPaymentTypeDTO());

            return Ok(paymentTypeDTO);
        }

        // GET: api/PaymentType/5
        [HttpGet("get-PaymentType-by-id/{id}")]
        public async Task<IActionResult> GetPaymentType(int id)
        {
            var paymentType = await _paymentTypeRepository.GetPaymentTypeByIdAsync(id);

            if (paymentType == null)
            {
                return NotFound(new { message = "No data found" });
            }

            var paymentTypeDTO = paymentType.ToGetPaymentTypeDTO();
            return Ok(paymentTypeDTO);
        }

        // POST: api/PaymentType
        [HttpPost("add-PaymentType")]
        public async Task<IActionResult> CreatePaymentType([FromBody] CreatePaymentTypeDTO createPaymentTypeDTO)
        {
            var paymentType = createPaymentTypeDTO.ToCreatePaymentTypeDTO();
            try
            {
                var createdPaymentType = await _paymentTypeRepository.CreatePaymentTypeAsync(paymentType);
                var createdPaymentTypeDTO = createdPaymentType.ToGetPaymentTypeDTO();
                return CreatedAtAction(nameof(GetPaymentType), new { id = createdPaymentTypeDTO.PaymentTypeId }, createdPaymentTypeDTO);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status400BadRequest, new { message = ex.Message });
            }
        }

        // PUT: api/PaymentType/5
        [HttpPut("update-PaymentType/{id}")]
        public async Task<IActionResult> UpdatePaymentType(int id, [FromBody] CreatePaymentTypeDTO updatePaymentTypeDTO)
        {
            var paymentType = updatePaymentTypeDTO.ToCreatePaymentTypeDTO();
            try
            {
                var updatedPaymentType = await _paymentTypeRepository.UpdatePaymentTypetAsync(id, paymentType);

                if (updatedPaymentType == null)
                {
                    return NotFound(new { message = "No data found" });
                }

                return Ok(updatedPaymentType.ToGetPaymentTypeDTO());
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status400BadRequest, new { message = ex.Message });
            }
        }

        // DELETE: api/PaymentType/5
        [HttpDelete("delete-PaymentType/{id}")]
        public async Task<IActionResult> DeletePaymentType(int id)
        {
            var deletedPaymentType = await _paymentTypeRepository.DeletePaymentTypeAsync(id);

            if (deletedPaymentType == null)
            {
                return NotFound(new { message = "No data found" });
            }

            return Ok(new { message = "Data deleted" });
        }

        [HttpGet("get-PaymentType-by-id-and-AcademicYear/{PaymentTypeId:int}/{academicYearId:int}")]
        public async Task<IActionResult> GetPaymentTypeByIdAndAcademicYear(int PaymentTypeId, int academicYearId)
        {
            {
                try
                {
                    var PaymentType = await _paymentTypeRepository.GetPaymentTypeByIdAndAcademicYearAsync(PaymentTypeId, academicYearId);
                    if (PaymentType == null)
                    {
                        return NotFound(new { message = "No data found" });
                    }

                    var PaymentTypeDTO = PaymentType.ToGetPaymentTypeDTO();
                    return Ok(PaymentTypeDTO);
                }
                catch (Exception ex)
                {
                    return StatusCode(500, new { message = ex.Message });
                }
            }
        }
    }
}
