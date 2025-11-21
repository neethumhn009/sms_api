using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Razorpay.Api;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.ModelDTO.FeeOrderDetailsDTO;
using SMSystem.Entity.ModelDTO.OrderDetailsDTO;
using SMSystem.Entity.Models;
using SMSystem.Entity.Models.Shared;
using SMSystem.Services.Interfaces;


namespace SMSystem.Services.Repository
{
    public class OrderDetailsRepository:OrderDetailsInterface
    {
        private readonly RazorpaySettings _razorpaySettings;
        private readonly ApplicationDbContext _context;

        public OrderDetailsRepository(IOptions<RazorpaySettings> razorpaySettings, ApplicationDbContext context)
        {
            _razorpaySettings = razorpaySettings.Value;
            _context = context;
        }

        public async Task<string> CreateOrderAsync(CreateOrderDetailsDTO paymentDto)
        {
            var client = new RazorpayClient(_razorpaySettings.Key, _razorpaySettings.Secret);

            var options = new Dictionary<string, object>
    {
        { "amount", paymentDto.Amount * 100 }, // Amount in paise
        { "currency", paymentDto.Currency },
        { "payment_capture", 1 } // Auto capture payment
    };

            Order order = client.Order.Create(options);
            string orderId = order["id"].ToString();

            var payment = new OrderDetails
            {
                OrderId = orderId,
                Amount = paymentDto.Amount,
                Currency = paymentDto.Currency,
                Status = "Created"
            };

            _context.OrderDetails.Add(payment);
            await _context.SaveChangesAsync();

            // 🔹 Link the payment to the student's fee transaction
            var studentFeeTransaction = await _context.StudentFeeTransactions
                .FirstOrDefaultAsync(sft => sft.StudentId == paymentDto.StudentId && sft.AssignFeeId == paymentDto.AssignFeeId);

            if (studentFeeTransaction == null)
            {
                throw new Exception($"No StudentFeeTransaction found for StudentId: {paymentDto.StudentId}, AssignFeeId: {paymentDto.AssignFeeId}");
            }

            if (studentFeeTransaction != null)
            {
                studentFeeTransaction.OrderDetailsId = payment.OrderDetailsId; // Link order to student fee transaction
                await _context.SaveChangesAsync();
            }

            studentFeeTransaction.OrderDetailsId = payment.OrderDetailsId;
            _context.StudentFeeTransactions.Update(studentFeeTransaction); // Optional but ensures update
            await _context.SaveChangesAsync();

            return orderId;
        }


        public async Task<bool> CapturePaymentAsync(string orderId)
        {
            var existingPayment = _context.OrderDetails.FirstOrDefault(p => p.OrderId == orderId);

            if (existingPayment == null || string.IsNullOrEmpty(existingPayment.PaymentCaptureId))
            {
                throw new Exception("Payment ID not found for the given order.");
            }

            var client = new RazorpayClient(_razorpaySettings.Key, _razorpaySettings.Secret);
            Payment payment = client.Payment.Fetch(existingPayment.PaymentCaptureId);

            // Log the payment status
            Console.WriteLine($"Payment Status: {payment["status"]}");

            // Ensure payment is authorized before capturing
            if (payment["status"].ToString() != "authorized")
            {
                throw new Exception("Payment is not in an authorized state.");
            }

            var options = new Dictionary<string, object>
    {
        { "amount", payment["amount"] } // Amount must match the order amount
    };

            try
            {
                payment.Capture(options);
                existingPayment.Status = "Captured";
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error capturing payment: {ex.Message}");
                return false;
            }
        }

        public async Task<bool> VerifyPaymentAsync(string orderId)
        {
            // First, check if the order is already marked as Paid in the database
            var orderDetails = await _context.OrderDetails.FirstOrDefaultAsync(o => o.OrderId == orderId);

            if (orderDetails == null)
            {
                Console.WriteLine($"Order {orderId} not found in the database.");
                return false;
            }

            if (orderDetails.Status == "Paid")
            {
                Console.WriteLine($"Order {orderId} is already marked as Paid in the database.");
                return true;
            }

            // If not found in DB, verify from Razorpay API
            var client = new RazorpayClient(_razorpaySettings.Key, _razorpaySettings.Secret);
            Order order = client.Order.Fetch(orderId);

            if (order == null)
            {
                Console.WriteLine($"Order not found in Razorpay for ID: {orderId}");
                return false;
            }

            List<Payment> payments = order.Payments();

            if (payments.Count == 0)
            {
                Console.WriteLine($"No payments found for Order ID: {orderId}");
                return false;
            }

            var payment = payments[0]; // Assuming single payment per order
            Console.WriteLine($"Payment found: {payment["id"]} with status {payment["status"]}");

            if (payment["status"].ToString() == "captured")
            {
                orderDetails.Status = "Paid";
                orderDetails.PaymentCaptureId = payment["id"].ToString();
                orderDetails.PaymentMethod = payment["method"];
                await _context.SaveChangesAsync();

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
                return true;
            }

            return false;
        }
        
    }
}
