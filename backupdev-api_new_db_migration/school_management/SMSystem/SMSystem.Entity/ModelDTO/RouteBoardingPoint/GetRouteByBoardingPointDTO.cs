using SMSystem.Entity.Models.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.RouteBoardingPoint
{
    public class GetRouteByBoardingPointDTO
    {
        public int Id { get; set; }
        public int RouteID { get; set; }
        public string RouteCode { get; set; } = string.Empty;
        public string RouteName { get; set; } = string.Empty;
        public int VehicleId { get; set; }
        public string? BusRegistrationNo { get; set; }
        public string VehicleNumber { get; set; } = string.Empty;
        public int BoardingPointID { get; set; }
        public string BoardingPointName { get; set; } = string.Empty;
        public BoardingType location { get; set; }
    }
}
