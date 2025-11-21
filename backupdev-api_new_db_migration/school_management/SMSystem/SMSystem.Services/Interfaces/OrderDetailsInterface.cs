using SMSystem.Entity.ModelDTO.OrderDetailsDTO;


namespace SMSystem.Services.Interfaces
{
    public interface OrderDetailsInterface
    {
        Task<string> CreateOrderAsync(CreateOrderDetailsDTO paymentDto);
        Task<bool> CapturePaymentAsync(string orderId);
        Task<bool> VerifyPaymentAsync(string orderId);
    }
}
