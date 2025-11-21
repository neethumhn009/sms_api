using SMSystem.Entity.ModelDTO.PaymentHistoryDTO;
using SMSystem.Entity.Models;

namespace SMSystem.Services.Mappers
{
    public static class PaymentHistoryMapper
    {
        public static PaymentHistory ToCreatePaymentHistory(this CreatePaymentHistoryDto paymentHistoryDto)
        {
            return new PaymentHistory
            {
                AmountPaid = paymentHistoryDto.AmountPaid,
                PaymentDate = paymentHistoryDto.PaymentDate,
                PaymentMethod = paymentHistoryDto.PaymentMethod,
                TransactionId = paymentHistoryDto.TransactionId,
                PaymentStatus = paymentHistoryDto.PaymentStatus,
                Comment = paymentHistoryDto.Comment,

            };
        }

        public static GetPaymentHistoryDto ToGetPayementHistory(this PaymentHistory paymentHistoryDto)
        {

            return new GetPaymentHistoryDto
            {
                PaymentHistoyId = paymentHistoryDto.PaymentHistoryId,
                AmountPaid = paymentHistoryDto.AmountPaid,
                PaymentDate = paymentHistoryDto.PaymentDate,
                PaymentStatus = paymentHistoryDto.PaymentStatus,
                PaymentMethod = paymentHistoryDto.PaymentMethod,
                TransactionId = paymentHistoryDto.TransactionId,
                Comment = paymentHistoryDto.Comment,

            };
        }
    }
}
