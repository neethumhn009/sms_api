using SMSystem.Entity.Models.TransportationModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Interfaces
{
    public interface BusJourneyConfigInterface
    {
        Task<BusJourneyConfig> AddAsync(BusJourneyConfig config);
        Task<BusJourneyConfig?> GetBySchoolIdAsync(int schoolId);
        Task<BusJourneyConfig?> GetConfigForDateAsync(DateTime date);
    }
}
