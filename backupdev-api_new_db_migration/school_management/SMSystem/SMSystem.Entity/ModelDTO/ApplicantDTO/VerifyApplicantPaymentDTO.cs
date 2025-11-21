namespace SMSystem.Entity.ModelDTO.ApplicantDTO
{
    public class VerifyApplicantPaymentDTO
    {
        public int ApplicantId { get; set; }
        public string OrderId { get; set; }
        public string PaymentId { get; set; }
        public string Signature { get; set; }
    }
}