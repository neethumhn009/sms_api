using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Razorpay.Api;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.ModelDTO.OrderDetailsDTO;
using SMSystem.Entity.Models;
using SMSystem.Services.Interfaces;
using System.Text;

namespace SMSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderDetailsController : ControllerBase
    {
        private readonly OrderDetailsInterface _orderDetailsInterface;
        private readonly ApplicationDbContext _context;
        private readonly RazorpaySettings _razorpaySettings;



        public OrderDetailsController(OrderDetailsInterface paymentRepository, ApplicationDbContext context, IOptions<RazorpaySettings> razorpaySettings)
        {
            _orderDetailsInterface = paymentRepository;
            _context = context;
            _razorpaySettings = razorpaySettings.Value;


        }

        [HttpPost("create-order")]
        public async Task<IActionResult> CreateOrder([FromBody] CreateOrderDetailsDTO paymentDto)
        {
            var orderId = await _orderDetailsInterface.CreateOrderAsync(paymentDto);
            return Ok(new { orderId });
        }

        [HttpPost("capture-payment")]
        public async Task<IActionResult> CapturePayment( string orderId)
        {
            var result = await _orderDetailsInterface.CapturePaymentAsync(orderId);
            return result ? Ok("Payment captured successfully") : BadRequest("Failed to capture payment");
        }

        [HttpPost("webhook")]
        public async Task<IActionResult> RazorpayWebhook([FromBody] JObject payload)
        {
            try
            {
                string eventType = payload["event"]?.ToString(); // Safe access

                if (eventType == "payment.captured")
                {
                    string paymentId = payload["payload"]?["payment"]?["entity"]?["id"]?.ToString();
                    string orderId = payload["payload"]?["payment"]?["entity"]?["order_id"]?.ToString();

                    if (!string.IsNullOrEmpty(orderId) && !string.IsNullOrEmpty(paymentId))
                    {
                        var order = await _context.OrderDetails.FirstOrDefaultAsync(o => o.OrderId == orderId);
                        if (order != null)
                        {
                            order.Status = "Paid";
                            order.PaymentCaptureId = paymentId; // Store payment ID
                            await _context.SaveChangesAsync();
                        }
                    }
                }

                return Ok();
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error processing webhook", error = ex.Message });
            }
        }


        [HttpGet("verify-payment/{orderId}")]
        public async Task<IActionResult> VerifyPayment(string orderId)
        {
            bool isPaid = await _orderDetailsInterface.VerifyPaymentAsync(orderId);
            if (isPaid)
            {
                return Ok(new { message = "Payment successful", orderId });
            }
            return BadRequest(new { message = "Payment not completed" });
        }

        [HttpPost("verify-payment2")]
        public async Task<IActionResult> VerifyPayment2([FromBody] VerifyPaymentDTO dto)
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


                var orderDetails = await _context.OrderDetails
                    .FirstOrDefaultAsync(o => o.OrderId == orderId);

                if (orderDetails != null)
                {
                    orderDetails.Status = "Paid";
                    orderDetails.PaymentCaptureId = payment["id"].ToString();

                    await _context.SaveChangesAsync();

                    // 🔹 Update StudentFeeTransaction when payment is successful
                    var studentFeeTransaction = await _context.StudentFeeTransactions
                        .FirstOrDefaultAsync(sft => sft.OrderDetailsId == orderDetails.OrderDetailsId);

                    if (studentFeeTransaction != null)
                    {
                        studentFeeTransaction.PaidAmount += orderDetails.Amount;
                        studentFeeTransaction.PendingAmount -= orderDetails.Amount;

                        studentFeeTransaction.Status = studentFeeTransaction.PendingAmount == 0 ? "Paid" : "Partial";
                        studentFeeTransaction.LastPaidOn = DateTime.UtcNow;

                        // Update Installment Status
                        int totalInstallments = 10; // Example: 10 installments
                        int paidInstallments = (int)((studentFeeTransaction.PaidAmount / studentFeeTransaction.AssignedAmount) * totalInstallments);
                        studentFeeTransaction.InstallmentStatus = $"{paidInstallments} of {totalInstallments} Paid";

                        await _context.SaveChangesAsync();
                    }

                    return Ok(new { message = "Payment successful", orderId = orderDetails.OrderId,
                        FeeName = studentFeeTransaction.AssignFee.Description,
                        AmountPaid = orderDetails.Amount,
                        PaidOn = studentFeeTransaction.LastPaidOn,
                        PaymentMode = orderDetails.PaymentMethod
                    });
                }
            }

            return BadRequest(new { message = "Payment not completed" });
        }


        [HttpGet("payment-success/{orderId}")]
        public async Task<IActionResult> GetPaymentDetails(string orderId)
        {
            // 🔹 Fetch OrderDetails using orderId
            var orderDetails = await _context.OrderDetails
                .FirstOrDefaultAsync(o => o.OrderId == orderId);

            if (orderDetails == null)
            {
                return NotFound(new { message = "Payment details not found" });
            }

            if (string.IsNullOrEmpty(orderDetails.PaymentCaptureId))
            {
                return Ok(new { message = "Order was created but Payment was not made" });
            }

            // 🔹 Fetch the related StudentFeeTransaction
            var studentFeeTransaction = await _context.StudentFeeTransactions
                .Include(sft => sft.AssignFee) // So we can get FeeName
                .FirstOrDefaultAsync(sft => sft.OrderDetailsId == orderDetails.OrderDetailsId);

            if (studentFeeTransaction == null)
            {
                return NotFound(new { message = "Transaction not found" });
            }

            // 🔹 Build the response
            var paymentInfo = new
            {
                Message = "Payment successful",
                TransactionId = orderDetails.PaymentCaptureId,
                OrderDetailsId = orderDetails.OrderDetailsId,
                OrderId = orderDetails.OrderId,
                FeeName = studentFeeTransaction.AssignFee.Description,
                AmountPaid = orderDetails.Amount,
                PaidOn = studentFeeTransaction.LastPaidOn,
                PaymentMode = orderDetails.PaymentMethod
            };

            return Ok(paymentInfo);
        }






    }
}
