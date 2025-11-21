using SMSystem.Entity.ModelDTO.FeeDashboardDTO;
using SMSystem.Entity.Models.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Interfaces
{
    public interface IFeeDashboardRepository
    {
        Task<IEnumerable<FeeCollectionProgressDto>> GetCollectionProgressAsync(GetFeeCollectionProgressRequest request);
        Task<IEnumerable<FeeCollectionSummary>> GetFeeCollectionSummaryAsync(int schoolId, int academicYearId);
        Task<IEnumerable<RecentPaymentDto>> GetRecentPaymentsAsync(int schoolId, int academicYearId);

    }
}
