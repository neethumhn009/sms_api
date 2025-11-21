using SMSystem.Entity.ModelDTO.StudentDTO;
using SMSystem.Entity.ModelDTO.StudentFeeDTO;
using SMSystem.Entity.Models;

namespace SMSystem.Services.Mappers
{
    public static class StudentFeeMapper
    {
        public static GetStudentFeeDto ToGetStudentFee(this StudentFee studentFee)
        {
            return new GetStudentFeeDto
            {
                
                StudentFeeId = studentFee.StudentFeeId,
                PaymentStatus = studentFee.PaymentStatus,
                RemainingAmountToPay = studentFee.RemainingAmount,
                TotalPaidAmount = studentFee.TotalPaidAmount,
                TotalStudentFeeAmount = studentFee.TotalFeeAmount,

                FeeTypeId = studentFee.FeeTypeId,

                StudentId= studentFee.StudentFeeId,
                StudentCodePrefix = studentFee.Student.StudentCodePrefix,
                StudentCodeNumber = studentFee.Student.StudentCodeNumber,
                StudentName = studentFee.Student.FirstName +" "+ studentFee.Student.LastName,
                
            };
        }

        public static GetStudentFeeDetailsDto ToGetStudentFeeDetails(this StudentFee studentFee)
        {
            return new GetStudentFeeDetailsDto
            {

                StudentFeeId = studentFee.StudentFeeId,
                PaymentStatus = studentFee.PaymentStatus,
                RemainingAmountToPay = studentFee.RemainingAmount,
                TotalPaidAmount = studentFee.TotalPaidAmount,
                TotalStudentFeeAmount = studentFee.TotalFeeAmount,

                FeeTypeId = studentFee.FeeTypeId,

                paymentHistoryDtos = studentFee.PaymentHistories.Select(ph=> ph.ToGetPayementHistory()).ToList(),

            };
        }
    }
}
