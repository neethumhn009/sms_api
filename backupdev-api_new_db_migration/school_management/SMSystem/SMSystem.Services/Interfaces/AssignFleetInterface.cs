using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SMSystem.Entity.ModelDTO.vehicleDTO;
using SMSystem.Entity.Models;

namespace SMSystem.Services.Interfaces
{
    public interface AssignFleetInterface
    {
        Task<AssignFleet> AssignDriverAndCaretakerAsync(AssignVehiclesDTO dto);
        Task<List<AssignFleet>> GetAllBusAssignmentsAsync();
        Task<AssignFleet> GetAssignmentByIdAsync(int id);
        Task<bool> RemoveAssignmentAsync(int id);
    }
}
