using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SMSystem.Entity.ModelDTO.RouteSummaryDTO;

namespace SMSystem.Services.Interfaces
{
    public interface IRouteSummaryInterface
    {
        Task<GetRouteSummaryDTO> GetRouteSummaryAsync(int routeId);
    }
}
