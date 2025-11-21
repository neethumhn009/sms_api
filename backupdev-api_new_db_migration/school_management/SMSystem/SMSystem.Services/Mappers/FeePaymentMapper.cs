using SMSystem.Entity.ModelDTO.FeePaymentDTO;
using SMSystem.Entity.Models.FeeManagementModels;
using SMSystem.Entity.Models.Shared;

namespace SMSystem.Services.Mappers
{
    public static class FeePaymentMapper
    {
        public static GetStudentFeeTransactionHeaderDto ToGetDto(this StudentFeeTransactionHeader entity)
        {
            return new GetStudentFeeTransactionHeaderDto
            {
                Id = entity.Id,
                AcademicYearId = entity.AcademicYearId,
                AcademicYear = entity.AcademicYear?.Description ?? string.Empty,
                SchoolId = entity.SchoolId,
                School = entity.School?.SchoolName ?? string.Empty,
                SchoolAddress = entity.School?.Address ?? string.Empty,
                SchoolLogo = entity.School?.Logo ?? string.Empty,
                SchoolEmail = entity.School?.Email ?? string.Empty,
                SchoolPhone = entity.School?.MobileNumber ?? string.Empty,
                StudentId = entity.StudentId,
                Student = string.Join(" ", new[]
                {
            entity.Student.FirstName,
            entity.Student.MiddelName,
            entity.Student.LastName
                }.Where(n => !string.IsNullOrWhiteSpace(n))),
                AdmissionPrefix = entity.Student.AdmissionPrefix ?? string.Empty,
                AdmissionNumber = entity.Student.AdmissionNumber ?? string.Empty,
                ClassId = entity.Student.ClassId,
                ClassName = entity.Student?.Class?.Name ?? string.Empty,
                DivisionId = entity.Student.DivisionId,
                DivisionName = entity.Student?.Division?.Name ?? string.Empty,
                TransactionId = entity.TransactionId,
                TransactionDate = entity.TransactionDate,
                TransactionRule = entity.TransactionRule,
                TransactionDescription = entity.TransactionDescription,
                FeeCategoryId = entity.FeeCategoryId,
                FeeCategory = entity.FeeCategory?.CategoryName ?? string.Empty,
                FeeCategoryType = entity.FeeCategory?.CategoryType.ToString() ?? string.Empty,
                TrasactionLineTermId = entity.TrasactionLineTermId,
                TransactionLineDates = entity.TransactionLineDates,
                FrequencyCount = entity.FrequencyCount,
                BaseAmount = entity.BaseAmount,
                AdjustmentAmount = entity.AdjustmentAmount,
                FineAmount = entity.FineAmount,
                NetAmount = entity.NetAmount,
                PaidAmount = entity.PaidAmount,
                NetBalanceAmount = entity.NetBalanceAmount,
                DueDate = entity.DueDate,
                GracePeriodDate = entity.GracePeriodDate,
                PaymentStatus = entity.PaymentStatus.ToString(),
                Remarks = entity.Remarks,
                FeePayment = entity.FeePayment == null ? null : new GetFeePaymentDto
                {
                    Id = entity.FeePayment.Id,
                    PaymentId = entity.FeePayment.PaymentId,
                    PaymentCaptureId = entity.FeePayment.PaymentCaptureId,
                    Amount = entity.FeePayment.Amount,
                    Currency = entity.FeePayment.Currency,
                    PaymentStatus = entity.FeePayment.PaymentStatus.ToString(),
                    PaymentMethod = entity.FeePayment.PaymentMethod?.ToString(),
                    PaymentMethodDetails = entity.FeePayment.PaymentMethodDetails,
                    PaymentDate = entity.FeePayment.PaymentDate,
                },
                Adjustments = entity.StudentFeeAdjustmentTransactions.Select(a => new GetStudentFeeAdjustmentTransactionDto
                {
                    Id = a.Id,
                    TransactionAdjustId = a.TransactionAdjustId,
                    TransactionLineRule = a.TransactionLineRule,
                    StudentAdjustmentId = a.StudentAdjustmentId,
                    StudentAdjustmentName = a.StudentFeeAdjustmentRule?.AdjustmentName ?? string.Empty,
                    AdjustmentAmount = a.AdjustmentAmount,
                    AdjustmentPercentange = a.AdjustmentPercentange,
                    AdjustmentStatus = a.AdjustmentStatus.ToString(),
                    Remarks = a.Remarks
                }).ToList(),
                Fines = entity.StudentFeeFineTransactions.Select(f => new GetStudentFeeFineTransactionDto
                {
                    Id = f.Id,
                    TransactionFineId = f.TransactionFineId,
                    TransactionLineRule = f.TransactionLineRule,
                    StudentFineId = f.StudentFineId,
                    StudentFineName = f.StudentFeeFine?.FineName ?? string.Empty,
                    FineAmount = f.FineAmount,
                    FinePercentange = f.FinePercentange,
                    FineDate = f.FineDate,
                    FineStatus = f.FineStatus.ToString(),
                    Remarks = f.Remarks
                }).ToList()
            };
        }

        public static List<GetStudentFeeSummaryDto> ToStudentFeeSummaryDtos(
    IEnumerable<StudentFeeTransactionHeader> entities)
        {
            if (entities == null || !entities.Any())
                return new List<GetStudentFeeSummaryDto>();

            var grouped = entities
                .GroupBy(x => new
                {
                    x.StudentId,
                    x.Student.AdmissionPrefix,
                    x.Student.AdmissionNumber,
                    x.Student.ClassId,
                    ClassName = x.Student.Class != null ? x.Student.Class.Name : string.Empty,
                    x.Student.DivisionId,
                    DivisionName = x.Student.Division != null ? x.Student.Division.Name : string.Empty,
                    x.Student.Mobile,
                    x.Student.Email,
                    StudentName = string.Join(" ", new[]
                    {
                x.Student.FirstName,
                x.Student.MiddelName,
                x.Student.LastName
                    }.Where(n => !string.IsNullOrWhiteSpace(n)))
                })
                .Select(g => new GetStudentFeeSummaryDto
                {
                    StudentId = g.Key.StudentId,
                    StudentName = g.Key.StudentName,
                    AdmissionPrefix = g.Key.AdmissionPrefix,
                    AdmissionNumber = g.Key.AdmissionNumber,
                    ClassId = g.Key.ClassId,
                    ClassName = g.Key.ClassName,
                    DivisionId = g.Key.DivisionId,
                    DivisionName = g.Key.DivisionName,
                    Mobile = g.Key.Mobile,
                    Email = g.Key.Email,
                    TotalAmount = g.Sum(t => t.NetAmount ?? 0),
                    PaymentStatus = GetGroupPaymentStatus(g),
                    FeeDueDates = g
                        .GroupBy(t => t.DueDate) // Group by DueDate
                        .Select(d => new GetStudentFeeDueDateDto
                        {
                            DueDate = d.Key,
                            FeeAssignments = d.Select(t => t.ToGetDto()).ToList()
                        })
                        .ToList()
                })
                .ToList();

            return grouped;
        }


        private static string GetGroupPaymentStatus(IEnumerable<StudentFeeTransactionHeader> transactions)
        {
            if (transactions.All(t => t.PaymentStatus == FeePaymentStatus.Paid))
                return "Paid";
            if (transactions.Any(t => t.PaymentStatus == FeePaymentStatus.Paid))
                return "PartiallyPaid";
            return "Pending";
        }
    }
}
