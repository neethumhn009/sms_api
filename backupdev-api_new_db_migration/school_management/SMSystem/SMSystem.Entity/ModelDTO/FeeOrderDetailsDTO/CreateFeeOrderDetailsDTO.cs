

namespace SMSystem.Entity.ModelDTO.FeeOrderDetailsDTO
{
    public class CreateFeeOrderDetailsDTO
    {
        public decimal Amount { get; set; }
        public string Currency { get; set; } = "INR";
        public int StudentId { get; set; }
        public int? AssignFeeId { get; set; }
        public int? TutionFeeId { get; set; }

    }
}
