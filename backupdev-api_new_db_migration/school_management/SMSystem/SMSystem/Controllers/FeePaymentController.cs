using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.CodeAnalysis.Options;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Newtonsoft.Json.Linq;
using Razorpay.Api;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.ModelDTO.FeePaymentDTO;
using SMSystem.Entity.ModelDTO.OrderDetailsDTO;
using SMSystem.Entity.Models;
using SMSystem.Entity.Models.Shared;
using SMSystem.Services.Interfaces;
using SMSystem.Services.Mappers;
using System.Linq;

namespace SMSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FeePaymentController : ControllerBase
    {
        private readonly IFeePaymentRepository _repository;
        private readonly ApplicationDbContext _context;
        private readonly RazorpaySettings _razorpaySettings;

        public FeePaymentController(IFeePaymentRepository repository,
            ApplicationDbContext context,
            IOptions<RazorpaySettings> razorpaySettings)
        {
            _repository = repository;
            _context = context;
            _razorpaySettings = razorpaySettings.Value;
        }

       
        [HttpGet("FeeStats")]
        public async Task<IActionResult> GetFeeStats(int schoolId, int academicYearId)
        {
            var stats = await _repository.GetFeeStatsAsync(schoolId,academicYearId);
            return Ok(new
            {
                statusCode = StatusCodes.Status200OK,
                message = "Fee statistics retrieved successfully.",
                data = stats
            });
        }


        [HttpPost("create-order")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> CreateOrder([FromBody] CreateFeePaymentDto paymentDto)
        {
            if (paymentDto == null)
                return BadRequest(new { message = "Invalid request payload." });

            
            decimal totalAssignmentAmount = paymentDto.Assignments.Sum(a => a.Amount);
            if (paymentDto.Amount != totalAssignmentAmount)
            {
                return BadRequest(new
                {
                    message = $"Total amount ({paymentDto.Amount}) does not match sum of assignments ({totalAssignmentAmount})."
                });
            }

            try
            {
                var paymentIds = await _repository.CreateFeeOrderAsync(paymentDto);
                return Ok(new
                {
                    statusCode = StatusCodes.Status200OK,
                    message = "Fee order(s) created successfully.",
                    paymentIds
                });
            }
            catch (KeyNotFoundException ex)
            {
                // For missing transactions or related records
                return NotFound(new
                {
                    statusCode = StatusCodes.Status404NotFound,
                    message = ex.Message
                });
            }
            catch (InvalidOperationException ex)
            {
                // For business logic violations like mismatched amounts
                return BadRequest(new
                {
                    statusCode = StatusCodes.Status400BadRequest,
                    message = ex.Message
                });
            }
            catch (ArgumentException ex)
            {
                // For invalid or missing data
                return BadRequest(new
                {
                    statusCode = StatusCodes.Status400BadRequest,
                    message = ex.Message
                });
            }
            catch (Exception ex)
            {
                // For any unhandled or unexpected errors
                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    statusCode = StatusCodes.Status500InternalServerError,
                    message = "An unexpected error occurred while creating the order.",
                    error = ex.Message
                });
            }
        }


        /*[HttpGet("verify-payment/{paymentId}")]
        public async Task<IActionResult> VerifyPayment(string paymentId)
        {
            bool isPaid = await _repository.VerifyFeePaymentAsync(paymentId);
            if (isPaid)
                return Ok(new { message = "Payment successful", paymentId });

            return BadRequest(new { message = "Payment not completed" });
        }
*/
        [HttpPost("verify-payment")]
        public async Task<IActionResult> VerifyPayment([FromBody] VerifyPaymentDTO dto)
        {
            var client = new RazorpayClient(_razorpaySettings.Key, _razorpaySettings.Secret);
            Payment payment = client.Payment.Fetch(dto.PaymentId);

            if (payment == null)
            {
                return BadRequest(new { message = "Payment not found" });
            }

            if (payment["status"].ToString() == "captured")
            {
                string orderId = payment["order_id"].ToString();


                var orderPayments = await _context.FeePaymentSet
    .Where(o => o.PaymentId == orderId)
    .ToListAsync();

                if (!orderPayments.Any())
                {
                    return BadRequest(new { message = "Order not found in payment records" });
                }

                string paymentCaptureId = payment["id"].ToString();

                // Update all FeePayment entries for the order
                foreach (var feePayment in orderPayments)
                {
                    feePayment.PaymentStatus = FeePaymentStatus.Paid;
                    feePayment.PaymentDate = DateTime.UtcNow;
                    feePayment.PaymentCaptureId = paymentCaptureId;
                    feePayment.PaymentMethod = PaymentMethod.Razorpay;
                }
                await _context.SaveChangesAsync();

                // Update corresponding StudentFeeTransaction per feePayment record
                foreach (var feePayment in orderPayments)
                {
                    var studentFeeTransaction = await _context.StudentFeeTransactionHeaderSet
                        .FirstOrDefaultAsync(sft => sft.PaymentId == feePayment.Id);

                    if (studentFeeTransaction != null)
                    {
                        studentFeeTransaction.PaidAmount = (studentFeeTransaction.PaidAmount ?? 0) + feePayment.Amount;
                        studentFeeTransaction.NetBalanceAmount = (studentFeeTransaction.NetAmount ?? 0) - studentFeeTransaction.PaidAmount;
                        studentFeeTransaction.PaymentStatus =
                            studentFeeTransaction.NetBalanceAmount <= 0 ? FeePaymentStatus.Paid :
                            studentFeeTransaction.PaidAmount > 0 ? FeePaymentStatus.Partial :
                            FeePaymentStatus.Pending;
                    }
                }
                await _context.SaveChangesAsync();

                return Ok(new
                {
                    message = "Payment successful",
                    orderId,
                    totalPaid = orderPayments.Sum(p => p.Amount),
                    paymentMode = PaymentMethod.Razorpay.ToString(),
                    transactionIds = orderPayments.Select(p => p.Id).ToList()
                });

            }
        

            return BadRequest(new { message = "Payment not completed" });
        }


        [HttpGet("payment-success/{paymentId}")]
        public async Task<IActionResult> GetPaymentDetails(string paymentId)
        {
            var feePayments = await _repository.GetPaymentDetailsAsync(paymentId);
            if (feePayments == null || !feePayments.Any())
                return NotFound(new { message = "Payment not found" });

            var paymentDetails = feePayments.Select(fp => new
            {
                PaymentId = fp.PaymentId,
                AmountPaid = fp.Amount,
                PaymentMode = fp.PaymentMethod.ToString(),
                PaymentDate = fp.PaymentDate,
                Status = fp.PaymentStatus.ToString(),
                Currency = fp.Currency,
                TransactionIds = fp.StudentFeeTransactionHeader.Select(t => t.Id)
            });

            return Ok(new
            {
                Message = "Payment successful",
                PaymentId = paymentId,
                TotalRecords = paymentDetails.Count(),
                Details = paymentDetails
            });
        }





        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var transaction = await _repository.GetByIdWithDetailsAsync(id);
            if (transaction == null)
                return NotFound(new { Message = "Transaction not found" });

            return Ok(transaction.ToGetDto());
        }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] FeePaymentGetFilter getFilter)
        {
            var transactions = await _repository.GetAllWithDetailsAsync(getFilter);
            var result = transactions.Select(x => x.ToGetDto()).ToList();
            return Ok(result);
        }

        [HttpPatch("status-update")]
        public async Task<IActionResult> BulkUpdateStatus([FromBody] UpdateFeeTransactionStatusRequest request)
        {
            if (request.Ids == null || !request.Ids.Any())
            {
                return BadRequest(new
                {
                    statusCode = 400,
                    message = "Id list cannot be empty."
                });
            }

            var result = await _repository.UpdateIsActiveStatusAsync(request.Ids, request.IsActive);

            if (!result.Success)
            {
                return NotFound(new
                {
                    statusCode = 404,
                    message = result.Message
                });
            }

            return Ok(new
            {
                statusCode = 200,
                message = result.Message,
                updatedCount = result.UpdatedIds.Count,
                blockedCount = result.BlockedIds.Count,
                updatedIds = result.UpdatedIds,
                blockedIds = result.BlockedIds
            });
        }



        [HttpGet("students/summary")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetStudentFeeSummury([FromQuery] FeePaymentGetFilter filter)
        {
            var transactions = await _repository.GetAllWithDetailsAsync(filter);

            var groupedResult = FeePaymentMapper.ToStudentFeeSummaryDtos(transactions);

            return Ok(new
            {
                statusCode = StatusCodes.Status200OK,
                message = "Fetched  student fee transactions successfully.",
                data = groupedResult
            });
        }


    }
}
