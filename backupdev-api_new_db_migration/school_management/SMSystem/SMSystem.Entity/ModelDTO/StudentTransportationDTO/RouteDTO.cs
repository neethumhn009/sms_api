using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.StudentTransportationDTO
{
    public class RouteDTO
    {
        public int RouteId { get; set; }
        public string Routecode { get; set; }
        public string RouteName { get; set; }
    }
    public class PickDTO
    {
        public int pickuppointId { get; set; }
       
        public string PickuppointName { get; set; }
    }
}
