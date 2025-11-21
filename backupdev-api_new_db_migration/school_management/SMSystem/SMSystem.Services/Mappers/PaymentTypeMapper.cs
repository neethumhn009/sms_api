using SMSystem.Entity.ModelDTO.PaymentTypeDTO;
using SMSystem.Entity.Models;

namespace SMSystem.Services.Mappers
{
    public static class PaymentTypeMapper
    {
        public static GetPaymentTypeDTO ToGetPaymentTypeDTO(this PaymentType paymenttype)
        {
            var AcademicYearData = paymenttype.AcademicYear is not null ? new AcademicYear
            {
                AcademicYearId = paymenttype.AcademicYear.AcademicYearId,
                StartDate = paymenttype.AcademicYear.StartDate,
                EndDate = paymenttype.AcademicYear.EndDate,
                SchoolId = paymenttype.AcademicYear.SchoolId,
                Description = paymenttype.AcademicYear.Description,
                IsCurrentlyActive = paymenttype.AcademicYear.IsCurrentlyActive,
                NumberofTerms = paymenttype.AcademicYear.NumberofTerms,
            } : new AcademicYear { AcademicYearId = 0 };


            return new GetPaymentTypeDTO
            {
                PaymentTypeId = paymenttype.PaymentTypeId,
                Name = paymenttype.Name,
                Type = paymenttype.Type,
                AcademicYear = AcademicYearData.ToGetAcademicYearDTO(),
            };
        }
        public static PaymentType ToCreatePaymentTypeDTO(this CreatePaymentTypeDTO paymenttypeDTO)
        {

            return new PaymentType
            {
                Name = paymenttypeDTO.Name,
                Type = paymenttypeDTO.Type,
                SchoolId = paymenttypeDTO.schoolId,
                AcademicYearId =paymenttypeDTO.AcademicYearId,
            };
        }
    }
}
