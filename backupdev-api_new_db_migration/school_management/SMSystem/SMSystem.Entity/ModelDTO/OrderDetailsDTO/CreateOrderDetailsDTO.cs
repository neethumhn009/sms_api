

namespace SMSystem.Entity.ModelDTO.OrderDetailsDTO
{
    public class CreateOrderDetailsDTO
    {
        public decimal Amount { get; set; }
        public string Currency { get; set; } = "INR";
        public int StudentId { get; set; }
        public int AssignFeeId { get; set; }

    }
}
