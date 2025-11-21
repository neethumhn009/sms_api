using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.ParentPickupDTO
{
    public class CreateParentPickup
    {
        public string Address { get; set; }
        public int RouteId { get; set; }
        public int PickupId { get; set; }
    }
}
