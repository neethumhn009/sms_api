using SMSystem.Entity.ModelDTO.FeeTypeDTO;
using SMSystem.Entity.Models;
using SMSystem.Mappers;

namespace SMSystem.Services.Mappers
{
    public static class FeeTypeMapper
    {
        public static GetFeeTypeDTO ToGetFeeTypeDTO(this FeeType feeType)
        {

            return new GetFeeTypeDTO
            {
                FeeTypeId = feeType.FeeTypeId,
                FeeName = feeType.FeeName,

                AcademicYear = feeType.AcademicYear != null ? new GetFeeTypeDTO.AcademicYearDTO
                {
                    AcademicYearId = feeType.AcademicYear.AcademicYearId,
                    StartDate = feeType.AcademicYear.StartDate,
                    EndDate = feeType.AcademicYear.EndDate
                } : null!,
                
                FeeTerm = feeType.FeeTerm
            };
        }
        public static FeeType ToCreateFeeTypeDTO(this CreateFeeTypeDTO feeTypeDto)
        {

            return new FeeType
            {

                FeeName = feeTypeDto.FeeName,
                FeeTerm = feeTypeDto.FeeTerm,
                SchoolId = feeTypeDto.SchoolId,
                AcademicYearId= feeTypeDto.AcademicYearId,
            };
        }

        public static FeeType ToUpdateFeeTypeDTO(this UpdateFeeTypeDto feeTypeDto)
        {

            return new FeeType
            {
                FeeName= feeTypeDto.FeeName,
                AcademicYearId = feeTypeDto.AcademicYearId,
                FeeTerm = feeTypeDto.FeeTerm,
            };
        }
    }
}
