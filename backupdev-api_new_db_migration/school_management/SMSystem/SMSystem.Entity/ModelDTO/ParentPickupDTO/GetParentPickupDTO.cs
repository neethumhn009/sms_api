using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.ParentPickupDTO
{
    public class GetParentPickupDTO
    {
        public int ParentPickupId { get; set; }
        public string Address { get; set; }
        public int RouteId { get; set; }
        public string RouteName { get; set; }
        public int PickupId { get; set; }
        public string PickupPointName { get; set; }
    }
}
