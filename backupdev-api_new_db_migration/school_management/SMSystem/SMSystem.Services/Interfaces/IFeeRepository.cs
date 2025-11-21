using SMSystem.Entity.ModelDTO.Fees;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Repository.Finance
{
    public interface IFeeRepository
    {
        Task<List<MonthlyFeeStatusDto>> GetMonthlyFeeStatusAsync(int schoolId, DateTime fromDate, DateTime toDate);
        Task<MonthlyFeeChartDto> GetMonthlyFeeChartAsync(int schoolId, DateTime fromDate, DateTime toDate);
    }
}
