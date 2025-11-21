using SMSystem.Entity.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Interfaces
{
    public interface ParentPickupInterface
    {
        Task<List<ParentPickup>> GetParentPickupAsync();
        Task<ParentPickup?> GetParentPickupByIdAsync(int pickupId);
        Task<ParentPickup> CreateParentPickupAsync(ParentPickup pickup);
        Task<ParentPickup> UpdateParentPickupAsync(int pickupid, ParentPickup attendance);
        Task<ParentPickup?> DeleteParentPickupAsync(int Id);
    }
}
