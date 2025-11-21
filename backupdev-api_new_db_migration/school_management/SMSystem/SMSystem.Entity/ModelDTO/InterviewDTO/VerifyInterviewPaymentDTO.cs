namespace SMSystem.Entity.ModelDTO.InterviewDTO
{
    public class VerifyInterviewPaymentDTO
    {
        public int InterviewId { get; set; }            // Optional if you plan to update interview status
        public string OrderId { get; set; }             // Razorpay order id
        public string PaymentId { get; set; }           // Razorpay payment id
        public string Signature { get; set; }           // razorpay_signature from client
    }
}