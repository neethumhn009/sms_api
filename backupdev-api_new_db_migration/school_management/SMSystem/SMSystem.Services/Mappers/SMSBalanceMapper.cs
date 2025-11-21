using SMSystem.Entity.ModelDTO.SMSBalanceDTO;
using SMSystem.Entity.Models;

namespace SMSystem.Services.Mappers
{
    public static class SMSBalanceMapper
    {
        public static GetSMSBalanceDTO ToDTO(this SMSBalance entity)
        {
            return new GetSMSBalanceDTO
            {
                Id = entity.Id,
                SchoolId = entity.SchoolId,
                SchoolName = entity.School?.SchoolName,
                TotalRecharged = entity.TotalRecharged,
                TotalUsed = entity.TotalUsed,
                AvailableBalance = entity.AvailableBalance,
                LastRechargeDate = entity.LastRechargeDate,
                LastUsedDate = entity.LastUsedDate,
                CreatedDate = entity.CreatedDate,
                ModifiedDate = entity.LastModifiedDate
            };
        }
    }
}