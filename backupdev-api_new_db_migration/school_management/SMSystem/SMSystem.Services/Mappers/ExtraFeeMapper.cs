using SMSystem.Entity.ModelDTO.ExtraFeeDTO;
using SMSystem.Entity.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Mappers
{
    public static class ExtraFeeMapper
    {
        public static GetExtraFeeDTO ToGetExtraFeeDTO(this ExtraFee rfidDTO)
        {

            return new GetExtraFeeDTO
            {
                ExtraFeeId = rfidDTO.ExtraFeeId,
                FeeName = rfidDTO.FeeName,
                FeeAmount = rfidDTO.FeeAmount,
                Description = rfidDTO.Description,
                FeeTypeId = rfidDTO.FeeTypeId,
            };
        }
        public static ExtraFee ToCreateExtraFeeDTO(this CreateExtraFeeDTO RfidDTO)
        {

            return new ExtraFee
            {
                FeeName = RfidDTO.FeeName,
                FeeAmount = RfidDTO.FeeAmount,
                Description = RfidDTO.Description,
                FeeTypeId = RfidDTO.FeeTypeId,
            };
        }
    }
}
