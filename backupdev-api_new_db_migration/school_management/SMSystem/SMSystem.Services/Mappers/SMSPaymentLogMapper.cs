using SMSystem.Entity.ModelDTO.SMSPaymentLogDTO;
using SMSystem.Entity.Models;

namespace SMSystem.Services.Mappers
{
    public static class SMSPaymentLogMapper
    {
        public static SMSPaymentLog ToEntity(this CreateSMSPaymentLogDTO dto)
        {
            return new SMSPaymentLog
            {
                PaymentCaptureId = dto.PaymentCaptureId,
                Amount = dto.Amount,
                PaymentMethod = dto.PaymentMethod,
                SMSQuantity = dto.SMSQuantity,
                SchoolId = dto.SchoolId,
                AcademicyearId = dto.AcademicyearId,
                CreatedDate = DateTime.UtcNow
            };
        }

        public static void UpdateEntity(this UpdateSMSPaymentLogDTO dto, SMSPaymentLog entity)
        {
            if (!string.IsNullOrEmpty(dto.PaymentCaptureId))
                entity.PaymentCaptureId = dto.PaymentCaptureId;

            if (dto.Amount.HasValue)
                entity.Amount = dto.Amount.Value;

            if (dto.PaymentMethod != null)
                entity.PaymentMethod = dto.PaymentMethod;

            if (dto.SMSQuantity.HasValue)
                entity.SMSQuantity = dto.SMSQuantity.Value;

            if (dto.SchoolId.HasValue)
                entity.SchoolId = dto.SchoolId.Value;

            if (dto.AcademicyearId.HasValue)
                entity.AcademicyearId = dto.AcademicyearId.Value;

            entity.LastModifiedDate = DateTime.UtcNow;
        }

        public static GetSMSPaymentLogDTO ToDTO(this SMSPaymentLog entity)
        {
            return new GetSMSPaymentLogDTO
            {
                Id = entity.Id,
                PaymentCaptureId = entity.PaymentCaptureId,
                Amount = entity.Amount,
                PaymentMethod = entity.PaymentMethod,
                SMSQuantity = entity.SMSQuantity,
                SchoolId = entity.SchoolId,
                SchoolName = entity.School?.SchoolName,
                AcademicyearId = entity.AcademicyearId,
                AcademicYearDescription = entity.AcademicYear?.Description,
                CreatedDate = entity.CreatedDate,
                ModifiedDate = entity.LastModifiedDate
            };
        }
    }
}