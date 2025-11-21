using SMSystem.Entity.ModelDTO.FeeReportDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Interfaces
{
    public interface IFeeReportRepository
    {
        Task<ReportTileDto> GetSummaryAsync(int academicYearId, int schoolId);
        Task<EarningsReportDto> GetEarningsReportAsync(int academicYearId, int schoolId);
        Task<ExpenseReportDto> GetExpenseReportAsync(int schoolId, int academicYearId);
    }
}
