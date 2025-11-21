using SMSystem.Entity.ModelDTO.AssignFeeDTO;
using SMSystem.Entity.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Mappers
{
    public static class AssignFeeMapper
    {
        public static GetAssignFeeDTO ToGetAssignFeeDTO(this AssignFee rfidDTO)
        {

            return new GetAssignFeeDTO
            {
                AssignFeeId = rfidDTO.AssignFeeId,
                FeeAmount = rfidDTO.FeeAmount,
                CreatedDate = rfidDTO.CreatedDate,
                DueDate = rfidDTO.DueDate,
                OtherFeeName = rfidDTO.OtherFeeName,
                Description = rfidDTO.Description,
                ClassId = rfidDTO.ClassId,
                DivisionId = rfidDTO.DivisionId,
                SchoolId = rfidDTO.SchoolId,
                AcademicYearId = rfidDTO.AcademicYearId,
                FeeTypeId = rfidDTO.FeeTypeId,
                FeeTypeName = rfidDTO.FeeType?.FeeName ?? "Unknown", 
                ExtraFee = rfidDTO?.ExtraFee,
                LateCharge=rfidDTO?.LateCharge,
                DiscountPercentage = rfidDTO?.DiscountPercentage,
                GSTPercentage = rfidDTO?.GSTPercentage,
                TotalFee=rfidDTO.TotalFee,

            };
        }
        public static AssignFee ToCreateAssignFeeDTO(this CreateAssignFeeDTO rfidDTO)
        {

            return new AssignFee
            {
                FeeAmount = rfidDTO.FeeAmount,
                DueDate = rfidDTO.DueDate,
                OtherFeeName = rfidDTO.OtherFeeName,
                Description= rfidDTO.Description,
                ClassId = rfidDTO.ClassId,
                DivisionId = rfidDTO.DivisionId,
                SchoolId = rfidDTO.SchoolId,
                AcademicYearId = rfidDTO.AcademicYearId,
                FeeTypeId = rfidDTO.FeeTypeId,
                ExtraFee = rfidDTO?.ExtraFee,
                LateCharge = rfidDTO?.LateCharge,
                DiscountPercentage = rfidDTO?.DiscountPercentage,
                GSTPercentage = rfidDTO?.GSTPercentage,
            };
        }
    }
}
